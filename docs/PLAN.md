# Technical Plan

Requirements, business rules and code conventions are in `CLAUDE.md`. This document covers how the system is built and in what order.

## 1. Architecture

```mermaid
flowchart LR
  subgraph Browser
    SPA["Angular SPA"]
  end
  WEB["web: Nginx<br/>static files + load balancer"]
  subgraph Stateless["api: N instances"]
    API["ASP.NET Core<br/>REST + SignalR hub + relay"]
  end
  WORKER["worker: exactly 1<br/>collection loop"]
  EXTERNAL(["AwesomeAPI"])
  REDIS[("Redis<br/>latest snapshot + pub/sub")]
  MONGO[("MongoDB<br/>quote history")]
  POSTGRES[("PostgreSQL<br/>users, favorites")]

  SPA -- "HTTP + WebSocket" --> WEB
  WEB --> API
  WORKER -- "1 request per cycle" --> EXTERNAL
  WORKER -- "history points" --> MONGO
  WORKER -- "snapshot + publish" --> REDIS
  REDIS -- "subscription" --> API
  API -- "latest snapshot" --> REDIS
  API -- "history" --> MONGO
  API -- "users, favorites" --> POSTGRES
```

Collection cycle: fetch all currencies, write history to MongoDB, replace the snapshot in Redis, publish it. Each API instance receives the message and sends it to the clients connected to itself. On failure the cycle logs and leaves the last snapshot untouched. A currency missing from an answer keeps its previous quote in the snapshot, with its original time.

## 2. Decisions

| Decision | Reason |
|---|---|
| .NET 10, Angular 21 | LTS runtime, and the versions already installed |
| Separate `Worker` process, same solution | The API can scale without multiplying collectors. It is a second entry point over the same layers, not a microservice |
| One worker, enforced by `container_name` in Compose | Compose refuses to scale a service with a fixed container name. No distributed lock is needed, since writes are idempotent |
| 60 s default interval, 30 s minimum | Without a key, responses are cached, so faster polling returns the same content. Observed on 2026-12-22: the cache allows 5 minutes and may first serve an older copy while revalidating, despite the documented 1 minute. At 30 s a key uses about 86,400 of its 100,000 monthly requests |
| Regular MongoDB collections with unique keys | Time series collections reject unique indexes (confirmed on `mongo:8`). At most about 17,000 points a day do not need them |
| Redis pub/sub relay instead of the SignalR backplane | There is one broadcast type and one publisher. The worker stays free of SignalR, and each API instance only sends to its own clients. The backplane becomes worthwhile if instances ever need to message each other's users or groups |
| Full snapshot in every message | About 2 to 3 KB for 12 currencies. A lost message is repaired by the next one |
| WebSockets only with `skipNegotiation` | Removes the need for sticky sessions with several instances. When WebSockets are blocked, the client polls `GET /api/quotes` every 60 s |
| Nginx `web` container as the only published port | It balances the API, avoids CORS, and lets `--scale api=3` work without a port clash |
| Migration as a one-shot container using the API image | Schema changes run once, before any API instance starts |
| Demo user created by an optional, idempotent seeder | A user inside an EF migration would also reach production. The seeder is controlled by configuration |
| `PasswordHasher<T>` and JWT, without full ASP.NET Core Identity | Two tables and two endpoints do not justify the whole framework |
| Built-in OpenAPI document with Swagger UI | Chosen by the owner. Only the UI package is needed, since ASP.NET Core generates the document |
| Chart.js used directly in one wrapper component | Small, and avoids a third-party Angular wrapper tied to an Angular version |
| SCSS with CSS variables, no component library | Few screens. The approved prototype follows Material Design patterns and defines the tokens |

### Corrections to the earlier plan

- The 30 s default cycle, time series collection, `--scale api=3` with a fixed port, and "worker inside the API" option are replaced as described above.
- On a cache miss the API called AwesomeAPI. Many users arriving with a cold cache would all trigger external calls. It now answers 503 and the worker fills the cache.
- The demo user was part of a migration. It is now an optional seed.
- Daily and per-minute points shared one collection, which would distort the chart. They are now separate.
- Nginx defaults to 1,024 connections per worker process, and each proxied WebSocket uses two. The limit must be raised.

## 3. Currencies

The catalog is a single list in `Domain` with code and Portuguese display name:

USD, EUR, GBP, JPY, CHF, CAD, AUD, CNY, ARS, MXN, BTC, ETH.

