# ZkInfraNeo Master Plan

> **Document role:** Canonical onboarding, architecture, constraints, current state, and migration plan.
>
> **Audience:** Project maintainers, contributors, reviewers, and AI coding assistants.
>
> **Last substantive review:** 2026-08-10.
>
> **Current phase:** Domain discovery and modernization.

This document explains what ZkInfraNeo is, why it exists, how the target system must be designed,
what compatibility it must preserve, what has already been attempted, and how future work should
be organized. A contributor should read this file before making architectural or cross-cutting
changes.

Detailed references:

- [`docs/LEGACY_PROTOCOL.md`](docs/LEGACY_PROTOCOL.md) — legacy TCP, HTTP, process, and server behavior.
- [`docs/GAME_ENGINE_CONTRACT.md`](docs/GAME_ENGINE_CONTRACT.md) — Spring start data, Zero-K game
  inputs, and game-to-host events.
- [`docs/MIGRATION_MATRIX.md`](docs/MIGRATION_MATRIX.md) — living subsystem and type migration status.
- `Zero-K-Infrastructure` — read-only legacy implementation and final behavioral authority.

---

## 1. Executive Summary

ZkInfraNeo (short name **Neo**) is a full modernization of the legacy Zero-K infrastructure and
game lobby server. The legacy system is a mature .NET Framework 4.8 codebase that contains
approximately two decades of
gameplay behavior, compatibility decisions, operational knowledge, and bug fixes. It also relies
on global mutable state, database-backed object graphs, synchronous I/O, static caches, timers,
manual threads, and technology choices that make safe evolution increasingly difficult.

The target is a .NET 10 system based on Clean Architecture, Domain-Driven Design, explicit
boundaries, asynchronous I/O, well-owned concurrent state, EF Core, and PostgreSQL-compatible
persistence. The implementation may change completely, but the legacy lobby client must continue
to work without modification, and the website must remain familiar while being faithfully
modernized with Blazor and Tailwind CSS.

The migration order is intentionally:

1. Understand and modernize the domain.
2. Design and implement persistence around that domain.
3. Rewrite the server and its real-time state machines.
4. Rebuild and modernize the website.
5. Migrate data, validate compatibility, and cut over safely.

The project is presently in step 1. Many files outside `Zk.Core/Domain` are legacy reference
copies or empty scaffolds. File presence must not be interpreted as completed migration work.

### 1.1 Canonical terminology

Use these names in documentation, issues, commits, and architectural discussion:

- **ZkInfraNeo** or **Neo** means this .NET 10 replacement system.
- **Legacy server** or **legacy** means the .NET Framework system under `Zero-K-Infrastructure`.
- **Lobby client** means Chobby/the shipped application that speaks the JSON-lines lobby protocol.
- **Game module** means the Lua/assets package from `ZeroK-RTS/Zero-K` that runs inside Spring.
- **Spring engine** means the executable/runtime that hosts the game module and communicates with
  the dedicated host adapter.

The existing `Zk.Core`, `Zk.Data`, `Zk.Server`, and `Zk.Web` assembly/project names remain concise
layer names. The product rename does not require coupling every namespace to `ZkInfraNeo`.

---

## 2. Mission and Success Criteria

### 2.1 Mission

Build a maintainable, testable, thread-safe, high-performance replacement for the Zero-K server
and website while preserving the behavior users, the lobby client, and supported game-module
versions depend upon.

### 2.2 User-facing compatibility promise

The modernization should be operationally significant but minimally disruptive to users:

- The existing Zero-K/Chobby client remains unchanged.
- Supported Zero-K game-module and Spring engine versions continue to launch and report results.
- TCP message names, framing, property names, enum integers, and important error behavior remain
  compatible.
- Existing accounts, progression, ratings, content, replays, forum data, and PlanetWars state are
  migrated rather than discarded.
- The website remains recognizably Zero-K in layout, style, information architecture, and routes
  wherever practical.
- Website pages may become more responsive, accessible, consistent, and convenient.
- Features such as dedicated login/logout pages and real-time updates may be added without
  breaking established workflows.

### 2.3 Engineering success criteria

The target system should provide:

- Pure, behavior-rich domain models with enforceable invariants.
- No repository, ORM, network, process, or file access from domain entities.
- No global mutable application state or global synchronization locks.
- Explicit ownership of mutable real-time state.
- Async, cancellable, non-blocking I/O at external boundaries.
- Bounded queues and backpressure rather than unbounded work creation.
- Explicit database queries with predictable loading and transaction boundaries.
- PostgreSQL as a first-class deployment target.
- Repeatable schema and legacy-data migrations.
- Unit, integration, protocol-compatibility, concurrency, and end-to-end tests.
- Structured logs, metrics, traces, and Sentry diagnostics.
- Graceful startup, shutdown, recovery, and deployment behavior.

### 2.4 Non-goals during compatibility migration

Unless explicitly approved, the initial rewrite does not aim to:

- Replace or require changes to the shipped lobby client or supported game module.
- Redesign gameplay formulas merely because they look old.
- Change wire enum values, packet names, or packet casing.
- Perform a wholesale visual redesign of the website.
- Preserve internal legacy class layouts or database object graphs.
- Reproduce known unsafe concurrency patterns for the sake of implementation similarity.
- Move every old class into the new solution without determining whether it is still needed.

---

## 3. Repositories and Sources of Truth

### 3.1 Target repository

The new solution is rooted at:

```text
ZkInfraNeo/
└── ZkInfraNeo.sln
```

This repository is writable and contains the .NET 10 target.

### 3.2 Legacy repository

The reference implementation is rooted at:

```text
Zero-K-Infrastructure/
```

Treat it as read-only unless the maintainer explicitly asks for a legacy change. Important legacy
areas include:

