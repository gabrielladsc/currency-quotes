# Load test

## How to run

```
docker compose up -d --build --scale api=3
docker compose --profile load-test run --rm load-test
```

The script is `load-tests/quotes.js` (k6 2.4.0). Inside the Compose network it goes through Nginx, like a browser.

- 3,000 SignalR clients over WebSocket, arriving during 60 s and then all connected for 180 s.
- 100 `GET /api/quotes` requests per second for the whole 240 s.

`LOAD_TEST_CLIENTS` and `LOAD_TEST_HOLD_SECONDS` change the size of the run.

## Machine

Intel Core i5-1035G1 (4 cores, 8 threads), 16 GB of RAM, Windows 11 with Docker Desktop 29.10.2 limited to 8 CPUs and 7.6 GB. The load generator ran on the same machine as the application.

## Results (2026-12-22)

| Target | Required | Measured |
|---|---|---|
| Clients that connected | at least 99% | 3,000 of 3,000 |
| Clients that received an update | at least 99% | 3,000 of 3,000 |
| Clients still connected at the end | at least 99% | 3,000 of 3,000 |
| Failed HTTP requests | under 1% | 0 of 24,001 |
| `GET /api/quotes` p95 | under 500 ms | 4.56 ms (maximum 311 ms) |

All thresholds passed.

At full load, each of the three API instances held 1,001 connections to Nginx. Sampled once, 150 s into the run:

| Container | CPU (100% = one thread) | Memory |
|---|---|---|
| Each API instance | 17% to 18% | 162 to 214 MB |
| Nginx | 15% | 158 MB |
| Redis | 2% | 17 MB |
| k6 | 33% | 323 MB |

## External calls under load

The worker called AwesomeAPI 4 times in the 4 minutes of the run, one call per cycle. The number of users does not change it.

## Single worker

`docker compose up -d --scale worker=2` is refused, because the service has a fixed container name.

## What the first run showed

With plain round robin, the three instances held about 750, 30 and 2,230 connections: the regular rhythm of the test lined up with the rotation, and nearly every WebSocket went to the same instance. Nginx now uses `least_conn`, which suits long-lived connections.

## Limits of this measurement

- 3,000 clients is the target that was tested, not the capacity of the system. CPU and memory had room left, but no larger run was made.
- Client and server shared one machine and one virtual network, so there is no real network latency.
- Updates arrive once a minute. A shorter interval would raise the outgoing traffic in proportion.
- The authentication limit is per client address. It was not part of this test.