All 12 pairs against BRL were confirmed on the live API on 2026-12-22. Fiat quotes stop on weekends; BTC and ETH keep moving, so the live update stays visible.

## 4. Data model

**PostgreSQL**

| Table | Columns |
|---|---|
| `users` | `id` uuid PK, `name` varchar(100), `email` varchar(254) unique (normalized), `password_hash` text, `created_at` timestamptz |
| `favorite_currencies` | `user_id` uuid FK (cascade delete), `currency_code` varchar(10), `created_at` timestamptz, PK (`user_id`, `currency_code`) |

**MongoDB** (prices as `Decimal128`)

| Collection | Document | Indexes |
|---|---|---|
| `intraday_quotes` | `currencyCode`, `bid`, `ask`, `quotedAt` | Unique (`currencyCode`, `quotedAt`); TTL of 7 days on `quotedAt` |
| `daily_quotes` | `currencyCode`, `date` (`YYYY-MM-DD`), `bid`, `high`, `low`, `quotedAt` | Unique (`currencyCode`, `date`) |

- Each cycle inserts an intraday point only if (`currencyCode`, `quotedAt`) is new, and upserts the daily point of that quote's date. An older `quotedAt` never overwrites a newer daily point.
- Backfill at every worker start: `/json/daily/{pair}/90` and `/json/{pair}/100` per currency, sequentially, 24 requests in total. Without a key the provider rejects bursts with 429, so the worker pauses between currencies and retries the failed ones later (`HistoryBackfill` options). Upserts make it repeatable and close daily gaps left by downtime. One currency failing does not stop the others or the collection loop.
- 100 intraday points cover roughly 80 minutes, so the 24-hour chart starts short and fills up as the worker runs.

**Redis**

| Name | Type | Content |
|---|---|---|
| `quotes:latest` | String, no expiration | Snapshot JSON |
| `quotes:updated` | Pub/sub channel | Same snapshot JSON |

No expiration, because a stale quote with its time is better than an empty screen.

## 5. API contract

Base path `/api`. JSON in camelCase, UTC ISO 8601 instants. Documentation at `/swagger`, document at `/openapi/v1.json`.

| Endpoint | Auth | Success | Errors |
|---|---|---|---|
| `GET /api/currencies` | no | 200 `[{ code, name }]` | |
| `GET /api/quotes` | no | 200 snapshot | 503 `quotes_unavailable` |
| `GET /api/quotes/{currencyCode}/history?period=30d` | no | 200 history | 400 `invalid_period`, 404 `currency_not_found` |
| `POST /api/auth/register` | no | 201 session | 400 `validation_failed`, 409 `email_already_registered` |
| `POST /api/auth/login` | no | 200 session | 400 `validation_failed`, 401 `invalid_credentials` |
| `GET /api/me/favorites` | yes | 200 `["USD", "BTC"]` | 401 |
| `PUT /api/me/favorites/{currencyCode}` | yes | 204 | 401, 404 `currency_not_found` |
| `DELETE /api/me/favorites/{currencyCode}` | yes | 204 | 401 |
| `GET /health/live`, `GET /health/ready` | no | 200 | 503 |

`period` is `24h` (intraday), `7d`, `30d` (default) or `90d` (daily).

```json
// Snapshot
{
  "fetchedAt": "2026-12-22T16:10:36Z",
  "isStale": false,
  "quotes": [
    { "currencyCode": "USD", "name": "Dólar americano", "bid": 5.6618, "ask": 5.6626,
      "high": 5.6777, "low": 5.6419, "changePercentage": 0.352717, "quotedAt": "2026-12-22T16:10:35Z" }
  ]
}
// History: high and low are null for 24h
{ "currencyCode": "USD", "period": "30d",
  "points": [{ "quotedAt": "2026-12-21T22:30:05Z", "bid": 5.6419, "high": 5.6894, "low": 5.6416 }] }
// Session
{ "accessToken": "...", "expiresAt": "2026-12-22T17:10:36Z", "user": { "name": "...", "email": "..." } }
```

The access token lasts 60 minutes, without refresh tokens, and is kept in `sessionStorage`. The README records the trade-off: simple, but readable by injected scripts, so production would favor an HttpOnly cookie.

Nginx limits `/api/auth/` by client IP and answers 429. One limit at the single entry point avoids a separate counter in every API instance.

## 6. SignalR contract

