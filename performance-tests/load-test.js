import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '30s', target: 10 },   // Ramp up to 10 users
    { duration: '1m', target: 20 },    // Stay at 20 users
    { duration: '1m', target: 50 },    // Ramp up to 50 users
    { duration: '30s', target: 0 },    // Ramp down
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'], // 95% of requests under 500ms
    http_req_failed: ['rate<0.01'],   // Less than 1% failure rate
  },
};

const BASE_URL = 'http://localhost:5009';

export default function () {
  const username = `user_${__VU}_${__ITER}`;
  
  // Register
  const registerPayload = JSON.stringify({
    username: username,
    email: `${username}@example.com`,
    displayName: `Test User ${__VU}`,
    password: 'Password123!',
  });

  const registerRes = http.post(`${BASE_URL}/api/Auth/register`, registerPayload, {
    headers: { 'Content-Type': 'application/json' },
  });

  check(registerRes, {
    'register status is 200': (r) => r.status === 200,
  });

  // Login
  const loginPayload = JSON.stringify({
    username: username,
    password: 'Password123!',
  });

  const loginRes = http.post(`${BASE_URL}/api/Auth/login`, loginPayload, {
    headers: { 'Content-Type': 'application/json' },
  });

  check(loginRes, {
    'login status is 200': (r) => r.status === 200,
  });

  sleep(1);
}
