# ZkInfraNeo Master Plan

> **Document role:** Canonical mission, development method, architectural constraints, milestone
> plan, and contributor instructions.
>
> **Status:** Restarted from documentation-only `main`.
>
> **Decision date:** 2026-08-15.
>
> **Current milestone:** Milestone 1 — establish a successful client connection.

This document supersedes the earlier domain-first migration plan. If another document, old handoff,
comment, or archived implementation conflicts with this plan, this plan governs Neo.

Related documents:

- [`docs/MIGRATION_MATRIX.md`](docs/MIGRATION_MATRIX.md) — living vertical-slice delivery status.
- [`docs/decisions/0001-vertical-slice-restart.md`](docs/decisions/0001-vertical-slice-restart.md) —
  accepted reset decision.
- [`docs/LEGACY_PROTOCOL.md`](docs/LEGACY_PROTOCOL.md) — historical legacy protocol research.
- [`docs/GAME_ENGINE_CONTRACT.md`](docs/GAME_ENGINE_CONTRACT.md) — historical game/engine research.

---

## 1. Project Identity and Terminology

- **ZkInfraNeo** or **Neo** is the new server and related infrastructure built from scratch.
- **Legacy server** or **legacy** is the .NET Framework code under `Zero-K-Infrastructure`.
- **Alpha** is Neo's archived first modernization attempt, preserved on the `alpha` branch at
  commit `451eb42`.
- **Lobby client** means an application that opens a session with the lobby server. The exact client
  used by Milestone 1 is an explicit decision, not an assumption.
- **Game module** means the `ZeroK-RTS/Zero-K` Lua/assets package running inside Spring.
- **Spring engine** means the game runtime and dedicated process boundary.

The local checkout directory may retain an older name. Repository, product, and future solution
identity are ZkInfraNeo.

---

## 2. Why the Project Was Reset

The first attempt scaled horizontally. Large groups of EF entities, domain types, utilities, server
shells, and website scaffolds were copied or adapted before a complete feature worked. This produced
many named layers but no trustworthy mental model of the system as a whole.

That approach created several problems:

- File placement decisions were made before runtime behavior was understood.
- Legacy database shapes exerted pressure on the new domain design.
- A large compile surface made small design corrections expensive.
- Copied names and types looked authoritative even when their purpose was uncertain.
- Progress was measured by migrated files rather than usable behavior.
- Infrastructure, domain, and protocol decisions accumulated without executable feedback.

Neo now scales vertically. A milestone starts with an observable outcome and implements the minimum
complete path needed to demonstrate it. Architecture is extracted from working slices rather than
predicted for the entire legacy product.

The old work was not erased from history. The `alpha` branch is a reference and recovery point, not
a source tree to merge wholesale back into `main`.

---

## 3. Mission

Build a modern Zero-K server that is understandable, testable, observable, and safe under
concurrency by delivering one complete capability at a time.

Neo is a new product implementation. It may use knowledge from legacy, but it is not obligated to
preserve legacy protocols, schemas, class designs, routes, or bugs unless a future milestone
explicitly adopts a compatibility requirement.

Success is not the number of legacy files represented in Neo. Success is a sequence of running,
tested milestones whose architecture can be explained by the maintainer.

---

## 4. The Vertical-Slice Method

Every milestone follows this loop:

1. **Name an observable outcome.** State what a user, client, operator, or test can see.
2. **Define the boundary.** Identify the actors, inputs, outputs, failure cases, and exclusions.
3. **Build the thinnest complete path.** Include runtime hosting, behavior, tests, and diagnostics.
4. **Run it.** A milestone cannot be completed through class design alone.
5. **Record evidence.** Tests, captures, example commands, and operational output prove it works.
6. **Refactor from evidence.** Extract boundaries only where the working code demonstrates a need.
7. **Update the plan.** Record new facts and select the next vertical outcome.

### 4.1 Vertical does not mean careless

A thin slice still needs production-minded fundamentals proportional to its risk:

- Cancellation and graceful shutdown.
- Bounded input and resource usage.
- Structured diagnostics.
- Deterministic tests.
- Clear state ownership.
- Secure defaults.