- Hub `/hubs/quotes`, anonymous, server to client only.
- Event `QuotesUpdated`, payload identical to the snapshot of `GET /api/quotes`, sent after every successful cycle even if prices are unchanged. It doubles as a freshness signal.
- Client: connect with WebSockets only and `skipNegotiation`, then load `GET /api/quotes`. Keep whichever snapshot has the latest `fetchedAt`. Load again after each reconnection.
- Reconnection: automatic, with increasing delays plus random jitter and no attempt limit, so a restart does not bring every client back at once. The first connection is retried too, since automatic reconnection does not cover it.
- The client marks quotes as stale after 3 minutes without a snapshot.

## 7. Configuration

Compose has working defaults for everything. `.env` is optional, and `.env.example` documents it.

| Variable | Default | Used by |
|---|---|---|
| `WEB_PORT` | `8080` | Published port |
| `AWESOMEAPI_URL` | `https://economia.awesomeapi.com.br/` | Worker |
| `AWESOMEAPI_KEY` | empty | Worker; sent as `x-api-key` only when set |
| `QUOTE_COLLECTION_INTERVAL_SECONDS` | `60` (minimum 30) | Worker |
| `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB` | development values, `currency_quotes` | PostgreSQL, API, migrator |
| `MONGO_DATABASE` | `currency_quotes` | API, worker, migrator |
| `JWT_SIGNING_KEY` | development-only value, at least 32 bytes | API |
| `JWT_ISSUER`, `JWT_AUDIENCE`, `JWT_LIFETIME_MINUTES` | `currency-quotes`, `currency-quotes-web`, `60` | API |
| `SEED_DEMO_USER` | `true` in Compose, `false` in code | Migrator |
| `DEMO_USER_NAME`, `DEMO_USER_EMAIL`, `DEMO_USER_PASSWORD` | the evaluation account | Migrator |

Compose maps them to .NET keys such as `QuoteCollection__IntervalSeconds`. Invalid options stop the process at startup with a clear message.

## 8. Scalability

1. External calls are constant: one per cycle for one user or 100,000.
2. Reads of current quotes come from Redis. History queries are indexed and return at most about 1,500 points.
3. The API holds no session state, so instances can be added freely. Each relays updates to its own connections.
4. Nginx uses an `upstream` with `zone`, `server api:8080 resolve` and Docker's resolver, so new instances are found without a restart. It balances by `least_conn`, because WebSockets are long-lived. `resolve` needs Nginx 1.27.3 or later. Set `worker_connections` to 16384 and a matching `worker_rlimit_nofile`.
5. Evidence: a k6 script opens WebSocket connections and calls `GET /api/quotes` against `--scale api=3`.

**Load test target:** 3,000 simultaneous WebSocket clients for at least 3 minutes; at least 99% connect and receive an update; HTTP failures under 1%; `GET /api/quotes` p95 under 500 ms. The README reports measured results and the machine used, whatever they are.

**Known limits, to state in the README:** one worker is a single point of failure for freshness, not for availability; Redis, PostgreSQL and MongoDB run as single nodes; Nginx is a single entry point.

## 9. Tests

| Level | Covers |
|---|---|
| Unit: Domain and Application | Collection use case (success, failure, unchanged quote), staleness, period selection, registration, login, favorites |
| Unit: Infrastructure | AwesomeAPI mapping from recorded JSON: string numbers, seconds and milliseconds, omitted fields, 404, timeout |
| Integration | Redis snapshot and pub/sub, MongoDB idempotency and queries, EF Core constraints, all endpoints, a hub client receiving a published snapshot |
| Frontend | Snapshot store, reconnection and polling fallback, price formatting, quote row, chart mapping, auth forms, favorites rollback |
| Load | k6, run manually, not in CI |

CI on GitHub Actions builds and tests the backend and frontend, and builds the images.

## 10. Docker delivery

| Service | Image | Notes |
|---|---|---|
| `postgres` | `postgres:17` | Volume, healthcheck, no published port |
| `mongo` | `mongo:8` | Volume, healthcheck, no published port |
| `redis` | `redis:8` | Healthcheck, no published port |
| `migrator` | API image with `--migrate` | Applies migrations, creates MongoDB indexes, seeds the demo user, exits |
| `api` | `backend/Dockerfile`, target `api` | No published port, scalable |
| `worker` | `backend/Dockerfile`, target `worker` | `container_name` set, never scaled |
| `web` | `frontend/Dockerfile` | Nginx 1.28 or later; publishes `WEB_PORT` |

