import { execSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const API = 'http://127.0.0.1:8080';
const MAILPIT = 'http://127.0.0.1:8025';
const PASSWORD = 'PerfTestPlan!2026';
const SUITE_DIR = path.dirname(fileURLToPath(import.meta.url));
const BASE_DIR = path.resolve(SUITE_DIR, '..', '..');
const EVIDENCE_DIR = path.join(BASE_DIR, '.logs', 'test-evidence');
fs.mkdirSync(EVIDENCE_DIR, { recursive: true });

async function api(method, urlPath, { token, body } = {}) {
  const h = { Connection: 'close' };
  if (token) h.Authorization = `Bearer ${token}`;
  if (body !== undefined) h['Content-Type'] = 'application/json';
  const res = await fetch(`${API}${urlPath}`, {
    method,
    headers: h,
    body: body === undefined ? undefined : JSON.stringify(body),
  });
  const text = await res.text();
  let json = null;
  try { json = JSON.parse(text); } catch { /* ignore */ }
  return { status: res.status, text, json };
}

async function getCode(email) {
  for (let i = 0; i < 20; i++) {
    const r = await fetch(`${MAILPIT}/api/v1/search?query=${encodeURIComponent(`to:${email}`)}`);
    const j = await r.json();
    const msg = j.messages?.find((m) => m.Subject === 'Verify your TutorMatching email');
    if (msg) {
      const mRes = await fetch(`${MAILPIT}/api/v1/message/${msg.ID}`);
      const mJson = await mRes.json();
      return mJson.Text.match(/verification code is: (\d{6})/)[1];
    }
    await new Promise((r) => setTimeout(r, 250));
  }
  throw new Error(`Code not found for ${email}`);
}

async function createVerified(role, idx, runId) {
  const email = `perf.${role.toLowerCase()}.${runId}.${idx}@example.test`;
  const reg = await api('POST', '/api/v1/auth/register', { body: { email, password: PASSWORD, role, fullName: `Perf ${role} ${idx}` } });
  if (reg.status !== 201) throw new Error(`Register failed ${email}: ${reg.status}`);
  const code = await getCode(email);
  const ver = await api('POST', '/api/v1/auth/verify-email', { body: { email, code } });
  if (ver.status !== 200) throw new Error(`Verify failed ${email}: ${ver.status}`);
  const log = await api('POST', '/api/v1/auth/login', { body: { email, password: PASSWORD } });
  if (log.status !== 200) throw new Error(`Login failed ${email}: ${log.status}`);
  const token = log.json.accessToken;
  if (role === 'Student') {
    await api('PUT', '/api/v1/students/me', { token, body: { displayName: `Perf Student ${idx}` } });
  }
  return { email, token };
}

function makeSlots(baseDayOffset, count) {
  const slots = [];
  for (let i = 0; i < count; i++) {
    const dayOffset = baseDayOffset + Math.floor(i / 8);
    const hour = 1 + (i % 8);
    const d = new Date(Date.now() + dayOffset * 86400000);
    const dateStr = d.toISOString().slice(0, 10);
    slots.push(`${dateStr}T${String(hour).padStart(2, '0')}:00:00Z`);
  }
  return slots;
}

async function main() {
  const runId = Date.now();
  console.log('Setting up k6 performance fixtures...');
  const tutor = await createVerified('Tutor', 1, runId);
  const tProf = (await api('PUT', '/api/v1/tutors/me', {
    token: tutor.token,
    body: { displayName: 'Perf Benchmark Tutor', bio: 'Performance testing tutor', experienceYears: 5 },
  })).json;
  const subjects = (await api('GET', '/api/v1/subjects', { token: tutor.token })).json;
  const subjectId = subjects[0].id;
  await api('PUT', '/api/v1/tutors/me/subjects', {
    token: tutor.token,
    body: [{ subjectId, proficiencyLevel: 2 }],
  });

  // Create availability across days +20 .. +30 (01:00..10:00 UTC each day)
  const avail = [];
  for (let dOff = 20; dOff <= 30; dOff++) {
    const dateStr = new Date(Date.now() + dOff * 86400000).toISOString().slice(0, 10);
    avail.push({ startAtUtc: `${dateStr}T01:00:00Z`, endAtUtc: `${dateStr}T10:00:00Z` });
  }
  const avRes = await api('PUT', '/api/v1/tutors/me/availability', { token: tutor.token, body: avail });
  if (avRes.status !== 204) throw new Error(`Availability failed: ${avRes.status} ${avRes.text}`);

  // Create 20 verified students (in batches of 5)
  const students = [];
  for (let i = 0; i < 20; i += 5) {
    const batch = await Promise.all([0, 1, 2, 3, 4].map((j) => createVerified('Student', i + j + 1, runId)));
    students.push(...batch);
  }
  console.log(`Created tutor ${tProf.id} and ${students.length} students.`);

  const searchDate = new Date(Date.now() + 20 * 86400000).toISOString().slice(0, 10);
  const independentSlots = makeSlots(21, 5);
  const contentionSlots = makeSlots(22, 10);
  const idempotentSlots = makeSlots(24, 10);
  const lifecycleSlots = makeSlots(27, 6);

  // Run SEARCH & BOOK first, wait 60s window reset before AUTH-01 & AUTH-02 so auth 120/min rate limiter is fresh
  const scenarios = [
    'PERF-SEARCH-01',
    'PERF-SEARCH-02',
    'PERF-BOOK-01',
    'PERF-BOOK-02',
    'PERF-BOOK-03',
    'PERF-BOOK-04',
    'PERF-AUTH-01',
    'PERF-AUTH-02',
  ];

  const results = [];

  for (const sc of scenarios) {
    if (sc === 'PERF-AUTH-02') {
      console.log('Waiting 62s for Identity fixed-window rate limiter (120 req/min) to replenish...');
      await new Promise((r) => setTimeout(r, 62000));
    }
    let idempotentHolds = [];
    if (sc === 'PERF-BOOK-03') {
      // Create 10 fresh holds right before PERF-BOOK-03 so TTL (5m) is fresh
      for (let i = 0; i < idempotentSlots.length; i++) {
        const s = students[i];
        const h = await api('POST', '/api/v1/bookings/holds', {
          token: s.token,
          body: { tutorId: tProf.id, subjectId, startAtUtc: idempotentSlots[i] },
        });
        if (h.status !== 201) throw new Error(`Idempotent hold ${i} failed: ${h.status} ${h.text}`);
        idempotentHolds.push({ holdId: h.json.holdId, holdToken: h.json.holdToken, token: s.token });
      }
    }

    const fixture = {
      tutorId: tProf.id,
      subjectId,
      date: searchDate,
      students,
      independentSlots,
      contentionSlots,
      idempotentHolds,
      lifecycleSlots,
    };

    const fixtureFile = path.join(EVIDENCE_DIR, `k6-fixture-${sc}.json`);
    const summaryFile = path.join(EVIDENCE_DIR, `k6-summary-${sc}.json`);
    fs.writeFileSync(fixtureFile, JSON.stringify(fixture), 'utf8');

    console.log(`\n=== Running ${sc} ===`);
    const k6Dir = SUITE_DIR;
    const cmd = [
      'docker run --rm',
      '--add-host=host.docker.internal:host-gateway',
      `-v "${k6Dir}:/scripts:ro"`,
      `-v "${EVIDENCE_DIR}:/out"`,
      `-e SCENARIO=${sc}`,
      `-e RUN_ID=${runId}`,
      `-e PASSWORD=${PASSWORD}`,
      `-e BASE_URL=http://host.docker.internal:8080`,
      `grafana/k6 run --summary-export=/out/k6-summary-${sc}.json /scripts/perf-test-plan.js`,
    ];

    // Pass fixture JSON via mounted file instead of huge env var
    // Let's check if perf-test-plan.js reads /out/k6-fixture-...
    let exitCode = 0;
    try {
      const out = execSync(
        `docker run --rm --add-host=host.docker.internal:host-gateway -v "${k6Dir}:/scripts:ro" -v "${EVIDENCE_DIR}:/out" -e SCENARIO=${sc} -e RUN_ID=${runId} -e PASSWORD=${PASSWORD} -e BASE_URL=http://host.docker.internal:8080 -e FIXTURE_FILE=/out/k6-fixture-${sc}.json grafana/k6 run --summary-export=/out/k6-summary-${sc}.json /scripts/perf-test-plan.js`,
        { encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] },
      );
      console.log(out.slice(-900));
    } catch (err) {
      exitCode = err.status || 1;
      console.log((err.stdout || '').slice(-900));
      console.error((err.stderr || '').slice(-500));
    }

    if (fs.existsSync(summaryFile)) {
      const sum = JSON.parse(fs.readFileSync(summaryFile, 'utf8'));
      const dur = sum.metrics?.http_req_duration || {};
      const errMetric = sum.metrics?.unexpected_errors || {};
      const avg = +(dur.avg ?? 0).toFixed(2);
      const p95 = +(dur['p(95)'] ?? 0).toFixed(2);
      const p99 = +(dur['p(99)'] ?? 0).toFixed(2);
      const errRate = +((errMetric.value ?? errMetric.rate ?? 0) * 100).toFixed(2);
      const thresholdsOk = Object.values(sum.metrics || {}).every(
        (m) => !m.thresholds || Object.values(m.thresholds).every((ok) => ok === true),
      );
      results.push({
        id: sc,
        avgMs: avg,
        p95Ms: p95,
        p99Ms: p99,
        unexpectedErrorPct: errRate,
        status: thresholdsOk && exitCode === 0 ? 'Đạt' : 'Không đạt',
        reqs: sum.metrics?.http_reqs?.count ?? 0,
      });
    } else {
      results.push({ id: sc, avgMs: null, p95Ms: null, p99Ms: null, unexpectedErrorPct: null, status: 'Không đạt', reqs: 0 });
    }
  }

  fs.writeFileSync(path.join(EVIDENCE_DIR, 'k6-results.json'), JSON.stringify(results, null, 2), 'utf8');
  console.log('\n=== K6 FINAL SUMMARY ===');
  console.table(results);
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