It does not need unrelated aggregates, repositories, controllers, message buses, or database tables.

### 4.2 Definition of a complete slice

A slice is complete when:

- Its observable outcome works through the real boundary being exercised.
- Happy-path and important failure-path tests pass.
- The behavior can be run locally from documented instructions.
- Logs or metrics make failures diagnosable.
- All state has an owner and lifecycle.
- Known limitations and the next milestone are recorded.

Creating interfaces, DTOs, entities, or folders without the outcome does not complete a slice.

---

## 5. Fixed Engineering Rules

These rules apply from the first line of code unless an accepted ADR changes them.

### 5.1 No wholesale legacy copying

Do not copy complete legacy classes, records, EF entities, services, managers, controllers, project
layouts, static utility collections, or navigation-property object graphs.

Legacy is read to discover requirements, edge cases, formulas, and operational history. Neo types
are designed for the milestone being implemented.

### 5.2 Narrow algorithm exception

Functional code may be reused when rewriting it would create unacceptable correctness risk, such
as mature matchmaking/rating math. Before reuse:

1. Identify exact inputs, outputs, invariants, and side effects.
2. Add characterization fixtures from legacy.
3. Isolate the algorithm from legacy entities, global state, database access, clocks, and I/O.
4. Port only the functional core needed by the milestone.
5. Attribute the source and explain deviations.
6. Test Neo-owned types around it.

“Difficult to understand” is a reason to characterize code, not permission to import its entire
surrounding class.

### 5.3 No speculative horizontal scaffolding

Do not create a project, layer, abstraction, or dependency because the finished server might need
it someday. Add it when a vertical slice demonstrates its responsibility and dependency direction.

- Do not add EF Core before a slice needs durable data.
- Do not add MediatR before multiple use cases benefit from request/pipeline behavior.
- Do not add AutoMapper before repetitive mechanical mapping exists.
- Do not add SignalR before a website real-time slice exists.
- Do not create domain catalogs before use cases exercise them.

### 5.4 No global mutable state

- No global session, connection, user, channel, battle, queue, or cache dictionaries.
- No static `DbContext`, mutable configuration, or service locator.
- No process-wide locks coordinating business workflows.
- Static pure functions and immutable constants are acceptable.

Mutable runtime state requires an explicit owner, lifecycle, and concurrency policy.

### 5.5 Domain and infrastructure remain distinct

Vertical delivery does not authorize infrastructure leakage:

- Domain behavior never opens sockets, queries a database, starts a process, or calls HTTP.
- Persistence rows and wire contracts are not domain entities.
- Cross-aggregate relationships use identifiers, not ORM navigation graphs.
- Entities do not resolve repositories or services.

These boundaries should appear when real behavior needs them, not as empty scaffolding beforehand.

### 5.6 Async and concurrency discipline

- External I/O is asynchronous and cancellable.
- Queues and frames are bounded.
- Connection/session state has one authoritative owner.
- Shutdown stops intake, cancels or drains work, and releases resources predictably.
- `ConcurrentDictionary` is not a substitute for owning multi-step transitions.

### 5.7 Understandability is an acceptance criterion

For every component, the maintainer should be able to explain why it exists now, which milestone
requires it, what state it owns, which inputs it trusts, how it fails/stops, and which test proves
its behavior. If these answers are unclear, stop and simplify.

---

## 6. Compatibility Policy

Backward compatibility is **opt-in**, not assumed. Neo is free to define new versioned protocols,
framing, serialization, authentication, database schemas, identifiers, APIs, and error contracts.

Compatibility may still be selected for a specific boundary. That decision must name:

- The exact client/version or stored data being supported.
- The behavior that is compatible.
- The tests proving it.
- Its lifetime and deprecation policy.

The historical protocol documents describe what legacy did. Their words “must” and “required” do
not bind Neo unless a current milestone or ADR promotes that behavior into a Neo contract.

---

## 7. Sources of Knowledge

### 7.1 Neo `main`

The current implementation and accepted documents on `main` are authoritative for Neo.

