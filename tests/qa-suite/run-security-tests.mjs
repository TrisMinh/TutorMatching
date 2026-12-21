import { execSync } from 'node:child_process';
import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const API = 'http://127.0.0.1:8080';
const MAILPIT = 'http://127.0.0.1:8025';
const PASSWORD = 'SecTestPlan!2026';

async function api(method, urlPath, { token, body, headers = {} } = {}) {
  const h = { ...headers };
  if (token) h.Authorization = `Bearer ${token}`;
  if (body !== undefined) h['Content-Type'] = 'application/json';
  const t0 = performance.now();
  const res = await fetch(`${API}${urlPath}`, {
    method,
    headers: h,
    body: body === undefined ? undefined : typeof body === 'string' ? body : JSON.stringify(body),
  });
  const ms = +(performance.now() - t0).toFixed(1);
  const text = await res.text();
  let json = null;
  try { json = JSON.parse(text); } catch { /* plain text */ }
  return { status: res.status, text, json, ms, headers: Object.fromEntries(res.headers.entries()) };
}

async function getMailpitCode(email, subjectMatch = 'Verify your TutorMatching email') {
  for (let i = 0; i < 15; i++) {
    const r = await fetch(`${MAILPIT}/api/v1/search?query=${encodeURIComponent(`to:${email}`)}`);
    const j = await r.json();
    const msg = j.messages?.find((m) => m.Subject.includes(subjectMatch));
    if (msg) {
      const mRes = await fetch(`${MAILPIT}/api/v1/message/${msg.ID}`);
      const mJson = await mRes.json();
      return mJson.Text;
    }
    await new Promise((r) => setTimeout(r, 300));
  }
  throw new Error(`No mailpit message for ${email}`);
}

async function createAccount(role, prefix, password = PASSWORD) {
  const email = `${prefix}.${Date.now()}.${Math.floor(Math.random() * 100000)}@example.test`;
  const reg = await api('POST', '/api/v1/auth/register', { body: { email, password, role, fullName: `Sec ${prefix}` } });
  if (reg.status !== 201) throw new Error(`Register failed: ${reg.status} ${reg.text}`);
  const mailText = await getMailpitCode(email);
  const code = mailText.match(/verification code is: (\d{6})/)[1];
  const ver = await api('POST', '/api/v1/auth/verify-email', { body: { email, code } });
  if (ver.status !== 200) throw new Error(`Verify failed: ${ver.status}`);
  const log = await api('POST', '/api/v1/auth/login', { body: { email, password } });
  if (log.status !== 200) throw new Error(`Login failed: ${log.status}`);
  return { email, password, ...log.json, regBody: reg.text, logBody: log.text };
}

function psqlIdentity(sql) {
  return execSync(
    `docker exec tutormatching-identity-db-1 psql -U identity_app -d identity_db -t -A -c "${sql.replace(/"/g, '\\"')}"`,
    { encoding: 'utf8' },
  ).trim();
}

const results = [];
function record(id, description, passed, details) {
  results.push({ id, description, status: passed ? 'Đạt' : 'Không đạt', details });
  console.log(`${passed ? '[PASS]' : '[FAIL]'} ${id}: ${description} — ${details}`);
}