| Area | Primary legacy location |
|---|---|
| Lobby wire DTOs | `Shared/LobbyClient/Protocol/` |
| Wire serializer | `Shared/PlasmaShared/CommandJsonSerializer.cs` |
| TCP transport | `Shared/PlasmaShared/TcpTransport.cs`, `ZkLobbyServer/TcpTransportServerListener.cs` |
| Lobby server root | `ZkLobbyServer/ZkLobbyServer.cs` |
| Connection/auth flow | `ZkLobbyServer/ClientConnection.cs`, `LoginChecker.cs` |
| Authenticated command handling | `ZkLobbyServer/ConnectedUser.cs` |
| Battle rooms | `ZkLobbyServer/ServerBattle.cs` |
| Battle commands and polls | `ZkLobbyServer/autohost/` |
| Matchmaking and parties | `ZkLobbyServer/MatchMaker/`, `PartyManager.cs` |
| PlanetWars orchestration | `ZkLobbyServer/SpringieInterface/PlanetWars*` |
| Spring process boundary | `Shared/LobbyClient/DedicatedServer.cs`, `Talker.cs`, `Spring.cs` |
| Battle result processing | `ZkLobbyServer/SpringieInterface/BattleResultHandler.cs` |
| Legacy entities/schema | `ZkData/Ef/`, `ZkData/Migrations/` |
| ContentService | `Shared/PlasmaShared/IContentService/`, `Zero-K.info` |
| Website | `Zero-K.info/` |

### 3.3 Zero-K game-module repository

The game-module reference checkout is rooted at:

```text
Zero-K-Client/
```

Despite the local directory name, this is the `ZeroK-RTS/Zero-K` Lua game/assets repository, not
the Chobby lobby client. It defines modoptions, player custom-key consumers, and game-to-host
`SPRINGIE:` events. Treat it as read-only unless the maintainer explicitly requests a game change.
See [`docs/GAME_ENGINE_CONTRACT.md`](docs/GAME_ENGINE_CONTRACT.md).

### 3.4 Authority order

When sources disagree, use this order:

1. Captured production behavior or an accepted compatibility test.
2. Current legacy source code on the relevant production path.
3. Existing clients that consume the behavior.
4. The supported Zero-K game-module source for game/engine behavior.
5. [`docs/LEGACY_PROTOCOL.md`](docs/LEGACY_PROTOCOL.md) and
   [`docs/GAME_ENGINE_CONTRACT.md`](docs/GAME_ENGINE_CONTRACT.md).
6. Historical handoff summaries and comments.
7. Assumptions or examples.

The legacy implementation is not automatically the desired internal design. It is authoritative
for externally observable behavior until that behavior is deliberately changed.

### 3.5 Documentation claim categories

Use these terms consistently:

- **Verified legacy behavior:** directly confirmed in source, traffic, or tests.
- **Current implementation:** what exists and works in Neo now.
- **Agreed target:** an accepted requirement or architectural constraint.
- **Candidate:** a technology or design awaiting a decision.
- **Historical proposal:** useful prior guidance that is not binding.

---

## 4. Fixed Architectural Constraints

These constraints apply unless the maintainer explicitly changes them.

### 4.1 No global mutable state

Do not introduce:

- Static service singletons containing mutable application state.
- Static user, channel, battle, session, queue, or cache dictionaries.
- Static `DbContext` instances.
- Global locks used to coordinate multi-step workflows.
- Process-wide mutable configuration objects.
- Service locator access from domain or application code.

Static pure functions, immutable constants, and immutable precomputed lookup tables are acceptable.
Mutable caches must have an explicit owner, lifetime, invalidation policy, and concurrency model.

### 4.2 Domain encapsulation

Domain entities and value objects:

- Track and protect their own valid state.
- Expose intention-revealing operations rather than general setters.
- Contain no database queries or repository calls.
- Contain no EF Core annotations or EF-specific base types.
- Contain no HTTP, socket, serialization, process, file, email, or telemetry logic.
- Do not retrieve collaborators from global state.
- Receive required policies, values, or domain services explicitly.

### 4.3 No ORM navigation graphs

Associations use scalar or strongly typed identifiers such as `AccountId`, `FactionId`, or
`ResourceId`. Do not recreate legacy graphs such as `Account.Clan.Accounts`, lazy-loaded virtual
collections, or entities whose behavior silently triggers database access.

An aggregate may own child entities or value objects as private collections where they are part of
the same consistency boundary. Cross-aggregate references remain identifiers.

### 4.4 Explicit state ownership for concurrency

`ConcurrentDictionary` alone does not make a workflow correct. Multi-step transitions must be
serialized by an owner. Likely implementation patterns include bounded `System.Threading.Channels`
or an actor framework, but the invariant is more important than the library:

- One authoritative owner for each mutable runtime state partition.
- Ordered mutations for a user, channel, battle, party, or queue.
- No state mutation from arbitrary timer callbacks.
- Clear commands, results, cancellation, and failure behavior.
- No blocking while holding state ownership.

### 4.5 Compatibility at boundaries, freedom internally

Legacy packet DTOs, API request DTOs, persistence rows, application messages, and domain entities
are different types even when they share names. Compatibility is enforced through mapping and
tests, not by allowing transport or persistence concerns into the domain.

### 4.6 Async and cancellation discipline

- External I/O should use async APIs.
- Public application and infrastructure operations that may block accept a `CancellationToken`.
- Do not wrap naturally asynchronous I/O in `Task.Run`.
- CPU-heavy rating calculations may use controlled parallelism outside entity mutation.
- Avoid `async void` except true UI event handlers.
- Long-running services use `BackgroundService` or an equivalent managed lifecycle.
- Shutdown must stop accepting new work, drain or cancel queues, persist required state, and close
  connections predictably.

