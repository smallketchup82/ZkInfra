# Neo Vertical-Slice Delivery Matrix

> **Filename note:** Retained as `MIGRATION_MATRIX.md` so existing links remain valid. This is no
> longer a legacy-type migration inventory.
>
> **Snapshot:** 2026-08-15.
>
> **Active milestone:** 1 — Successful Client Connection.

Read [`../PLANNING.md`](../PLANNING.md) first.

---

## 1. Status Vocabulary

| Status | Meaning |
|---|---|
| **Proposed** | Directional future outcome; scope may change. |
| **Definition needed** | Outcome is selected but actors/contracts/exclusions are not settled. |
| **Ready** | Inputs, outputs, tests, exclusions, and decisions are documented. |
| **In progress** | Implementation is actively advancing the observable outcome. |
| **Demonstrated** | Outcome works manually through the real boundary. |
| **Tested** | Required automated tests pass through the relevant boundary. |
| **Accepted** | Definition of done is met and documentation/evidence are current. |
| **Blocked** | A named external decision or dependency prevents useful progress. |
| **Historical** | Research or implementation retained for reference, not current architecture. |

Files and projects are not progress units. A milestone advances only through observable evidence.

---

## 2. Repository Reset State

| Item | State | Evidence / meaning |
|---|---|---|
| `main` implementation | Empty by design | Documentation-only clean start |
| `alpha` implementation | Historical archive | Commit `451eb42` preserves the first modernization attempt |
| Legacy server | Historical research source | Read-only `Zero-K-Infrastructure` checkout |
| Zero-K game module | Historical research source | `ZeroK-RTS/Zero-K` checkout reviewed previously |
| Backward compatibility | Not required by default | Must be selected per boundary through a current decision |
| Development strategy | Accepted | Vertical slices with minimum necessary architecture |
| Whole-class legacy copying | Prohibited | Narrow functional algorithm exception only |

---

## 3. Milestone Overview

| # | Milestone | Status | Evidence required for acceptance |
|---:|---|---|---|
| 1 | Successful client connection | **Definition needed** | Selected client/protocol, real socket demo, lifecycle/concurrency/bounds tests, run guide |
| 2 | Session identity | Proposed | One create/auth flow through real persistence and protocol |
| 3 | Presence and direct messaging | Proposed | Two clients observe presence and exchange one authorized message |
| 4 | Channel | Proposed | Join, message, and leave through authoritative channel state |
| 5 | Battle room | Proposed | Create/join/update/leave one room through real clients |
| 6 | Game launch | Proposed | One supported Spring/game version launches and clients receive connection data |
| 7 | Result round trip | Proposed | One result and replay finalize idempotently and are queryable |
| 8 | Matchmaking | Proposed | Queue, proposal, acceptance, and game launch complete end to end |
| 9 | Progression | Proposed | One result updates one durable rating/progression view |
| 10 | Website | Proposed | One authenticated Neo-backed page receives a real-time update |
| 11 | Expansion | Proposed | Additional systems delivered as separately accepted slices |

Only the active milestone authorizes implementation work. Proposed milestones do not authorize
creating their projects, entities, tables, or dependencies early.

---

## 4. Milestone 1 Decision Gate

These decisions are required before code is scaffolded:

| Decision | Status | Options / question | Evidence to record |
|---|---|---|---|
| Client executable | Open | Purpose-built Neo client, modified lobby client, or legacy lobby client | Exact repository/process/version |
| Transport | Open | TCP, WebSocket, QUIC, or another justified choice | Why it fits the chosen client and next slice |
| Framing | Open | Length prefix, newline JSON, or another bounded versioned frame | Byte-level examples and max size |
| Handshake | Open | Protocol/version/capabilities/connection identifier | Success and rejection examples |
| Host model | Open | Generic Host, ASP.NET Core host, or minimal custom host | Startup/shutdown/config rationale |
| Timeouts/limits | Open | Idle, handshake, frame, connection, and queue limits | Defaults and test cases |
| Project names | Open | Minimal server/test naming | ADR or milestone contract |

Do not infer “game client” to mean the Lua game module; it does not open the lobby connection.

---

## 5. Milestone 1 Work Breakdown