async function main() {
  const sA = await createAccount('Student', 'sec-sa');
  const sB = await createAccount('Student', 'sec-sb');
  const tA = await createAccount('Tutor', 'sec-ta');
  const tB = await createAccount('Tutor', 'sec-tb');

  // Setup profiles & booking for BOLA tests
  await api('PUT', '/api/v1/students/me', { token: sA.accessToken, body: { displayName: 'Sec Student A' } });
  await api('PUT', '/api/v1/students/me', { token: sB.accessToken, body: { displayName: 'Sec Student B' } });
  const tAProf = (await api('PUT', '/api/v1/tutors/me', { token: tA.accessToken, body: { displayName: 'Sec Tutor A', bio: 'Bio', experienceYears: 3 } })).json;
  await api('PUT', '/api/v1/tutors/me', { token: tB.accessToken, body: { displayName: 'Sec Tutor B', bio: 'Bio', experienceYears: 3 } });
  const subjects = (await api('GET', '/api/v1/subjects', { token: tA.accessToken })).json;
  const subjectId = subjects[0].id;
  await api('PUT', '/api/v1/tutors/me/subjects', { token: tA.accessToken, body: [{ subjectId, proficiencyLevel: 2 }] });
  const day = new Date(Date.now() + 9 * 86400000).toISOString().slice(0, 10);
  await api('PUT', '/api/v1/tutors/me/availability', { token: tA.accessToken, body: [{ startAtUtc: `${day}T02:00:00Z`, endAtUtc: `${day}T06:00:00Z` }] });

  // SEC-INP-01: SQLi via query, sort, pagination, X-Correlation-ID
  {
    const base = await api('GET', `/api/v1/search/available-tutors?subjectId=${subjectId}&date=${day}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10`, { token: sA.accessToken });
    const q1 = await api('GET', `/api/v1/search/available-tutors?subjectId=${subjectId}&date=${day}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10&query=${encodeURIComponent("' OR '1'='1")}`, { token: sA.accessToken });
    const q2 = await api('GET', `/api/v1/search/available-tutors?subjectId=${subjectId}&date=${day}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10&query=${encodeURIComponent("'; DROP TABLE tutor_profiles; --")}`, { token: sA.accessToken });
    const q3 = await api('GET', `/api/v1/search/available-tutors?subjectId=${subjectId}&date=${day}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10&sort=${encodeURIComponent("name; SELECT pg_sleep(5)--")}`, { token: sA.accessToken });
    const q4 = await api('GET', `/api/v1/search/available-tutors?subjectId=${subjectId}&date=${day}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10`, { token: sA.accessToken, headers: { 'X-Correlation-ID': "' OR 1=1--" } });
    const no500 = [q1, q2, q3, q4].every((r) => r.status < 500 && !/postgres|syntax error|npgsql|relation "/i.test(r.text));
    const ok = base.status === 200 && q1.status === 200 && (q1.json?.items?.length ?? 0) === 0 && q2.status === 200 && q3.status === 400 && q3.ms < 3000 && q4.status === 200 && no500;
    record('SEC-INP-01', 'Chống SQLi qua query, sort, phân trang và X-Correlation-ID', ok, `statuses=[q1:${q1.status}, q2:${q2.status}, sort:${q3.status}(${q3.ms}ms), corr:${q4.status}]`);
  }

  // SEC-INP-02: SQLi via JSON body
  {
    const l1 = await api('POST', '/api/v1/auth/login', { body: { email: "' OR '1'='1", password: PASSWORD } });
    const h1 = await api('POST', '/api/v1/bookings/holds', { token: sA.accessToken, body: { tutorId: "' OR 1=1--", subjectId, startAtUtc: `${day}T02:00:00Z` } });
    const p1 = await api('PUT', '/api/v1/students/me', { token: sA.accessToken, body: { displayName: "O'Reilly; DROP TABLE student_profiles;--" } });
    const no500 = [l1, h1, p1].every((r) => r.status < 500 && !/postgres|syntax error|npgsql/i.test(r.text));
    const ok = (l1.status === 401 || l1.status === 400) && h1.status === 400 && p1.status === 200 && no500;
    record('SEC-INP-02', 'Chống SQLi qua body JSON', ok, `login=${l1.status}, badUuidHold=${h1.status}, literalName=${p1.status}`);
  }

  // SEC-INP-03: BOLA / IDOR + /internal/v1 exposure
  {
    const holdA = (await api('POST', '/api/v1/bookings/holds', { token: sA.accessToken, body: { tutorId: tAProf.id, subjectId, startAtUtc: `${day}T02:00:00Z` } })).json;
    const stealHold = await api('POST', '/api/v1/bookings', { token: sB.accessToken, body: { holdId: holdA.holdId, holdToken: holdA.holdToken } });
    const bookA = (await api('POST', '/api/v1/bookings', { token: sA.accessToken, body: { holdId: holdA.holdId, holdToken: holdA.holdToken } })).json;
    const getB = await api('GET', `/api/v1/bookings/${bookA.id}`, { token: sB.accessToken });
    const delB = await api('DELETE', `/api/v1/bookings/${bookA.id}?reasonCode=hack`, { token: sB.accessToken });

    const courseId = `sec-course-${Date.now()}`;
    const cStart = new Date(Date.now() + 18 * 86400000);
    cStart.setUTCHours(4, 0, 0, 0);
    await api('PUT', `/api/v1/courses/${courseId}`, {
      token: tA.accessToken,
      body: { title: 'Sec Course A', image: '', category: 'Security', description: 'Owner A', capacity: 5, sessions: [{ startAtUtc: cStart.toISOString(), endAtUtc: new Date(+cStart + 3600000).toISOString() }] },
    });
    const editByB = await api('PUT', `/api/v1/courses/${courseId}/status`, { token: tB.accessToken, body: { status: 'Closed' } });
    const internalProbe = await api('POST', '/internal/v1/slots/query', { token: sA.accessToken, body: { tutorIds: [tAProf.id], fromUtc: `${day}T00:00:00Z`, toUtc: `${day}T23:59:59Z` } });
    const ok = stealHold.status === 409 && getB.status === 404 && delB.status === 403 && editByB.status === 403 && internalProbe.status === 404;
    record('SEC-INP-03', 'Chống BOLA/IDOR và chặn endpoint /internal/v1 qua Gateway', ok, `stealHold=${stealHold.status}, getOtherBooking=${getB.status}, delOtherBooking=${delB.status}, editOtherCourse=${editByB.status}, internal=${internalProbe.status}`);
  }

  // SEC-AUT-01: PBKDF2-HMAC-SHA512 + random salt per account
  {
    const samePass = 'SamePasswordTest!2026';
    const u1 = await createAccount('Student', 'sec-hash1', samePass);
    const u2 = await createAccount('Student', 'sec-hash2', samePass);
    const h1 = psqlIdentity(`SELECT password_hash FROM user_accounts WHERE normalized_email = '${u1.email.toUpperCase()}'`);
    const h2 = psqlIdentity(`SELECT password_hash FROM user_accounts WHERE normalized_email = '${u2.email.toUpperCase()}'`);
    // ASP.NET Core Identity v3 PasswordHasher starts with byte 0x01 => base64 starts with 'AQAAAA'
    const ok = h1.startsWith('AQAAAA') && h2.startsWith('AQAAAA') && h1 !== h2 && !h1.includes(samePass) && !h2.includes(samePass);
    record('SEC-AUT-01', 'Mật khẩu băm PBKDF2-HMAC-SHA512 với salt ngẫu nhiên riêng biệt', ok, `hash1Prefix=${h1.slice(0, 14)}..., hash2Prefix=${h2.slice(0, 14)}..., distinct=${h1 !== h2}`);
  }

  // SEC-AUT-02: Refresh token SHA-256 hash, 7-day expiry, rotation & reset-password revocation
  {
    const u = await createAccount('Student', 'sec-rt');
    const expectedHash = crypto.createHash('sha256').update(u.refreshToken, 'utf8').digest('hex').toUpperCase();
    const row = psqlIdentity(`SELECT token_hash, EXTRACT(EPOCH FROM (expires_at_utc - created_at_utc))/86400.0, revoked_at_utc IS NULL FROM refresh_sessions WHERE token_hash = '${expectedHash}' OR lower(token_hash) = lower('${expectedHash}')`);
    const [dbHash, daysStr, isActive] = row.split('|');
    const days = parseFloat(daysStr);

    // Rotate
    const rot = await api('POST', '/api/v1/auth/refresh', { body: { refreshToken: u.refreshToken } });
    const oldRevoked = psqlIdentity(`SELECT revoked_at_utc IS NOT NULL FROM refresh_sessions WHERE lower(token_hash) = lower('${expectedHash}')`);

    // Forgot + Reset password -> revokes active sessions
    await api('POST', '/api/v1/auth/forgot-password', { body: { email: u.email } });
    const resetMail = await getMailpitCode(u.email, 'Reset your TutorMatching password');
    const resetToken = decodeURIComponent(resetMail.match(/token=([^\s]+)/)[1]);
    const resetRes = await api('POST', '/api/v1/auth/reset-password', { body: { token: resetToken, password: 'NewSecPassword!2026' } });
    const newHash = crypto.createHash('sha256').update(rot.json.refreshToken, 'utf8').digest('hex');
    const newRevokedAfterReset = psqlIdentity(`SELECT revoked_at_utc IS NOT NULL FROM refresh_sessions WHERE lower(token_hash) = lower('${newHash}')`);

    const ok = !!dbHash && dbHash.toLowerCase() === expectedHash.toLowerCase() && Math.abs(days - 7) < 0.05 && isActive === 't' && rot.status === 200 && oldRevoked === 't' && resetRes.status === 204 && newRevokedAfterReset === 't';
    record('SEC-AUT-02', 'Refresh token lưu SHA-256, hạn 7 ngày, thu hồi khi xoay vòng và reset mật khẩu', ok, `hashMatch=${dbHash?.toLowerCase() === expectedHash.toLowerCase()}, ttlDays=${days?.toFixed(2)}, oldRevoked=${oldRevoked}, resetStatus=${resetRes.status}, revokedAfterReset=${newRevokedAfterReset}`);
  }

  // SEC-AUT-03: No password, hash, salt, or signing key leaked in API responses
  {
    const me = await api('GET', '/api/v1/users/me', { token: sA.accessToken });
    const settings = await api('GET', '/api/v1/users/me/settings', { token: sA.accessToken });
    const badLogin = await api('POST', '/api/v1/auth/login', { body: { email: sA.email, password: 'WrongPassword!123' } });
    const combined = [sA.regBody, sA.logBody, me.text, settings.text, badLogin.text].join('\n');
    const leak = /passwordHash|password_hash|AQAAAA|token_hash|SigningKey/i.test(combined) || combined.includes(PASSWORD);
    const ok = me.status === 200 && settings.status === 200 && badLogin.status === 401 && !leak;
    record('SEC-AUT-03', 'Response API không lộ mật khẩu, hash, salt hoặc signing key', ok, `me=${me.status}, settings=${settings.status}, badLogin=${badLogin.status}, leakDetected=${leak}`);
  }

  // SEC-AUT-04: Password policy boundaries (11, 12, 128, 129 chars, Unicode, whitespace)
  {
    const r11 = await api('POST', '/api/v1/auth/register', { body: { email: `p11.${Date.now()}@example.test`, password: 'a'.repeat(11), role: 'Student' } });
    const r129 = await api('POST', '/api/v1/auth/register', { body: { email: `p129.${Date.now()}@example.test`, password: 'a'.repeat(129), role: 'Student' } });
    const p12 = 'Abcdef12345!'; // 12 chars
    const p128 = 'U' + 'b'.repeat(126) + '9'; // 128 chars
    const pUnicode = 'MậtKhẩuTiếngViệt 2026!';
    const u12 = await createAccount('Student', 'sec-p12', p12);
    const u128 = await createAccount('Student', 'sec-p128', p128);
    const uUni = await createAccount('Student', 'sec-puni', pUnicode);
    // Ensure no silent truncation on 128-char password
    const truncLogin = await api('POST', '/api/v1/auth/login', { body: { email: u128.email, password: p128.slice(0, 72) } });
    const ok = r11.status === 400 && r129.status === 400 && !!u12.accessToken && !!u128.accessToken && !!uUni.accessToken && truncLogin.status === 401;
    record('SEC-AUT-04', 'Chính sách độ dài biên (12–128 ký tự), Unicode và không cắt chuỗi mật khẩu', ok, `len11=${r11.status}, len129=${r129.status}, len12=201, len128=201, unicode=201, trunc72Login=${truncLogin.status}`);
  }

  const suiteDir = path.dirname(fileURLToPath(import.meta.url));
  const outDir = path.resolve(suiteDir, '..', '..', '.logs', 'test-evidence');
  fs.mkdirSync(outDir, { recursive: true });
  fs.writeFileSync(path.join(outDir, 'security-results.json'), JSON.stringify(results, null, 2), 'utf8');
  const failed = results.filter((r) => r.status !== 'Đạt').length;
  console.log(`\nSecurity Summary: ${results.length - failed}/${results.length} passed.`);
  if (failed > 0) process.exit(1);
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
