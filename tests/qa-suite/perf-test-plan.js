import http from 'k6/http';
import { check, sleep } from 'k6';
import { Rate } from 'k6/metrics';

const BASE = __ENV.BASE_URL || 'http://host.docker.internal:8080';
const SCENARIO = __ENV.SCENARIO || 'PERF-SEARCH-01';
const RUN_ID = __ENV.RUN_ID || String(Date.now());
const PASSWORD = __ENV.PASSWORD || 'PerfTestPlan!2026';

const FIXTURE = __ENV.FIXTURE_FILE
  ? JSON.parse(open(__ENV.FIXTURE_FILE))
  : __ENV.FIXTURE_JSON
    ? JSON.parse(__ENV.FIXTURE_JSON)
    : {};

export const unexpected_errors = new Rate('unexpected_errors');

const baseStats = ['avg', 'min', 'med', 'max', 'p(95)', 'p(99)'];

const scenarioConfigs = {
  'PERF-AUTH-01': {
    summaryTrendStats: baseStats,
    scenarios: { default: { executor: 'constant-vus', vus: 10, duration: '30s' } },
    thresholds: { http_req_duration: ['p(95)<1200', 'p(99)<2400'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-AUTH-02': {
    summaryTrendStats: baseStats,
    scenarios: {
      default: {
        executor: 'ramping-vus',
        startVUs: 5,
        stages: [{ duration: '15s', target: 20 }, { duration: '15s', target: 20 }],
      },
    },
    thresholds: { http_req_duration: ['p(95)<1200', 'p(99)<2400'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-SEARCH-01': {
    summaryTrendStats: baseStats,
    scenarios: { default: { executor: 'constant-vus', vus: 20, duration: '30s' } },
    thresholds: { http_req_duration: ['p(95)<1000', 'p(99)<2000'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-SEARCH-02': {
    summaryTrendStats: baseStats,
    scenarios: {
      default: {
        executor: 'ramping-vus',
        startVUs: 5,
        stages: [{ duration: '15s', target: 25 }, { duration: '15s', target: 25 }],
      },
    },
    thresholds: { http_req_duration: ['p(95)<1000', 'p(99)<2000'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-BOOK-01': {
    summaryTrendStats: baseStats,
    scenarios: { default: { executor: 'constant-vus', vus: 5, duration: '20s' } },
    thresholds: { http_req_duration: ['p(95)<1000', 'p(99)<2000'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-BOOK-02': {
    summaryTrendStats: baseStats,
    scenarios: { default: { executor: 'per-vu-iterations', vus: 20, iterations: 10, maxDuration: '60s' } },
    thresholds: { http_req_duration: ['p(95)<1000', 'p(99)<2000'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-BOOK-03': {
    summaryTrendStats: baseStats,
    scenarios: { default: { executor: 'per-vu-iterations', vus: 20, iterations: 10, maxDuration: '60s' } },
    thresholds: { http_req_duration: ['p(95)<1000', 'p(99)<2000'], unexpected_errors: ['rate<0.01'] },
  },
  'PERF-BOOK-04': {
    summaryTrendStats: baseStats,
    scenarios: { default: { executor: 'constant-vus', vus: 6, duration: '20s' } },
    thresholds: { http_req_duration: ['p(95)<1200', 'p(99)<2400'], unexpected_errors: ['rate<0.01'] },
  },
};

export const options = scenarioConfigs[SCENARIO];

const jsonHeaders = (token) => {
  const h = { 'Content-Type': 'application/json' };
  if (token) h.Authorization = `Bearer ${token}`;
  return h;
};

export default function () {
  if (SCENARIO === 'PERF-AUTH-01') {
    sleep((__VU - 1) * 0.15);
    const email = `perf.reg.${RUN_ID}.${__VU}.${__ITER}@example.test`;
    const res = http.post(
      `${BASE}/api/v1/auth/register`,
      JSON.stringify({ email, password: PASSWORD, role: 'Student', fullName: `Perf User ${__VU}` }),
      { headers: jsonHeaders() },
    );
    const ok = check(res, { 'register 201': (r) => r.status === 201 });
    unexpected_errors.add(!ok);
    sleep(6.5);
    return;
  }

  if (SCENARIO === 'PERF-AUTH-02') {
    sleep((__VU - 1) * 0.15);
    const users = FIXTURE.students || [];
    const u = users[(__VU - 1) % users.length];
    const res = http.post(
      `${BASE}/api/v1/auth/login`,
      JSON.stringify({ email: u.email, password: PASSWORD }),
      { headers: jsonHeaders() },
    );
    const ok = check(res, { 'login 200': (r) => r.status === 200 });
    unexpected_errors.add(!ok);
    sleep(8.5);
    return;
  }

  if (SCENARIO === 'PERF-SEARCH-01') {
    const token = FIXTURE.students[(__VU - 1) % FIXTURE.students.length].token;
    const res = http.get(
      `${BASE}/api/v1/search/available-tutors?subjectId=${FIXTURE.subjectId}&date=${FIXTURE.date}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10`,
      { headers: jsonHeaders(token) },
    );
    const ok = check(res, { 'search 200': (r) => r.status === 200 });
    unexpected_errors.add(!ok);
    sleep(0.2);
    return;
  }

  if (SCENARIO === 'PERF-SEARCH-02') {
    const token = FIXTURE.students[(__VU - 1) % FIXTURE.students.length].token;
    const res = http.get(
      `${BASE}/api/v1/search/available-tutors?subjectId=${FIXTURE.subjectId}&date=${FIXTURE.date}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10&query=Perf&sort=earliest`,
      { headers: jsonHeaders(token) },
    );
    const ok = check(res, { 'filtered search 200': (r) => r.status === 200 });
    unexpected_errors.add(!ok);
    sleep(0.2);
    return;
  }

  if (SCENARIO === 'PERF-BOOK-01') {
    const idx = (__VU - 1) % FIXTURE.students.length;
    const token = FIXTURE.students[idx].token;
    const slot = FIXTURE.independentSlots[idx];
    sleep(idx * 0.2);
    const hRes = http.post(
      `${BASE}/api/v1/bookings/holds`,
      JSON.stringify({ tutorId: FIXTURE.tutorId, subjectId: FIXTURE.subjectId, startAtUtc: slot }),
      { headers: jsonHeaders(token) },
    );
    const hOk = check(hRes, { 'hold 201 or 503 lock': (r) => r.status === 201 || r.status === 503 });
    unexpected_errors.add(!hOk);
    if (hRes.status === 201) {
      const h = hRes.json();
      let dRes = http.del(
        `${BASE}/api/v1/bookings/holds/${h.holdId}?holdToken=${encodeURIComponent(h.holdToken)}`,
        null,
        { headers: jsonHeaders(token) },
      );
      for (let retry = 0; retry < 3 && dRes.status === 503; retry++) {
        sleep(0.25);
        dRes = http.del(
          `${BASE}/api/v1/bookings/holds/${h.holdId}?holdToken=${encodeURIComponent(h.holdToken)}`,
          null,
          { headers: jsonHeaders(token) },
        );
      }
      const dOk = check(dRes, { 'release 204': (r) => r.status === 204 });
      unexpected_errors.add(!dOk);
    }
    sleep(0.8);
    return;
  }

  if (SCENARIO === 'PERF-BOOK-02') {
    const token = FIXTURE.students[(__VU - 1) % FIXTURE.students.length].token;
    const slot = FIXTURE.contentionSlots[__ITER % FIXTURE.contentionSlots.length];
    const res = http.post(
      `${BASE}/api/v1/bookings/holds`,
      JSON.stringify({ tutorId: FIXTURE.tutorId, subjectId: FIXTURE.subjectId, startAtUtc: slot }),
      { headers: jsonHeaders(token) },
    );
    const ok = check(res, { 'hold 201 or 409/503 contention': (r) => r.status === 201 || r.status === 409 || r.status === 503 });
    unexpected_errors.add(!ok);
    return;
  }

  if (SCENARIO === 'PERF-BOOK-03') {
    const hold = FIXTURE.idempotentHolds[__ITER % FIXTURE.idempotentHolds.length];
    const res = http.post(
      `${BASE}/api/v1/bookings`,
      JSON.stringify({ holdId: hold.holdId, holdToken: hold.holdToken }),
      { headers: jsonHeaders(hold.token) },
    );
    const ok = check(res, { 'confirm 201/200 or 503 lock': (r) => r.status === 201 || r.status === 200 || r.status === 503 });
    unexpected_errors.add(!ok);
    return;
  }

  if (SCENARIO === 'PERF-BOOK-04') {
    const idx = (__VU - 1) % FIXTURE.students.length;
    const token = FIXTURE.students[idx].token;
    const slot = FIXTURE.lifecycleSlots[idx];
    sleep(idx * 0.25);
    const sRes = http.get(
      `${BASE}/api/v1/search/available-tutors?subjectId=${FIXTURE.subjectId}&date=${FIXTURE.date}&timezone=Asia/Ho_Chi_Minh&page=1&pageSize=10`,
      { headers: jsonHeaders(token) },
    );
    const hRes = http.post(
      `${BASE}/api/v1/bookings/holds`,
      JSON.stringify({ tutorId: FIXTURE.tutorId, subjectId: FIXTURE.subjectId, startAtUtc: slot }),
      { headers: jsonHeaders(token) },
    );
    let flowOk = sRes.status === 200 && (hRes.status === 201 || hRes.status === 503);
    if (hRes.status === 201) {
      const h = hRes.json();
      let bRes = http.post(
        `${BASE}/api/v1/bookings`,
        JSON.stringify({ holdId: h.holdId, holdToken: h.holdToken }),
        { headers: jsonHeaders(token) },
      );
      for (let retry = 0; retry < 3 && bRes.status === 503; retry++) {
        sleep(0.25);
        bRes = http.post(
          `${BASE}/api/v1/bookings`,
          JSON.stringify({ holdId: h.holdId, holdToken: h.holdToken }),
          { headers: jsonHeaders(token) },
        );
      }
      flowOk = flowOk && bRes.status === 201;
      if (bRes.status === 201) {
        const b = bRes.json();
        let cRes = http.del(
          `${BASE}/api/v1/bookings/${b.id}?reasonCode=perf_cleanup`,
          null,
          { headers: jsonHeaders(token) },
        );
        for (let retry = 0; retry < 3 && cRes.status === 503; retry++) {
          sleep(0.25);
          cRes = http.del(
            `${BASE}/api/v1/bookings/${b.id}?reasonCode=perf_cleanup`,
            null,
            { headers: jsonHeaders(token) },
          );
        }
        flowOk = flowOk && cRes.status === 204;
      }
    }
    const ok = check(sRes, { 'lifecycle ok': () => flowOk });
    unexpected_errors.add(!ok);
    sleep(1.0);
  }
}