---

## 5. Representation and Mapping Strategy

The same concept may legitimately have several representations. They must not be collapsed merely
to reduce mapping code.

### 5.1 Example: account representations

```text
Lobby Login/User DTO
        ↕ transport mapping
Application command/result
        ↕ use-case orchestration
Domain Account aggregate
        ↕ repository mapping
Persistence AccountRecord
        ↕ EF Core
PostgreSQL row
```

#### Domain `Account`

- Enforces naming, account-state, relation, and progression invariants.
- Uses `AccountId` and other identifiers.
- Has no knowledge of tables, wire fields, controllers, or EF Core.

#### Persistence `AccountRecord`

- Represents stored columns and migration compatibility.
- Lives in `Zk.Data`, not `Zk.Core`.
- May retain legacy integer identifiers as private/internal migration keys when required.
- Uses scalar foreign keys and no lazy-loading navigation graph.
- Is not returned outside the persistence implementation.

#### Lobby/API DTOs

- Preserve external names and serialization behavior.
- May retain legacy integer IDs and unusual property casing.
- Must not acquire domain behavior.

### 5.2 Mapping technology

AutoMapper or an equivalent mapping library is a candidate, not a requirement.

Use automatic mapping where mapping is mechanical and side-effect free, such as projection into
read-only response models. Prefer explicit mapping when:

- Constructing an aggregate must enforce invariants.
- Legacy and new identifiers differ.
- A field needs normalization or compatibility translation.
- Mapping failure must return a meaningful domain/application result.
- The source and target only look similar but mean different things.

Automatic mappers must never bypass aggregate constructors or mutate private state in a way normal
domain operations cannot.

### 5.3 Legacy IDs and new IDs

The target may use UUID/`Guid` identifiers while migrated tables still contain legacy integer IDs.
Until the migration strategy is finalized:

- Preserve legacy IDs only where required for data import, URLs, wire compatibility, or external
  references.
- Do not expose legacy IDs as the domain identity by default.
- Maintain explicit lookup/crosswalk tables during migration when both identities must coexist.
- Never derive a stable `Guid` from an unstable runtime hash.
- Document each externally observable integer ID before replacing it.

---

## 6. Target Solution and Project Layout

The following is the recommended target organization. Existing project names may be retained while
their responsibilities are corrected.

```text
ZkInfraNeo/
├── PLANNING.md
├── docs/
│   ├── LEGACY_PROTOCOL.md
│   ├── GAME_ENGINE_CONTRACT.md
│   ├── MIGRATION_MATRIX.md
│   └── decisions/
├── Zk.Core/
│   ├── Domain/
│   └── SharedKernel/                  # only if genuinely shared domain concepts emerge
├── Zk.Application/                    # to be added
│   ├── Abstractions/
│   ├── Identity/
│   ├── Community/
│   ├── Battles/
│   ├── Matchmaking/
│   ├── PlanetWars/
│   ├── Content/
│   └── Common/
├── Zk.Protocol/                       # recommended; exact legacy lobby contracts
│   ├── Lobby/
│   ├── Serialization/
│   └── Compatibility/
├── Zk.Data/
│   ├── Persistence/
│   │   ├── Records/
│   │   ├── Configurations/
│   │   ├── Repositories/
│   │   └── Migrations/
│   └── LegacyMigration/
├── Zk.Infrastructure/                 # to be added for non-database adapters
│   ├── Steam/
│   ├── Payments/
│   ├── Content/
│   ├── Replays/
│   ├── SpringEngine/
│   ├── Email/
│   └── Time/
├── Zk.Server/
│   ├── Api/
│   ├── Lobby/
│   │   ├── Transport/
│   │   ├── Dispatch/
│   │   ├── Sessions/
│   │   └── State/
│   ├── Realtime/
│   ├── HostedServices/
│   ├── Observability/
│   └── Program.cs
├── Zk.Web/
│   ├── Zk.Web/                        # Blazor host/server
│   └── Zk.Web.Client/                 # client-side components where appropriate
└── tests/
    ├── Zk.Core.Tests/
    ├── Zk.Application.Tests/
    ├── Zk.Protocol.Tests/
    ├── Zk.Data.IntegrationTests/
    ├── Zk.Server.IntegrationTests/
    ├── Zk.ConcurrencyTests/
    └── Zk.ArchitectureTests/
```

The exact number of test projects may be reduced initially. The responsibility boundaries should
remain clear even if the physical layout evolves.

### 6.1 Dependency direction

```mermaid
flowchart TD
    Protocol["Zk.Protocol"]
    Core["Zk.Core"]
    Application["Zk.Application"]
    Data["Zk.Data"]
    Infrastructure["Zk.Infrastructure"]
    Server["Zk.Server"]
    Web["Zk.Web"]

    Application --> Core
    Data --> Application
    Data --> Core
    Infrastructure --> Application
    Infrastructure --> Core
    Server --> Application
    Server --> Protocol
    Server --> Data
    Server --> Infrastructure
    Web --> Application
```

Rules:

- `Zk.Core` depends only on the BCL and carefully approved domain-level libraries.
- `Zk.Protocol` depends only on serialization/BCL packages needed for exact compatibility.
- `Zk.Application` depends on `Zk.Core`, not on EF Core, ASP.NET Core, Sentry, or sockets.
- `Zk.Data` and `Zk.Infrastructure` implement application boundary interfaces.
- `Zk.Server` is a composition root and transport host, not the home of business rules.
- The website should normally consume application services through server APIs rather than sharing
  EF entities or server implementation types.

### 6.2 Namespace guidance

Namespaces follow bounded context and layer, for example:

```text
Zk.Core.Domain.Identity
Zk.Application.Identity.Login
Zk.Protocol.Lobby.Authentication
Zk.Data.Persistence.Identity
Zk.Infrastructure.Steam
Zk.Server.Lobby.Transport
Zk.Web.Components.Identity
```

Avoid generic dumping grounds such as `Helpers`, `Managers`, `Utils`, or a single enormous
`Services` directory. A helper should normally become a named policy, mapper, formatter, gateway,
or domain/application service.

---

## 7. Domain Modeling Guidelines

### 7.1 Classify before migrating

Every legacy type should be classified before being moved:

| Classification | Target treatment |
|---|---|
| Aggregate root | Domain entity with its own repository and transaction boundary |
| Owned entity | Private child collection/state within an aggregate |
| Value object | Immutable, equality by value, validated at construction |
| Domain service | Stateless domain calculation involving multiple concepts |
| Policy/specification | Named rule used by domain/application logic |
| Persistence record | `Zk.Data`; not a domain entity |
| Join/link row | Usually persistence-only unless it has behavior/lifecycle |
| Read model | Application/query model, optimized for reads |
| Wire DTO | `Zk.Protocol` or API contract layer |
| Runtime state | Server state owner, not persisted entity by default |
| Configuration | Typed options, not a domain entity unless historically meaningful |
| Audit/history record | Append-only domain event/history or persistence record |

Do not mechanically turn each `ZkData/Ef` class into an aggregate.

### 7.2 Entities and aggregate roots

- Identity is stable and explicit.
- Constructors/factories establish valid state.
- Public methods express business actions.
- Collections are private and exposed read-only if owned.
- Invalid transitions fail consistently using domain results or exceptions according to an agreed
  convention.
- Cross-aggregate consistency is coordinated by application use cases, not navigation traversal.
- Avoid enormous aggregates that load unrelated rows to execute a small operation.

### 7.3 Value objects

- Prefer immutable records or sealed classes.
- Validate format and range on creation.
- Use value objects for concepts with behavior or recurring invariants, not for every scalar.
- EF mapping concerns must not dictate the public value-object API.

### 7.4 Time, randomness, and environment

Domain logic must not directly depend on `DateTime.UtcNow`, process environment, static random
instances, or deployment mode when determinism matters. Pass time or policy values explicitly, or
use application-level abstractions such as `TimeProvider`.

### 7.5 Preserve sensitive algorithms

Whole History Rating, team balancing, PlanetWars economy/influence, progression, and other
balance-sensitive formulas should be ported with characterization tests before structural cleanup.
Refactor their dependencies and data representations without casually changing numeric behavior.

Recommended method:

1. Capture representative legacy inputs and outputs.
2. Add characterization tests.
3. Port the algorithm with minimal mathematical changes.
4. Compare tolerances and edge cases.
5. Only optimize or redesign after parity is established.

### 7.6 Domain events

Domain events may describe completed business facts such as `RatingChanged` or `BattleCompleted`.
They must not directly invoke Sentry, SignalR, sockets, or repositories. Application/infrastructure
handlers translate them into persistence, notifications, and real-time updates.

---

## 8. Application Layer

The application layer coordinates use cases. It owns orchestration, authorization decisions that
depend on external state, transaction scope requests, DTO mapping, and calls to boundaries.

Example feature layout:

```text
Zk.Application/Identity/Login/
├── LoginCommand.cs
├── LoginHandler.cs
├── LoginResult.cs
├── LoginValidator.cs
└── LoginMappings.cs
```

### 8.1 MediatR

MediatR is an accepted candidate where request/handler and pipeline behavior improve clarity. It is
particularly suitable for:

- Commands and queries crossing presentation boundaries.
- Validation, authorization, tracing, and transaction pipeline behaviors.
- Notifications that remain in-process and non-critical.

It should not be used merely to hide ordinary method calls or to create a handler for every small
domain operation. Domain entities do not depend on MediatR. Critical durable side effects require
an outbox or another reliable mechanism rather than assuming an in-memory notification will run.

### 8.2 Boundary interfaces

Application abstractions may include:

- Repositories and units of work.
- Steam authentication/profile gateways.
- Replay and content storage.
- Dedicated server orchestration.
- Email and payment verification.
- Current-user/session context.
- Clock/time provider.
- Real-time event publisher.

Interfaces should express project language, not mirror a third-party SDK.

### 8.3 Commands versus queries

- Commands perform authorized state changes and return explicit results.
- Queries return purpose-built read models and should not hydrate large aggregates unnecessarily.
- EF Core projections may serve query models directly through application interfaces.
- Do not expose `IQueryable` outside persistence.

---

## 9. Persistence and EF Core Plan

### 9.1 EF Core role

EF Core is the target ORM. `Zk.Data` is responsible for:

- `DbContext` configuration and lifetime.
- Persistence records and Fluent API mappings.
- Repository implementations.
- Query projections.
- Migrations and schema validation.
- Legacy data import/crosswalk tooling.

### 9.2 Mandatory persistence rules

- No lazy loading.
- No `virtual` navigation properties.
- No database access from domain methods.
- No `DbContext` stored beyond its request/job scope.
- No concurrent use of a `DbContext`.
- No static context events.
- Explicit indexes, uniqueness, lengths, nullability, precision, and delete behavior.
- Async database operations for server paths.
- Cancellation tokens propagated to EF Core.
- Transactions defined around application use cases.
- Avoid loading complete object graphs for read-only endpoints.

### 9.3 Record-to-domain repositories

Repositories reconstruct aggregates from persistence records and map changes back. Repository
methods should be based on use cases, not expose every possible query.

When a use case does not need aggregate behavior, use a query projection instead of pretending a
read model is an aggregate.

### 9.4 PostgreSQL and schema design