- Order: databases healthy → `migrator` completed → `api` and `worker` → `web`.
- `docker-compose.yml` is the full stack, so `docker compose up --build` is all the evaluator runs.
- `docker-compose.dev.yml` is an override that only publishes database ports on `127.0.0.1`. For local development: `docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d postgres mongo redis`.
- The ASP.NET Core runtime image has no `curl`; install it for the healthcheck. Containers run as a non-root user.
- **Existing file:** today's `docker-compose.yml` has only databases, with Portuguese comments and names. Phase 2 replaces it. Its `cotacoes-dev` containers are running and hold ports 5432, 27017 and 6379: stop them first with `docker compose -p cotacoes-dev down`. Do not remove their volumes without asking the owner.

## 11. Risks

| Risk | Response |
|---|---|
| AwesomeAPI is down or changes during evaluation | Last snapshot and stored history remain. With empty volumes and no provider, the UI shows its unavailable state |
| Undocumented request limits without a key | One call per cycle and a sequential backfill; on 429, wait for the next cycle |
| Provider timestamps in seconds or milliseconds | Normalized in the mapper. All sampled responses used seconds |
| Fiat prices do not move on weekends | BTC and ETH in the list; the UI shows the time of the last check |
| The load test exhausts the development machine | Client and server share it. Report the real figure and adjust the target openly |
| Port 8080 already in use | `WEB_PORT` |

## 12. UI specification for the prototype

Interface text in Brazilian Portuguese. Numbers and dates in `pt-BR`. Layouts for 375 px and 1280 px. Working title: **Cotação de Moedas**.

### Visual language (approved)

- Material Design patterns, light theme first, with a dark theme.
- Solid navy top app bar (`#1d3461`), primary blue `#1d4e9e`, flat white surfaces with 4 px corners and low elevation.
- Roboto, served with the application rather than from a third-party CDN.
- No gradients, pill badges or card grid. Rise and fall are colored text with sign and arrow.
- Currency flags come from an open-source flag set; the prototype drawings are placeholders.

### Screens

**S1. Painel de cotações (`/`)**
- Top app bar: title, connection indicator, "Entrar" or the user's name with "Sair". Page heading "Cotações em reais".
- "Última consulta às 13:10:36": when the worker last reached the provider (`fetchedAt`).
- Tabs "Todas" / "Favoritas" and search field "Buscar moeda".
- 12 currencies in a data table: star button, flag, name and code, "Compra", "Venda", "Variação", "Mínima", "Máxima", "Horário".
- Below 760 px the table becomes a two-line list: star, flag, name, code and quote time, purchase price and change. The other figures are on S2.
- The price briefly highlights when it changes. Favorites come first for signed-in users.
- Selecting a row opens S2.

**S2. Histórico (`/moedas/:code`)**
- Current price updating live with its quote time ("Cotação das 13:02"), and the star button.
- Periods: "24 horas", "7 dias", "30 dias" (selected), "90 dias".
- Area chart colored by rise or fall in the period, with a dashed line at its first price and a tooltip (date and price).
- Figures below the chart: "Compra", "Venda", "Máxima do dia", "Mínima do dia", highest, lowest and change in the period.
- "Voltar para cotações".

**S3. Entrar (`/entrar`)**: "E-mail", "Senha", "Entrar", link "Criar conta".

**S4. Criar conta (`/cadastro`)**: "Nome", "E-mail", "Senha", "Criar conta", link "Já tenho conta". Registration signs the user in.

### States

| State | Presentation |
|---|---|
| Loading | Skeleton rows and chart |
| Live | "Ao vivo" |
| Reconnecting | "Reconectando…", prices stay visible |
| Polling fallback | "Atualização a cada minuto" |
| Stale | "Cotações desatualizadas. Última consulta às 13:10." |
| Quotes unavailable | "As cotações ainda não estão disponíveis. Tentando novamente…" |
| No history yet | "Ainda não há histórico para este período." |
| History error | "Não foi possível carregar o histórico." and "Tentar novamente" |
| Search without results | "Nenhuma moeda encontrada." |
| No favorites | "Você ainda não escolheu favoritas. Toque na estrela de uma moeda." |
| Star clicked while signed out | "Entre para salvar suas favoritas." with link to S3 |
| Favorite not saved | Star reverts, "Não foi possível salvar a favorita." |
| Invalid credentials | "E-mail ou senha incorretos." |
| Email already registered | "Este e-mail já está cadastrado." |
| Too many attempts | "Muitas tentativas. Aguarde um minuto e tente de novo." |
| Session expired | "Sua sessão expirou. Entre novamente." |
| Unknown address or currency | "Página não encontrada." |

