# Currency Quotes

Real-time currency quotes in BRL. Technical hiring test (Inatel, SWA, Fullstack Web Development): .NET backend, Angular frontend.
The technical plan, contracts and phases are in `docs/PLAN.md`. Read the current phase there before coding.

## 1. Mandatory guidelines

These come from the project owner and apply to every change.

### Principles

- The goal is clean, organized, decoupled, scalable, testable and maintainable code.
- Apply Clean Code and Clean Architecture. Follow SOLID rigorously.
- Low coupling, high cohesion, separation of concerns.
- DRY: do not duplicate code. KISS: no needless complexity.
- Do not build an elaborate solution when a simple, well-structured one is enough.
- Prefer readability, clarity and ease of maintenance over compact code.
- Add an abstraction only when it makes architectural sense.
- Avoid unnecessary dependencies between modules, layers and components.
- Consider extensibility and future evolution in every implementation.

### Language: all source code in English

This covers classes, interfaces, structures, methods, functions, variables, properties, parameters, files, directories, comments, technical documentation, log messages, exceptions and internal messages, and database tables, columns and objects.

- Names must be clear, objective and semantically meaningful.
- No unnecessary abbreviations. No generic names such as `data`, `obj`, `temp`, `value` or `info` when a more specific one exists.
- Follow the official conventions of each technology.
- Exception agreed with the owner: `README.md` is written in Brazilian Portuguese, for the evaluators.
- Only text shown to end users is in Brazilian Portuguese: Angular templates and UI messages, and the currency display names. The API returns English errors with a stable `code`; the frontend maps the code to Portuguese.

### .NET / C#

| Element | Convention |
|---|---|
| Classes, interfaces, methods, properties | `PascalCase` |
| Interfaces | `I` prefix (`IUserRepository`) |
| Local variables, parameters | `camelCase` |
| Constants | `PascalCase` |
| Private fields | `_camelCase` |
| Asynchronous methods | `Async` suffix |

### Angular / TypeScript

| Element | Convention |
|---|---|
| Classes, interfaces, types, enums | `PascalCase` |
| Variables, properties, methods | `camelCase` |
| Global or shared immutable constants | `UPPER_SNAKE_CASE` |
| Components, services, files | Style recommended by the Angular version in use |

Use descriptive names tied to the feature. For Angular 21: hyphenated file names without type suffixes (`quote-card.ts`, class `QuoteCard`), tests next to the source as `quote-card.spec.ts`.

## 2. Requirements of the test

Required:

- R1. Show and update in real time the quotes of at least 10 currencies in BRL.
- R2. Show the quote history of at least one currency in a chart.
- R3. Use AwesomeAPI: https://docs.awesomeapi.com.br/api-de-moedas
- R4. Be scalable: thousands of simultaneous users.
- R5. .NET backend, Angular frontend, relational database, API documentation.

Optional or a plus, all in scope:

- O1. User registration.
- O2. Users choose favorites among the currencies on screen.
- O3. Non-relational database.
- O4. Latest quote stored in a cache.

Evaluated on: functional and non-functional requirements, code quality, project organization, configuration, reusability, modularity, automated tests. Delivered on the candidate's GitHub, accessible to the evaluators.

## 3. Business rules

1. Only the worker calls AwesomeAPI. No user request may ever trigger an external call, not even on a cache miss.
2. Each cycle fetches all currencies in one request. The default interval is 60 s, because responses without an API key are cached by the provider (at least 1 minute, observed up to 5 or more). The UI shows the time of each quote. The minimum is 30 s, for use with a key.
3. The application must run fully without an API key.
4. Exactly one worker runs. Its writes are idempotent, so an accidental second one cannot corrupt history.
5. If AwesomeAPI fails, keep serving the last known quotes with their time, marked as stale after 3 minutes without a successful fetch.
6. Before the first successful fetch, `GET /api/quotes` answers 503 with code `quotes_unavailable`.
7. Parse provider numbers with the invariant culture into `decimal`, never `double`. Accept timestamps in seconds or milliseconds. Store instants in UTC.
8. The calendar day of a daily quote is its date in `America/Sao_Paulo`.
9. Later items of a provider history array may omit `code`, `codein`, `name` and `create_date`. Take the currency from the request.
10. Quotes and history are public. Favorites require sign-in, and a user only reaches their own.
11. Emails are unique, compared trimmed and lowercased. Passwords have 8 to 128 characters and are stored only as hashes.
12. A sign-in failure never reveals whether the email exists.
13. A favorite must be a supported currency. Adding or removing one is idempotent.

## 4. Architecture