- Use PostgreSQL-native UUID, timestamp, JSON, and text types intentionally.
- Store timestamps with a documented UTC policy.
- Use explicit numeric precision for ratings and economy values.
- Add concurrency tokens where concurrent edits can legitimately conflict.
- Avoid provider-specific behavior in domain/application code.
- Test queries against PostgreSQL; SQLite is not sufficient for provider behavior.

### 9.5 Legacy data migration

The redesigned schema will require migration tooling rather than only EF migrations.

The migration plan must include:

1. Inventory of legacy tables, keys, constraints, and data volumes.
2. Classification of retained, merged, split, transformed, archived, and discarded fields.
3. Stable ID crosswalks from legacy integers to new UUIDs.
4. Deterministic transformations with rerunnable checkpoints.
5. Reconciliation counts and checksums.
6. Validation of high-value accounts, ratings, battles, content, and forum relationships.
7. Dry runs against production-like snapshots.
8. Cutover and rollback procedures.

---

## 10. Legacy Lobby Protocol and Server Rewrite

See [`docs/LEGACY_PROTOCOL.md`](docs/LEGACY_PROTOCOL.md) for detailed contracts.

### 10.1 Compatibility boundary

The legacy lobby uses line-delimited frames:

```text
<MessageTypeName> <compact-json-payload>\n
```

Important rules include:

- Split once at the first space.
- Use the exact legacy type name.
- Omit null values.
- Serialize enums numerically.
- Preserve property casing and public-field behavior where serialized.
- Bound line length before allocation and deserialization.
- Reject unknown or directionally invalid message types safely.

### 10.2 Protocol project

The recommended `Zk.Protocol` project should contain:

- Exact lobby DTOs.
- Direction metadata or an explicit registration table.
- Serializer/framing implementation.
- No server business logic.
- Golden test fixtures generated from legacy-compatible examples.
- A registry that does not scan arbitrary assemblies at runtime unless justified.

### 10.3 Connection lifecycle

The new lobby transport must define:

1. Accept connection.
2. Create connection-scoped cancellation and bounded outbound queue.
3. Generate/send `Welcome` challenge.
4. Permit only pre-auth messages until authenticated.
5. Authenticate/register through application use cases.
6. Attach the transport to an authenticated session owner.
7. Synchronize initial user, channel, battle, friend, ignore, news, ladder, forum, matchmaking, and
   PlanetWars state as compatibility requires.
8. Dispatch subsequent messages by exact type and direction.
9. Apply rate and size limits.
10. Disconnect idempotently and publish presence changes once.

### 10.4 Runtime state partitions

Likely state owners include:

| State owner | Responsibilities |
|---|---|
| Connection | framing, socket I/O, challenge, transport lifetime, outbound backpressure |
| User session | authenticated connections, presence, throttle, visibility, current battle/party |
| Channel | membership, topic, messages, moderation, relay behavior |
| Battle | players, bots, options, polls, commands, engine lifecycle |
| Party | invitations and membership |
| Matchmaking queue | queue entries, invitations, penalties, match proposals |
| PlanetWars cycle | phase, volunteers, charges, assignments, battle launch coordination |
| Relay | Discord/Spring/website message synchronization |

The physical actor/channel library is a decision to be documented separately. State ownership and
ordered mutation are requirements.

### 10.5 Dedicated Spring process boundary

Spring engine handling belongs in infrastructure behind an application-facing interface. It must
cover:

- Engine/resource preparation.
- Port reservation without static locks.
- Script generation.
- Child process start, monitoring, timeout, cancellation, and cleanup.
- UDP Talker protocol.
- Player and chat events.
- Output-extra parsing.
- Replay/infolog collection.
- Battle result submission and idempotency.
- Crash recovery and observable failure states.

Never pass a tracked EF entity or request-scoped context into a long-running process callback.

---

## 11. REST APIs, SignalR, and Website Real-Time Updates

### 11.1 REST API direction

ASP.NET Core REST APIs should be the primary website/application boundary for commands and queries.

Guidelines:

- Version public APIs, initially under `/api/v1` unless preserving a legacy route.
- Preserve required legacy endpoints through compatibility adapters.
- Use authentication/authorization policies, not controller-local role checks.
- Use `ProblemDetails` for modern API failures while retaining exact legacy response behavior where
  old consumers require it.
- Apply pagination, filtering limits, rate limits, and request validation.
- Do not return persistence or domain entities directly.
- Generate OpenAPI for modern REST endpoints.

### 11.2 SignalR direction

SignalR is planned for website real-time functionality such as:

- Rating and rank changes.
- Battle completion/debrief updates.
- Notifications and moderation status.
- Lobby presence or chat where appropriate.
- PlanetWars state changes.

SignalR is not a replacement for the legacy game-client TCP protocol. It is a website-facing
projection of application events.

Recommended flow:

```text
Domain fact / application result
    → durable commit
    → outbox/event publication where reliability matters
    → SignalR projection
    → authorized user/group connection
    → UI state refresh
```

Do not publish an update before the corresponding database transaction commits. Clients must be
able to reconnect and query authoritative state; SignalR events are notifications, not the sole
copy of data.

### 11.3 Sentry

Sentry support is planned for server and website diagnostics.

- Integrate at host, ASP.NET, background-service, and process-boundary layers.
- Include correlation, session, battle, and operation identifiers where safe.
- Do not send passwords, password hashes, Steam tickets, session tokens, email addresses, raw chat,
  or other sensitive personal data by default.
- Expected validation or authorization failures should not become noisy error events.
- Preserve structured local logs even if Sentry is unavailable.
- Use tracing selectively and sample high-volume paths.

---

## 12. Website Modernization Plan

### 12.1 Product goal

Rebuild the website with Blazor and Tailwind CSS while maintaining the familiar Zero-K identity,
layout, navigation, content, and URLs wherever possible. Modernization should feel like a higher
quality version of the same website, not an unrelated replacement.