### Display rules

- Every quote shows its own time (`quotedAt`), which may be much older than the last request. Show `HH:mm`, or `dd/MM HH:mm` when it is not from today.
- Fiat at 1 BRL or more: 4 decimals. Below 1 BRL: enough decimals for 4 significant digits (ARS `R$ 0,003476`). BTC and ETH: 2 decimals.
- Rise and fall never rely on color alone: always sign and arrow.
- Text contrast at WCAG AA, visible keyboard focus, `aria-label` on the star, reduced motion respected. Live prices are not announced on every update.
- Light and dark themes, following the system setting.

## 13. Phases

Each phase ends with a stop for the owner's review. Tests are in the same commit as the behavior they cover.

### Phase 1. Visual prototype (approval gate)

**Goal:** agree on the interface before any UI code.

**Tasks:** a self-contained HTML prototype in `docs-local/prototype/` with fictional prices, covering S1 to S4, both widths, both themes, and a control to switch between the states in section 12.

**Commits:** none. The approved visual tokens are recorded in Phase 7.

**Acceptance:** every screen and state is present; the owner explicitly approves it.

**Verify:** open the HTML file in a browser, narrow the window, switch states.

Phases 2 to 6 do not depend on this approval. Phases 7 and 8 do.

### Phase 2. Foundation

**Goal:** a running, documented and tested empty API in Docker.

**Tasks:** Git repository and ignore rules; solution with five projects and two test projects; central package versions; `ProblemDetails`, health checks, OpenAPI and Swagger UI; Compose files and API image; CI. Until Phase 7 the development override also publishes the API on `127.0.0.1:5080`.

**Commits:**
1. `chore: add git ignore, attributes and editor configuration`
2. `docs: add project guidelines and technical plan`
3. `build: create solution with clean architecture projects`
4. `feat(api): add problem details and health endpoints`
5. `docs(api): expose OpenAPI document and Swagger UI`
6. `build(docker): add API image and database services`
7. `ci: build and test backend`

**Acceptance:** build without warnings; tests pass; readiness reports all three databases; `docs-local/` is ignored; project references follow the dependency rules.

**Verify:** start Compose with the development override, then open `http://localhost:5080/swagger` and `/health/ready`.

### Phase 3. Current quotes

**Goal:** the worker collects 12 currencies and the API serves them from Redis.

**Tasks:** domain types and catalog; AwesomeAPI client with timeout, limited retries and optional key; snapshot cache; collection use case and loop that runs immediately at startup; two endpoints; worker image.

**Commits:**
1. `feat(domain): add quote and supported currency catalog`
2. `feat(quotes): add AwesomeAPI client`
3. `feat(quotes): store latest snapshot in Redis`
4. `feat(quotes): collect quotes in a single cycle`
5. `feat(worker): run collection on a configurable interval`
6. `feat(api): add currencies and latest quotes endpoints`
7. `build(docker): add single-instance worker service`

**Acceptance:** 12 quotes with correct decimals; `fetchedAt` advances each cycle; a provider failure keeps the last snapshot; an empty cache gives 503; the API has no reference to the AwesomeAPI client.

**Verify:** call `GET /api/quotes` in Swagger twice, a minute apart. Disconnect from the internet: quotes remain, and turn stale after 3 minutes.

### Phase 4. History

**Goal:** chart-ready history, available from the first run.

**Tasks:** two collections and indexes; `--migrate` mode and `migrator` service; recording on each cycle; backfill; history endpoint.

**Commits:**
1. `feat(history): add MongoDB quote history repository`
2. `feat(history): create collections and indexes in migration mode`
3. `build(docker): add one-shot migrator service`
4. `feat(history): record intraday and daily quotes on each cycle`
5. `feat(history): backfill history when the worker starts`
6. `feat(api): add quote history endpoint`

**Acceptance:** `30d` and `90d` return points shortly after a start with empty volumes; restarting the worker creates no duplicates; invalid period gives 400 and unknown currency 404.

**Verify:** request the USD history for `30d` in Swagger, restart the worker, request again: same number of points.

### Phase 5. Real time

**Goal:** every API instance pushes updates to its clients.