| Work item | Status | Completion evidence |
|---|---|---|
| Choose and document the client | Not started | Accepted ADR/milestone decision |
| Specify versioned handshake/framing | Not started | `docs/contracts/` byte examples and rejection behavior |
| Create minimal .NET 10 solution | Not started | Only server and integration-test projects unless justified |
| Typed listener configuration | Not started | Configuration tests and actionable bind failure |
| Async listener lifecycle | Not started | Start, accept, cancel, and stop tests |
| Connection ownership | Not started | Unique ID, one disposal path, no leaked tasks |
| Bounded reader/parser | Not started | Oversized, partial, malformed, and slow input tests |
| Handshake response | Not started | Exact integration assertion |
| Concurrent clients | Not started | Repeated multi-client test |
| Structured diagnostics | Not started | Correlated connect/disconnect/rejection events |
| Local run guide | Not started | Clean-clone commands and expected output |
| Milestone review | Not started | Definition of done checked and next slice selected |

### Explicitly deferred

- Accounts, authentication, Steam, moderation, and permissions.
- EF Core, PostgreSQL, repositories, migrations, and domain catalogs.
- Channels, chat, battles, matchmaking, PlanetWars, and Spring hosting.
- REST, SignalR, Sentry integration, Blazor, and Tailwind.
- Legacy message inventory implementation unless compatibility is explicitly selected.

---

## 6. Historical Reference Inventory

| Reference | Status | Permitted use |
|---|---|---|
| `docs/LEGACY_PROTOCOL.md` | Historical | Discover legacy behavior and edge cases; not a Neo contract |
| `docs/GAME_ENGINE_CONTRACT.md` | Historical | Discover Spring/game inputs and outputs for a future launch slice |
| `alpha` branch | Historical | Research/recovery; no whole-tree or whole-class copying |
| Legacy matchmaking/rating math | Candidate algorithm source | Characterize and port only the functional core when its slice arrives |
| Legacy database schema/entities | Historical | Understand data semantics for future migration; never seed Neo domain layout |
| Legacy website | Historical UX reference | Inform future web slice without forcing route or implementation parity |

---

## 7. Technology Activation Matrix

| Technology | Current state | Earliest justified trigger |
|---|---|---|
| .NET 10 | Agreed | Milestone 1 |
| Hosting framework | Open | Milestone 1 listener lifecycle decision |
| EF Core | Deferred | Milestone 2 or first slice requiring durable state |
| PostgreSQL | Deferred | First persistence integration test |
| MediatR | Deferred candidate | Multiple stable use cases/pipeline behaviors |
| Mapping library | Deferred candidate | Demonstrated repetitive mechanical mapping |
| Sentry | Deferred | Operational diagnostics slice and privacy policy |
| REST | Deferred | First HTTP-visible use case |
| SignalR | Deferred | Website real-time slice |
| Blazor/Tailwind | Deferred planned direction | Website milestone |

---

## 8. Evidence Register

Add entries only for reproducible evidence.

| Date | Milestone | Evidence | Location/result |
|---|---:|---|---|
| 2026-08-15 | Reset | Prior implementation archived | `alpha` at `451eb42` |
| 2026-08-15 | Reset | Code removed from new `main`; documentation retained | Reset commit following archive |

---

## 9. Decision Queue

Ordered by when the project needs an answer:

1. Milestone 1 client executable and ownership.
2. New protocol transport, framing, versioning, and handshake.
3. Connection/time/resource limits.
4. Minimal host and project layout.
5. Milestone 2 identity outcome and whether persistence begins there.
6. Identifier strategy when the first durable domain concept appears.
7. EF Core/PostgreSQL conventions when persistence is activated.
8. Spring/game supported-version policy before game launch.
9. Website hosting/render mode before the web milestone.

---

## 10. Update Rules

When work changes state:

1. Update only the active milestone and evidence actually demonstrated.
2. Link tests, captures, commands, or ADRs rather than reporting percentages.
3. Record new scope explicitly; do not hide it inside a generic “server” task.
4. Keep deferred work deferred.
5. Move architectural choices into `docs/decisions/`.
6. Put adopted Neo wire contracts under `docs/contracts/`.
7. Keep legacy details in historical reference documents.
8. Select the next milestone only after the current definition of done is accepted.