### 12.2 Technology direction

- .NET 10 Blazor Web App.
- Tailwind CSS for design tokens and utility-based styling.
- REST APIs for server data and commands.
- SignalR for authorized real-time updates.
- A deliberate render-mode decision per feature; avoid making the whole site client-heavy without
  need.

### 12.3 Page migration rules

For each legacy page:

1. Inventory route, permissions, data, forms, side effects, links, and SEO behavior.
2. Capture screenshots at representative desktop and mobile sizes.
3. Identify behavior that must remain exact versus quality-of-life opportunities.
4. Reimplement with accessible semantic markup.
5. Preserve stable URLs or provide redirects.
6. Add visual, component, and end-to-end tests.
7. Verify loading, empty, unauthorized, validation, and error states.

### 12.4 Visual compatibility and improvement

- Preserve recognizable colors, information density, navigation, iconography, and page hierarchy.
- Establish Tailwind design tokens rather than scattering approximate colors and dimensions.
- Improve responsive behavior and accessibility.
- Avoid deleting advanced workflows merely because they are difficult to port.
- Permit careful layout improvements when they preserve intent and are documented.

### 12.5 Authentication UX

Add dedicated login and logout experiences with:

- Clear validation and error messages.
- Safe return URLs.
- Session-expiry handling.
- Explicit logout confirmation/state.
- Consistent website and lobby-session security boundaries.
- No exposure of legacy lobby password material to browser code beyond compatibility necessity.

### 12.6 Website parity tracking

Every significant legacy controller/view should appear in the migration matrix with one of:

- Not inventoried
- Inventoried
- Designed
- Implemented
- Parity tested
- Modernized and accepted

---

## 13. Security and Privacy Requirements

- Secrets come from environment variables, development user secrets, or a production secret store.
- Never commit database passwords, API tokens, private keys, Steam tickets, or payment secrets.
- Treat credentials found in copied legacy files as compromised and rotate them before deployment.
- Use modern ASP.NET Core authentication for website/API access.
- Preserve legacy password compatibility only at a carefully isolated boundary.
- Apply rate limiting to login, registration, reports, chat, and expensive queries.
- Bound all TCP and HTTP inputs.
- Validate message direction and authenticated state.
- Use parameterized EF queries and avoid dynamic SQL where possible.
- Protect payment callbacks with exact provider verification and idempotency.
- Define retention and redaction for chat, IP, fingerprint, punishment, and payment data.
- Sentry and logs must use data scrubbing.
- Add dependency, secret, and static security scanning to CI.

---

## 14. Observability and Operations

### 14.1 Structured logging

Use structured events with stable names and contextual IDs. Avoid interpolated log strings when
fields are useful for querying.

Useful identifiers include:

- Connection ID
- Account ID
- Session ID
- Channel name/ID
- Battle ID
- Matchmaking proposal ID
- PlanetWars cycle/attack ID
- Engine process ID
- Request/trace ID

Do not log secrets or sensitive payloads wholesale.

### 14.2 Metrics

Track at least:

- Connected users and active connections.
- TCP accepts, disconnects, malformed frames, and throttling.
- Per-message counts and latency.
- Outbound queue depth and dropped/closed connections.
- Active channels, battles, parties, and queue populations.
- Matchmaker tick duration and outcomes.
- PlanetWars tick duration and transitions.
- Database query/transaction latency and failures.
- Spring startup duration, crashes, and game duration.
- SignalR connections and publication failures.

### 14.3 Health and readiness

Liveness should report whether the process is responsive. Readiness should reflect whether required
dependencies and startup hydration are complete. A server must not claim readiness merely because
ASP.NET has bound a port.

---

## 15. Testing Strategy

### 15.1 Domain tests

- Constructor/factory invariants.
- Valid and invalid state transitions.
- Aggregate child ownership.
- Value-object equality and immutability.
- Characterization of legacy formulas.
- Boundary and numeric edge cases.

### 15.2 Protocol tests

- Exact type token.
- Exact compact JSON.
- Null omission.
- Numeric enum serialization.
- Property/field casing.
- First-space splitting.
- Unknown, malformed, oversized, and directionally invalid frames.
- Captured login, channel, battle, matchmaking, party, and PlanetWars exchanges.

### 15.3 Persistence tests

- Run against real PostgreSQL, preferably disposable containers.
- Validate constraints, indexes, UUID mapping, precision, and transactions.
- Test repository round trips without leaking record models.
- Test concurrency conflicts and cancellation.
- Validate generated migrations from an empty database and an upgraded database.

### 15.4 Application tests

- Use mocked/fake boundaries, not mocked domain behavior.
- Verify authorization, orchestration, idempotency, and failure results.
- Verify that transactions and events occur in the correct order.

### 15.5 Server and concurrency tests

- In-process TCP compatibility clients.
- Multiple connections for the same account.
- Join/leave races for channels and battles.
- Simultaneous commands and disconnects.
- Bounded queue and slow-client behavior.
- Deterministic matchmaking/PlanetWars ticks with fake time.
- Graceful shutdown during active games.
- Load and soak testing at or above realistic production concurrency.

### 15.6 Website tests

- Component tests for forms and state.
- API contract tests.
- Playwright or equivalent end-to-end flows.
- Visual regression for faithful page migration.
- Accessibility checks.
- SignalR reconnect and missed-event recovery.

### 15.7 Architecture tests

Automate important dependency rules where practical:

- Core cannot reference Data, Infrastructure, ASP.NET, or EF Core.
- Application cannot reference server adapters.
- Persistence records do not escape repositories.
- Domain entities contain no public cross-aggregate navigation properties.
- No forbidden static mutable state in runtime namespaces.

---