**Tasks:** publish after each cycle; subscribe and relay to the hub, recovering after Redis reconnects; hub.

**Commits:**
1. `feat(realtime): publish snapshot updates through Redis`
2. `feat(realtime): add quotes hub`
3. `feat(realtime): relay snapshot updates to connected clients`

**Acceptance:** a test with two API hosts shows a client on each receiving one published snapshot exactly once; a publishing failure does not stop collection.

**Verify:** run the realtime integration tests with the command given in the phase report. The visual check comes in Phase 7.

### Phase 6. Users and favorites API

**Goal:** registration, login and favorites.

**Tasks:** EF Core model and first migration; hashing and JWT; endpoints; demo user `avaliador@teste.com` with favorites USD, EUR and BTC, hashed at seed time.

**Commits:**
1. `feat(users): add user and favorite currency persistence`
2. `feat(migrator): apply relational migrations`
3. `feat(auth): add user registration`
4. `feat(auth): add login with JWT`
5. `feat(favorites): add favorite currency endpoints`
6. `feat(migrator): seed optional demo user`

**Acceptance:** duplicate email gives 409, including in simultaneous requests; login errors are identical for unknown email and wrong password; favorites are isolated per user; running the migrator twice is harmless.

**Verify:** in Swagger, register, log in, set the token, then add and list favorites.

### Phase 7. Frontend: live board

**Requires approval of Phase 1.**

**Goal:** the board updating by itself, served by Nginx.

**Tasks:** Angular workspace; tokens from the prototype; API client; realtime connection with fallback; board and its states; Nginx image with proxy and load balancing; CI. The API stops being published directly.

**Commits:**
1. `build(frontend): create Angular application`
2. `feat(frontend): add design tokens and application shell`
3. `feat(quotes): add latest quotes client and snapshot store`
4. `feat(quotes): add quote row and price formatting`
5. `feat(quotes): add quotes board with search and states`
6. `feat(realtime): receive live updates with reconnection and polling fallback`
7. `build(docker): serve frontend and proxy API with Nginx`
8. `ci: build and test frontend`

**Acceptance:** matches the prototype in both widths; prices update without reload; restarting the API shows "Reconectando…" and then recovers; tests pass.

**Verify:** open `http://localhost:8080` and leave it for two minutes; run `docker compose restart api`.

### Phase 8. Frontend: history, accounts and favorites

**Requires approval of Phase 1.**

**Goal:** all user features complete.

**Commits:**
1. `feat(history): add reusable line chart component`
2. `feat(history): add currency history page with period selection`
3. `feat(auth): add session service and token interceptor`
4. `feat(auth): add login and registration pages`
5. `feat(favorites): let users mark favorite currencies`
6. `feat(favorites): add favorites filter and ordering`

**Acceptance:** all periods work; favorites survive signing out and in; an expired session leads to login; every state in section 12 exists; the chart library loads only on the history page.

**Verify:** sign in as the demo user, change favorites, sign out and in; open USD and switch periods.

### Phase 9. Scalability

**Goal:** show that the design handles thousands of users.

**Tasks:** raise Nginx limits; limit authentication requests; k6 script as an optional Compose profile; run with three API instances and record the results.

**Commits:**
1. `perf(nginx): raise connection limits for WebSocket clients`
2. `feat(nginx): limit authentication requests per client`
3. `test(load): add WebSocket and quotes load test`
4. `docs: record load test results`

**Acceptance:** targets in section 8 met, or the measured limit reported with its cause; all three instances receive traffic; external calls stay at one per cycle under load; `--scale worker=2` is refused.

**Verify:** `docker compose up -d --build --scale api=3`, then `docker compose --profile load-test run --rm load-test`.

### Phase 10. Delivery

**Goal:** an evaluator runs and understands the project without help.

**Tasks:** README in Brazilian Portuguese (agreed exception to the English rule) with a quick start, demo credentials, screenshots, architecture, decisions, tests and known limits; `.env.example`; final review of code and tests; test from a fresh clone.

**Commits:**
1. `docs: add README with quick start and architecture decisions`
2. `docs: document environment variables`
3. `fix: ...` or `refactor: ...`, one per finding of the final review

**Acceptance:** a fresh clone starts with `docker compose up --build` and no `.env`, under a separate Compose project name so existing volumes are untouched; every requirement in `CLAUDE.md` is demonstrated; CI is green; evaluators can open the repository.

**Verify:** follow the README in a new folder.
