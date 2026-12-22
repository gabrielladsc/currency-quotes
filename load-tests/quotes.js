// Holds many SignalR clients connected while others request the latest quotes.
// Run: docker compose --profile load-test run --rm load-test
import { check } from 'k6';
import exec from 'k6/execution';
import http from 'k6/http';
import { Counter, Rate } from 'k6/metrics';
import { WebSocket } from 'k6/websockets';

const BASE_URL = __ENV.BASE_URL || 'http://web:8080';
const CLIENTS = Number(__ENV.CLIENTS || 3000);
const RAMP_SECONDS = Number(__ENV.RAMP_SECONDS || 60);
// Time with every client connected.
const HOLD_SECONDS = Number(__ENV.HOLD_SECONDS || 180);
const REQUESTS_PER_SECOND = Number(__ENV.REQUESTS_PER_SECOND || 100);

// One virtual user drives many sockets, which keeps the memory of the load generator low.
const CLIENTS_PER_VIRTUAL_USER = 50;
const HUB_URL = `${BASE_URL.replace('http', 'ws')}/hubs/quotes`;
// SignalR JSON protocol.
const FRAME_END = '\u001e';
const PING = JSON.stringify({ type: 6 }) + FRAME_END;
const PING_INTERVAL_MS = 10000;

const connectedClients = new Rate('clients_connected');
const updatedClients = new Rate('clients_updated');
const heldClients = new Rate('clients_held_to_the_end');
const reportedClients = new Counter('clients_reported');

export const options = {
  scenarios: {
    realtime: {
      executor: 'per-vu-iterations',
      exec: 'holdConnections',
      vus: Math.ceil(CLIENTS / CLIENTS_PER_VIRTUAL_USER),
      iterations: 1,
      maxDuration: `${RAMP_SECONDS + HOLD_SECONDS + 60}s`,
    },
    requests: {
      executor: 'constant-arrival-rate',
      exec: 'readQuotes',
      rate: REQUESTS_PER_SECOND,
      duration: `${RAMP_SECONDS + HOLD_SECONDS}s`,
      preAllocatedVUs: 50,
      maxVUs: 200,
    },
  },
  thresholds: {
    clients_connected: ['rate>=0.99'],
    clients_updated: ['rate>=0.99'],
    clients_held_to_the_end: ['rate>=0.99'],
    // The rates above mean nothing if some clients never report.
    clients_reported: [`count>=${CLIENTS}`],
    http_req_failed: ['rate<0.01'],
    'http_req_duration{scenario:requests}': ['p(95)<500'],
  },
};

function connectClient(millisecondsUntilEnd) {
  const socket = new WebSocket(HUB_URL);
  let isConnected = false;
  let isUpdated = false;
  let isClosing = false;
  let pingTimer;

  socket.onopen = () => {
    socket.send(JSON.stringify({ protocol: 'json', version: 1 }) + FRAME_END);
    pingTimer = setInterval(() => {
      // The server may be closing the socket already.
      if (socket.readyState === 1) {
        socket.send(PING);
      }
    }, PING_INTERVAL_MS);
  };
  socket.onmessage = (event) => {
    for (const frame of event.data.split(FRAME_END).filter(Boolean)) {
      const message = JSON.parse(frame);
      // The handshake is answered with an empty object.
      isConnected = isConnected || Object.keys(message).length === 0;
      isUpdated = isUpdated || message.target === 'QuotesUpdated';
    }
  };
  socket.onerror = () => {};

  const endTimer = setTimeout(() => {
    isClosing = true;
    clearInterval(pingTimer);
    socket.close();
  }, millisecondsUntilEnd);

  socket.onclose = () => {
    clearInterval(pingTimer);
    clearTimeout(endTimer);
    connectedClients.add(isConnected);
    updatedClients.add(isUpdated);
    heldClients.add(isConnected && isClosing);
    reportedClients.add(1);
  };
}

export function holdConnections() {
  const firstClient = exec.scenario.iterationInTest * CLIENTS_PER_VIRTUAL_USER;
  const lastClient = Math.min(firstClient + CLIENTS_PER_VIRTUAL_USER, CLIENTS);
  const totalMilliseconds = (RAMP_SECONDS + HOLD_SECONDS) * 1000;

  for (let client = firstClient; client < lastClient; client++) {
    // Arrivals are spread over the ramp.
    const delay = (client / CLIENTS) * RAMP_SECONDS * 1000;
    setTimeout(() => connectClient(totalMilliseconds - delay), delay);
  }
}

export function readQuotes() {
  const response = http.get(`${BASE_URL}/api/quotes`);
  check(response, { 'quotes are returned': (answer) => answer.status === 200 });
}