## 16. Current State as of 2026-08-10

### 16.1 What has meaningful modernization work

- Broad domain extraction under `Zk.Core/Domain`.
- Identity aggregate/value-object work.
- Progression, social, PlanetWars, content, moderation, monetization, and commander model drafts.
- WHR mathematical model adaptation.
- Initial repository contracts for accounts and ratings.
- Legacy protocol and system discovery document.

### 16.2 What is scaffold or copied reference code

- All current `Zk.Server` controllers are empty.
- Current hosted-service classes are empty.
- `Networking.cs` is empty.
- `Program.cs` still exposes the template weather endpoint.
- `AccountService` remains a legacy-oriented mixed-responsibility service.
- `MissionUpdater`, PayPal, Steam, and `GlobalConst` include copied legacy code.
- The web projects are still the default Blazor template.
- Tests are placeholders or fixtures without meaningful coverage.

### 16.3 Build state

- `Zk.Core` reaches compilation but currently emits nullability warnings.
- `Zk.Data` does not compile because the legacy EF entities were removed while the old context and
  services still reference them.
- The solution consequently does not build end-to-end.
- The local SDK also needs workload repair/runtime packs for the Blazor WebAssembly client.

### 16.4 Domain state cautions

- Most new domain files are untracked at the time of this review.
- Only `AccountId` is presently a strongly typed ID.
- Some types are likely persistence records or read models rather than true domain entities.
- Aggregate boundaries are not finalized.
- Domain unit tests have not yet been created.
- Current domain classes should be reviewed by bounded context before being marked complete.

---

## 17. Phased Roadmap

### Phase 0 — Documentation and safety baseline

- Maintain this master plan and protocol reference.
- Create the migration matrix.
- Remove/rotate copied secrets before publishing work.
- Ignore editor/OS artifacts.
- Pin and repair the .NET SDK environment.
- Establish small, coherent commits for the domain work.

**Exit criteria:** Future contributors can identify constraints, authoritative sources, current
status, and next tasks without reverse engineering the entire repository.

### Phase 1 — Complete domain discovery and design

For each bounded context:

1. Inventory legacy entities and behavior.
2. Classify each type.
3. Define aggregates, entities, value objects, policies, and IDs.
4. Port invariant-preserving behavior.
5. Characterize sensitive algorithms.
6. Remove persistence and global dependencies.
7. Add comprehensive unit tests.
8. Mark the context status in the migration matrix.

Suggested order:

1. Identity
2. Match history and ratings
3. Content/resources
4. Battles and balancing concepts
5. Progression and missions
6. Social/community/moderation
7. PlanetWars
8. Monetization
9. Remaining support concepts

**Exit criteria:** Domain projects compile cleanly; important invariants and algorithms are tested;
types are classified; no domain type accesses infrastructure.

### Phase 2 — Persistence redesign

- Replace the legacy `ZkDataContext` rather than incrementally preserving its object graph.
- Create persistence records and Fluent configurations per bounded context.
- Implement repositories and query projections.
- Add PostgreSQL integration tests.
- Design schema migrations and legacy ID crosswalks.
- Implement migration dry-run and reconciliation tooling.

Begin with one vertical slice, preferably account lookup/authentication, before mapping every table.

**Exit criteria:** New schema builds from migrations; repositories round-trip tested aggregates;
legacy import can be rehearsed and reconciled.

### Phase 3 — Application and protocol foundation

- Add `Zk.Application` and likely `Zk.Protocol`.
- Implement exact lobby DTOs and serializer tests.
- Establish commands, queries, results, validation, and authorization policies.
- Decide and document MediatR and mapping-library usage.
- Build the first end-to-end login vertical slice.

**Exit criteria:** A compatibility client can connect, receive `Welcome`, log in through the new
persistence layer, and receive exact success/failure responses.

### Phase 4 — Lobby runtime rewrite

- Implement connection/session state ownership.
- Port presence and visibility.
- Port friends, ignores, and offline messages.
- Port channels/chat/topics/moderation.
- Port battle rooms, commands, polls, and balancing.
- Implement bounded queues, throttling, and graceful shutdown.

**Exit criteria:** Existing Chobby can exercise normal non-game lobby workflows against the new
server with compatibility tests and production-like concurrency.

### Phase 5 — Game orchestration and results

- Port content/engine preparation.
- Implement Spring process and UDP boundaries.
- Port start scripts, join handling, chat relay, and process events.
- Port replay/infolog storage and result parsing.
- Port XP, awards, ratings, debriefing, and recovery idempotently.

**Exit criteria:** A complete test battle can be hosted, joined, completed, persisted, and
debriefed without legacy server participation.

### Phase 6 — Matchmaking and PlanetWars

- Port parties and queue configuration.
- Characterize/protect matchmaking algorithms.
- Implement deterministic matchmaking state ownership.
- Port PlanetWars phases, attacks, defenses, charges, galaxy ticks, and results.
- Stress race, restart, and failure behavior.

**Exit criteria:** Matchmaking and PlanetWars parity tests pass, including recovery and concurrent
input scenarios.

### Phase 7 — REST, SignalR, and operational readiness

- Implement modern versioned REST APIs.
- Preserve required ContentService and legacy MVC compatibility routes.
- Add SignalR projections.
- Integrate Sentry, structured logging, metrics, tracing, health, and rate limiting.
- Perform load, soak, and chaos/failure testing.

**Exit criteria:** Server has observable, secure, documented APIs and meets performance/reliability
targets.

### Phase 8 — Website modernization

- Inventory and screenshot every legacy page.
- Establish Tailwind design tokens and shared layouts.
- Implement authentication UX.
- Migrate pages incrementally with parity tracking.
- Add real-time updates where valuable.
- Preserve URLs/redirects, SEO, responsive behavior, and accessibility.