### 7.2 Neo `alpha`

The archived branch preserves the first modernization attempt. Use it for research or recovery;
never merge its source tree wholesale into `main`.

### 7.3 Legacy server

`Zero-K-Infrastructure` is a read-only behavioral reference for user-visible features, edge cases,
algorithms, data relationships, integrations, recovery, and operational history. It is not the
target architecture.

### 7.4 Zero-K game module

`ZeroK-RTS/Zero-K` describes the Lua game module and Spring integration. It becomes authoritative
only for a milestone that intentionally supports that game/engine version.

### 7.5 Authority order

1. Accepted current milestone and ADRs.
2. Executable Neo tests and observed Neo behavior.
3. Current Neo source.
4. This plan and the milestone matrix.
5. Legacy/game research documents.
6. Historical summaries and assumptions.

---

## 8. Architecture Growth Policy

There is intentionally no solution on `main` yet. Milestone 1 should create the smallest useful
walking skeleton, likely:

```text
ZkInfraNeo/
├── ZkInfraNeo.sln
├── src/
│   └── Neo.Server/
├── tests/
│   └── Neo.Server.Tests/
├── PLANNING.md
└── docs/
```

This is a starting hypothesis, not permission to pre-create future layers. Extract a new project
only when there is a demonstrated boundary—for example `Neo.Protocol`, `Neo.Application`,
`Neo.Domain`, `Neo.Persistence`, `Neo.Spring`, or `Neo.Web` when the active slice truly needs it.

Project references point toward stable behavior. Domain code never references hosting, transport,
EF Core, ASP.NET Core, telemetry SDKs, or process APIs.

---

## 9. Milestone 1 — Successful Client Connection

### 9.1 Outcome

A chosen client opens a network connection to Neo, Neo recognizes and tracks it, returns a
deterministic handshake/acknowledgement, and both sides close cleanly.

### 9.2 First decision: which client?

Select one before implementation:

- A purpose-built Neo integration client defining the new protocol.
- A modified lobby client that will become Neo's supported client.
- The existing legacy lobby client, intentionally introducing narrow connection/handshake
  compatibility.

The Zero-K Lua game module is not itself a lobby TCP client. An issue saying “game client” must name
the actual process and protocol endpoint.

### 9.3 Required behavior

- A .NET 10 host starts from documented commands.
- The listener binds from typed configuration, not hard-coded machine values.
- Startup fails clearly when the endpoint is unavailable.
- Each client receives a unique server-side connection ID.
- A versioned handshake or acknowledgement is exchanged.
- Reads, frames, connections, and timeouts are bounded.
- Disconnect, cancellation, remote reset, and shutdown release each connection exactly once.
- Lifecycle events and connection counts are observable through structured logs/minimal metrics.
- Secrets and raw sensitive payloads are never logged.

### 9.4 Required tests

- Host starts and accepts a real loopback connection.
- Multiple clients connect and disconnect concurrently.
- Client receives the exact agreed handshake.
- Unsupported versions and malformed/oversized input are rejected deterministically.
- Idle timeout and cancellation behave as specified.
- Host shutdown closes active connections without hanging.
- Port-binding failure produces actionable diagnostics.

### 9.5 Explicit exclusions

Milestone 1 excludes accounts, authentication, Steam, bans, EF Core, PostgreSQL, repositories,
domain entities, channels, chat, battles, matchmaking, PlanetWars, Spring launch, REST, SignalR,
Blazor, Tailwind, and Sentry SDK integration. Legacy parity is excluded unless section 9.2 chooses it.

### 9.6 Definition of done

- A new contributor can clone, build, run, and execute the connection test from documentation.
- Required tests pass repeatedly.
- Protocol bytes and lifecycle are documented.
- Shutdown leaves no retained sessions/tasks.
- No architecture exists solely for later milestones.

---

## 10. Proposed Milestone Sequence

Only Milestone 1 is active. Later milestones are directional and may be reordered.