- .NET 10 (LTS), ASP.NET Core, EF Core, SignalR. Angular 21: standalone components, signals, zoneless.
- PostgreSQL: users and favorites. MongoDB: quote history. Redis: latest snapshot and pub/sub.
- Flow: Worker → AwesomeAPI → MongoDB + Redis → Redis pub/sub → each API instance → its own SignalR clients.
- Processes: `Api` (stateless, N instances) and `Worker` (one instance). Nginx serves the SPA and load-balances the API.

```
backend/
  src/CurrencyQuotes.Domain/          entities, value objects, currency catalog
  src/CurrencyQuotes.Application/     use cases, ports (interfaces), DTOs
  src/CurrencyQuotes.Infrastructure/  AwesomeAPI, Redis, MongoDB, EF Core, security
  src/CurrencyQuotes.Api/             endpoints, hub, relay, composition root, --migrate mode
  src/CurrencyQuotes.Worker/          collection loop, backfill, composition root
  tests/CurrencyQuotes.UnitTests/
  tests/CurrencyQuotes.IntegrationTests/
frontend/src/app/
  core/       API clients, realtime connection, authentication, interceptor, guard
  features/   quotes/, history/, auth/
  shared/     reusable presentational components, pipes, models
load-tests/   k6 script
docs/         PLAN.md
```

### Dependency rules

- `Domain` references nothing. `Application` references only `Domain`. `Infrastructure` references `Application`.
- `Api` and `Worker` reference `Application`, and `Infrastructure` only to register services. They never reference each other.
- No EF Core, MongoDB, Redis, HTTP or ASP.NET Core type in `Domain` or `Application`.
- Controllers and the worker loop hold no business rules: they call a use case.
- AwesomeAPI response types never leave `Infrastructure`. Entities never leave the API: return DTOs.
- Define an interface for I/O and time boundaries. Use the built-in `TimeProvider` for time. Do not create an interface for every class.
- Frontend: `features` may use `core` and `shared`; `shared` uses neither; features do not import each other. Components do not call `HttpClient` directly.

### Technical rules

- Configuration uses the Options pattern, validated at startup. Values come from environment variables.
- No address, credential, database name or other value that depends on the environment is written in code, not even as a default. Its development default lives in `docker-compose.yml` and `appsettings.Development.json`, and `.env.example` lists it.
- Never commit a secret. Only clearly named development defaults may be in the repository.
- Pass `CancellationToken` through every asynchronous call.
- Errors use `ProblemDetails` with a `code`. Do not swallow exceptions.
- Use structured logging. Never log passwords, tokens or keys.
- Package versions live in `Directory.Packages.props`. Keep EF Core and Npgsql on 10.x while targeting .NET 10.
- No microservices, Kafka, Kubernetes, MediatR, AutoMapper or generic repositories.

## 5. Testing policy

- Every behavior ships with its tests in the same phase. A phase does not end with a failing or skipped test.
- Unit tests: xUnit and NSubstitute, Arrange-Act-Assert, no network, no real clock.
- Integration tests: `WebApplicationFactory` and Testcontainers with real PostgreSQL, MongoDB and Redis.
- Frontend tests: Vitest, for services, pipes and components with logic.
- Automated tests never call the real AwesomeAPI: use recorded JSON samples and a fake HTTP handler.
- Name tests after behavior: `CollectAsync_WhenProviderFails_KeepsLastSnapshot`.

Commands, valid once the projects exist:

```
dotnet test backend/CurrencyQuotes.slnx
npm test --prefix frontend -- --watch=false
docker compose up --build
```

## 6. Commit policy

- Conventional Commits in English, imperative mood: `feat(history): add quote history endpoint`.
- One concern per commit, small enough to review in one read. Never mix refactoring, features and formatting.
- Tests go with the behavior they cover. The build and tests pass at every commit.
- Follow the intended commits of the phase in `docs/PLAN.md`. Split further when a commit grows.
- Never commit `docs-local/`, `.env`, build output or `node_modules`.
- Do not rewrite pushed history.

## 7. Phase workflow

1. Work on one phase of `docs/PLAN.md` at a time. Do not start work from a later phase.
2. At the end: run all tests, check every acceptance criterion, and commit locally.
3. Report in Portuguese what was built, how to verify it, and anything skipped or failing. Then **stop and wait for the owner's review**.
4. Push and start the next phase only after the owner approves.
5. **No UI code before the owner approves the visual prototype (Phase 1).** The backend phases may go on while the prototype is under review.
6. If something contradicts the plan, say so and propose the change. Update `docs/PLAN.md` in its own commit once agreed.