**Exit criteria:** Required legacy pages have accepted functional and visual parity or documented
intentional improvements.

### Phase 9 — Production migration and cutover

- Rehearse data migration on current snapshots.
- Run shadow validation where practical.
- Define maintenance window, rollback, and recovery.
- Verify client/server protocol captures.
- Monitor error, latency, queue, database, and game-hosting metrics.
- Cut over gradually if architecture permits.

**Exit criteria:** The legacy service can be retired without data loss, client updates, or material
user-facing regression.

---

## 18. Definition of Done

### 18.1 Domain type/context

- Classified correctly.
- Invariants documented and tested.
- No infrastructure dependency.
- No cross-aggregate navigation graph.
- Public mutation is intention-revealing.
- Sensitive legacy formulas have parity tests.
- Nullability warnings resolved or intentionally documented.

### 18.2 Application use case

- Explicit command/query and result.
- Validation and authorization tested.
- Cancellation propagated.
- Transaction/event order defined.
- Failure modes explicit.
- No persistence model leakage.

### 18.3 Protocol message

- Direction verified.
- Exact name, fields/properties, types, enum values, casing, and null behavior verified.
- Serialization golden test exists.
- Handler behavior and responses documented.
- Malformed/unauthorized behavior tested.

### 18.4 Repository/schema area

- Fluent mapping complete.
- Constraints/indexes intentional.
- PostgreSQL integration tests pass.
- Aggregate mapping preserves invariants.
- Query performance inspected.
- Migration and rollback/reconciliation path documented.

### 18.5 Website page

- Legacy route and behavior inventoried.
- Functional parity accepted.
- Visual parity or approved improvement verified.
- Responsive and accessible.
- Auth/loading/empty/error states covered.
- Automated tests added.

---

## 19. Decision Register

| Decision | Status | Notes |
|---|---|---|
| Target .NET 10 | Agreed | All new projects target .NET 10 unless tooling requires an explicit exception. |
| Preserve existing game client | Agreed | Exact legacy lobby compatibility is mandatory. |
| Clean Architecture and DDD | Agreed | Dependency direction and domain purity are fixed constraints. |
| Separate domain, persistence, and transport models | Agreed | Explicit mapping is intentional. |
| EF Core | Agreed | Target ORM for persistence. |
| PostgreSQL first-class support | Agreed | New schema and integration tests target PostgreSQL. |
| Blazor website | Agreed direction | Exact render modes and hosting model remain to be selected. |
| Tailwind CSS | Agreed direction | Preserve Zero-K identity through documented design tokens. |
| REST APIs | Agreed direction | Preserve compatibility routes; add versioned modern APIs. |
| SignalR | Agreed direction | Website real-time projection, not lobby protocol replacement. |
| Sentry | Agreed direction | Must include privacy scrubbing and sensible sampling. |
| AutoMapper/equivalent | Candidate | Use only where mapping remains explicit and invariant-safe. |
| MediatR | Candidate/likely | Useful for application boundaries; avoid ceremony in domain logic. |
| `Zk.Protocol` project | Recommended | Isolates exact client compatibility from server/domain types. |
| `Zk.Application` project | Recommended | Needed to establish a real use-case boundary. |
| `Zk.Infrastructure` project | Recommended | Separates non-database adapters from `Zk.Data`. |
| Channels vs Orleans/Akka | Undecided | Explicit serialized state ownership is mandatory; library is not. |
| UUID strategy and legacy ID crosswalk | Undecided | Must be resolved before persistence migration. |
| Domain error/result convention | Undecided | Standardize before broad application-layer implementation. |
| Durable event/outbox mechanism | Undecided | Needed for reliable real-time/external side effects. |

Significant decisions should be recorded under `docs/decisions/` with context, options,
consequences, and status.

---

## 20. Contributor and AI Assistant Working Rules

Before changing code:

1. Read this document and the relevant portion of the migration matrix.
2. Read the relevant legacy implementation, not only similarly named target files.
3. State whether the task is discovery, domain design, persistence, application, compatibility, or
   presentation work.
4. Preserve unrelated uncommitted work.
5. Do not assume copied files represent approved architecture.
6. Do not silently introduce a framework as a project-wide dependency.
7. Add or update documentation when a decision or migration status changes.

When porting behavior:

- Cite legacy source paths in code comments or tests when behavior is non-obvious.
- Prefer characterization tests before cleanup.
- Keep wire DTOs, domain objects, and records separate.
- Do not “improve” protocol values or formulas without explicit approval.
- Report uncertainty rather than converting inference into fact.
- Update `docs/MIGRATION_MATRIX.md` only when the stated completion criteria are actually met.

When reviewing:

- Look for hidden database access, state ownership gaps, unsafe callbacks, unbounded queues, missing
  cancellation, mapper bypasses, and boundary leakage.
- Treat a green unit test suite as necessary but insufficient; compatibility and concurrency need
  their own evidence.

---

## 21. Immediate Next Work

The current priority remains the domain layer. The recommended next sequence is:

1. Create `Zk.Core.Tests` and establish domain test conventions.
2. Review the Identity bounded context against legacy behavior and write tests before calling it
   complete.
3. Resolve current nullability warnings in reviewed domain types.
4. Classify the remaining domain files so persistence rows/read models do not masquerade as
   aggregates.
5. Review the rating models with characterization fixtures from the legacy implementation.
6. Continue bounded-context review using the migration matrix.
7. Keep the protocol inventory current, but defer server implementation until domain and
   persistence foundations are ready.

The first later end-to-end milestone should be exact lobby authentication: `Welcome`, `Login` or
`Register`, repository-backed validation, session creation, and legacy-compatible responses. It is
small enough to validate the architecture and important enough to exercise every layer.