| Milestone | Observable vertical outcome | Deliberate exclusions |
|---|---|---|
| 1. Connection | A selected client connects, handshakes, and disconnects safely | Identity and storage |
| 2. Session identity | A client creates/authenticates one session and receives its identity | Social graph and battles |
| 3. Presence/direct message | Two clients observe presence and exchange a message | Channels/history unless needed |
| 4. Channel | Clients join one channel, exchange messages, and leave | Battles |
| 5. Battle room | Clients create/join a room and observe authoritative state | Spring launch |
| 6. Game launch | A battle launches one supported Spring/game version | Ratings/progression |
| 7. Result round trip | A game finishes; one idempotent result/replay is observable | Matchmaking |
| 8. Matchmaking | Players queue, accept a proposal, and launch a match | Full mode coverage |
| 9. Progression | One result updates one persisted progression/rating view | Full economy/campaign |
| 10. Website | One Neo-backed page receives an authorized real-time update | Full site parity |
| 11. Expansion | Add other modes and systems one slice at a time | Big-bang migration |

Later rows are not authorization to scaffold their layers during Milestone 1.

---

## 11. Technology Direction

| Technology | Direction | Activation trigger |
|---|---|---|
| .NET 10 | Agreed | Milestone 1 host |
| ASP.NET Core/Generic Host | Likely | Listener lifecycle/observability choice |
| EF Core | Intended | First durable-state milestone |
| PostgreSQL | Intended first-class database | Persistence integration begins |
| MediatR | Candidate | Multiple application use cases/pipelines justify it |
| AutoMapper/equivalent | Candidate | Repetitive mechanical mapping exists |
| Sentry | Planned | Operational slice with privacy/sampling policy |
| REST | Planned | First external HTTP use case |
| SignalR | Planned | First authorized website real-time use case |
| Blazor | Planned direction | Website milestone |
| Tailwind CSS | Planned direction | Website design system begins |

“It may be useful later” is not sufficient dependency justification.

---

## 12. Testing, Security, and Observability

Testing grows with slices: unit tests for parsing/state/policies; real-boundary integration tests;
concurrency tests; versioned contract tests; characterization tests for intentionally reused legacy
algorithms; and end-to-end milestone tests. Mocks must not replace the boundary defining a milestone.

From Milestone 1 onward:

- Bound every external frame, string, collection, queue, timeout, and connection count.
- Never log credentials, tokens, script passwords, private messages, or unnecessary IP addresses.
- Use structured events with connection/session correlation IDs.
- Treat networks, processes, files, databases, and APIs as untrusted boundaries.
- Fail closed on invalid state transitions.
- Make startup, shutdown, rejection, timeout, and failure visible.

---

## 13. Documentation Rules

- Update this file when mission, fixed constraints, or milestone order changes.
- Update `docs/MIGRATION_MATRIX.md` when implementation evidence changes.
- Record project-wide decisions under `docs/decisions/`.
- Put new Neo protocols under `docs/contracts/` after Milestone 1 chooses them.
- Label legacy-derived facts as historical reference.
- Never silently turn legacy behavior into a Neo requirement.
- Keep examples free of personal paths, credentials, and machine-specific state.

---

## 14. Contributor and AI Instructions

Before changing code:

1. Read this plan and the active milestone.
2. State the observable outcome being advanced.
3. Inspect legacy only for the narrow behavior under study.
4. Do not import complete classes or pre-build later layers.
5. Keep changes small enough to explain and verify.
6. Exercise the real milestone boundary and tests.
7. Update status/evidence before declaring completion.

When uncertain where a type belongs, do not create it yet. Begin with behavior and wait until
ownership/dependencies are evident.

---

## 15. Immediate Next Work

1. Decide which executable client Milestone 1 uses.
2. Decide initial Neo framing and handshake/version fields.
3. Record the choice in an ADR and small `docs/contracts/` specification.
4. Create only the minimal .NET 10 solution, server, and integration-test projects.
5. Implement host lifecycle and one bounded listener.
6. Complete Milestone 1 tests and run instructions.
7. Review the resulting architecture before selecting Milestone 2.

Do not begin identity, database, domain migration, matchmaking, or website work before the
connection slice is accepted.
