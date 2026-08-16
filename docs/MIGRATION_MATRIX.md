# ZkInfraNeo Migration Matrix

> **Purpose:** Living inventory of legacy responsibilities, target artifacts, implementation
> status, evidence, and next work.
>
> **Snapshot date:** 2026-08-10.
>
> Update this file when work changes state; do not mark an item complete because a similarly named
> file exists.

Read [`../PLANNING.md`](../PLANNING.md) first. Protocol compatibility details live in
[`LEGACY_PROTOCOL.md`](LEGACY_PROTOCOL.md).

---

## 1. Status Vocabulary

Use one of these statuses consistently:

| Status | Meaning |
|---|---|
| **Not inventoried** | Relevant legacy behavior/types have not been systematically located. |
| **Inventoried** | Sources and responsibilities are known, but target design is not established. |
| **Extracted draft** | A target type exists, usually adapted from legacy data, but boundaries and invariants remain under review. |
| **In design** | Classification, aggregate boundaries, identifiers, and behavior are actively being decided. |
| **Implemented** | Target behavior exists and compiles, but parity/quality evidence is incomplete. |
| **Characterized** | Legacy behavior has representative input/output tests or fixtures. |
| **Unit tested** | Target domain/application behavior has meaningful isolated coverage. |
| **Integration tested** | Target persistence, transport, or external boundary is verified against realistic infrastructure. |
| **Parity tested** | Legacy compatibility is verified for the defined scope. |
| **Accepted** | Meets the relevant definition of done in `PLANNING.md`. |
| **Blocked** | Cannot progress until a named decision/dependency is resolved. |
| **Reference copy** | File is retained to remember legacy behavior and is not modernized implementation. |
| **Scaffold** | Empty/default shell with no meaningful implementation. |

An item may list multiple evidence statuses, such as `Implemented; unit tested`.

---

## 2. Overall Layer Status

| Layer/capability | Current state | Evidence | Next milestone |
|---|---|---|---|
| Project planning | Implemented | `PLANNING.md` and this matrix | Keep synchronized with decisions and code |
| Legacy behavior reference | Implemented draft | `LEGACY_PROTOCOL.md`; complete 73-message registration inventory | Add per-message golden fixtures and captured exchanges |
| Game/engine behavior reference | Implemented draft | `GAME_ENGINE_CONTRACT.md`; current game checkout reviewed | Golden start scripts and 12 typed game-event parsers |
| Domain model | Extracted draft | Approximately 96 files under `Zk.Core/Domain` | Review by bounded context; add `Zk.Core.Tests` |
| Domain algorithms | In design/implemented draft | WHR models/service; portions of social/PlanetWars behavior | Characterization tests and dependency cleanup |
| Application layer | Not implemented | No `Zk.Application` project | Establish project and first authentication use case |
| Lobby protocol DTOs | Not implemented | Only documentation exists in target | Add `Zk.Protocol` and exact serializer tests |
| EF Core persistence | Broken transition | Legacy context references removed types | Replace context per vertical slice |
| Repositories | Contracts only | Account/rating interfaces; no implementations | Account repository with PostgreSQL test |
| Database migrations | Not implemented | No target migrations | New schema baseline and legacy crosswalk plan |
| TCP server | Scaffold | Empty networking/hosted-service files | Async listener and `Welcome` compatibility test |
| Lobby runtime state | Not implemented | No session/channel/battle owners | Select state-ownership pattern and implement sessions |
| REST API | Scaffold | Empty controllers; template endpoint | API conventions and first identity endpoint |
| SignalR | Not implemented | Architectural direction documented | Real-time publisher abstraction after application events |
| Sentry/observability | Not implemented | Architectural direction documented | Host integration with privacy policy |
| Spring engine orchestration | Reference copy/absent | Legacy and game-module boundary documented | Infrastructure boundary design and parser fixtures |
| Matchmaking runtime | Scaffold | Empty hosted service; domain rating math only | Characterize queues/proposals after lobby foundation |
| PlanetWars runtime | Not implemented | Domain data drafts only | Characterize phase/economy algorithms |
| Website | Scaffold | Default Blazor template | Page inventory, design tokens, auth UX |
| Automated tests | Minimal/scaffold | One unconditional pass plus SQLite fixture | Create real domain and protocol test suites |
| Data migration/cutover | Not inventoried | Legacy migrations exist only in legacy repo | Schema/data-volume audit |

---

## 3. Current Build and Repository Snapshot

This section is a dated observation and should be updated after stabilization.

| Check | Observation on 2026-08-10 |
|---|---|
| Target SDK | .NET 10.0.302 available |
| `Zk.Core` | Compiles, but emits nullability warnings |
| `Zk.Data` | Does not compile; old context/services reference deleted EF entity namespaces |
| Solution | Does not build end-to-end |
| Blazor WebAssembly | Local runtime pack missing |
| SDK workloads | Local workload manifest installation requires repair or resolver workaround |
| Meaningful domain tests | None |
| Target database migrations | None |
| Working tree | Large uncommitted/staged domain extraction and legacy deletion set |

Do not use these counts as permanent acceptance criteria. The important fact is that the domain
extraction is ahead of all downstream layers and has temporarily broken their legacy references.

---

## 4. Domain Bounded Context Overview

| Context | Legacy source areas | Target location | Current status | Primary unresolved work |
|---|---|---|---|---|
| Common/domain kernel | Mixed legacy bases/utilities | `Zk.Core/Domain/Common` | Extracted draft | Equality, IDs, time/result conventions |
| Identity | `ZkData/Ef/Account`, auth logic in `LoginChecker` and account extensions | `Zk.Core/Domain/Identity` | In design; implemented draft | Tests, aggregate scope, auth boundary, typed IDs |
| Commanders | `ZkData/Ef/Commander` | `Zk.Core/Domain/Commanders` | Extracted draft | Aggregate ownership, invariants, persistence-only link classification |
| Community | Forums/news/chat/search EF types and website/server managers | `Zk.Core/Domain/Community` | Extracted draft | Split write aggregates/read models; authorization and history semantics |
| Content library | Resource EF types, downloader/ContentService | `Zk.Core/Domain/ContentLibrary` | Extracted draft | Resource identity, files/dependencies ownership, map metadata behavior |
| Matchmaking/config | Autohost/game mode/dynamic config | `Zk.Core/Domain/Matchmaking/Configuration` | Extracted draft | Decide config vs domain; options boundaries |
| Matches | SpringBattle records and result handling | `Zk.Core/Domain/Matchmaking/Matches` | Extracted draft | Aggregate boundary, append-only history, debrief/result behavior |
| Ratings | `ZkData/Ef/WHR`, map ratings, ranks | `Zk.Core/Domain/Matchmaking/Ratings` | Implemented draft | Characterization tests, state ownership, repository mapping |
| Moderation | Punishments, reports, blocked host/company | `Zk.Core/Domain/Moderation` | Extracted draft | Rename/context decision, CIDR/network rules, authorization |
| Monetization | Contributions, jars, kudos, PayPal | `Zk.Core/Domain/Monetization` | Extracted draft | Payment boundary, idempotency, email, money/value objects |
| PlanetWars | Galaxy/planet/faction structures and server handlers | `Zk.Core/Domain/PlanetWars` | Extracted draft | Aggregate boundaries and characterization of turn/economy logic |
| Progression | Campaigns, missions, unlocks | `Zk.Core/Domain/Progression` | Extracted draft | Separate content/read rows from behavior; tests and ID strategy |
| Social | Clans, factions, treaties, roles, polls | `Zk.Core/Domain/Social` | Extracted draft | Public mutation cleanup, aggregate boundaries, trade characterization |

---

## 5. Domain File Inventory and Review Queue

### 5.1 Common

| Target type | Intended classification | Status | Review notes |
|---|---|---|---|
| `Entity<TId>` | Domain base type | Implemented draft | Decide equality policy and whether identity equality belongs here |
| `ValueObject` | Domain base type | Implemented draft | Empty component sequence/hash behavior needs tests |
| `IDateService` | Unclassified/empty | Scaffold | Prefer `TimeProvider` or application abstraction; file currently empty |

### 5.2 Identity

| Target type | Intended classification | Status | Review notes |
|---|---|---|---|
| `Account` | Aggregate root | Implemented draft | Strong behavior exists; scope still includes forum/kudos concerns |
| `AccountId` | Strongly typed identifier | Implemented draft | Establish consistent ID pattern and EF converter strategy |
| `PasswordHash` | Value object/auth compatibility type | Implemented draft | BCrypt dependency and MD5 boundary placement need decision/tests |
| `AccountActivity` | Value object | Implemented draft | Immutable transition tests required |
| `Avatar` | Value object | Implemented draft | Confirm whether image identity/location belongs here |
| `ClientFingerprint` | Owned entity or separate security record | Implemented draft | Privacy/retention and aggregate growth require review |
| `AccountRelation` | Owned entity or relation aggregate | Implemented draft | Concurrency and large relation-set loading require review |
| `IAccountRepository` | Repository contract | Implemented draft | Decide whether contract belongs in Domain or Application |

Identity behavior still to discover/characterize:

- Legacy username and alias behavior.
- Password migration and compatibility cases.
- Steam token linking and conflicts.
- RSA challenge/public-key behavior.
- Ban/VPN/connection-attempt rules.
- Smurf/fingerprint lookup semantics.
- Session-token creation and invalidation.
- Multiple simultaneous connection behavior.
- Initial post-login synchronization and visibility.

### 5.3 Commanders

All are currently `Extracted draft` with no meaningful target tests.

| Target type | Candidate classification | Key review question |
|---|---|---|
| `Commander` | Aggregate root | Does one commander own all slots/modules/decorations transactionally? |
| `CommanderModule` | Owned entity/link | Is this behavioral or a persisted assignment row? |
| `CommanderSlot` | Owned entity/configuration | Is slot definition shared configuration or per-commander state? |
| `CommanderDecoration` | Owned entity/link | Which aggregate enforces decoration constraints? |
| `CommanderDecorationSlot` | Configuration/value | Is it identity-bearing domain state? |
| `CommanderDecorationIcon` | Configuration/value | Is this content metadata rather than an entity? |

### 5.4 Community

All are currently `Extracted draft` unless noted.

| Area | Target types | Review focus |
|---|---|---|
| Communications | `LobbyChannelTopic`, `LobbyChatHistory`, `SayPlace`, `SaySource` | Persisted history versus runtime channel state; protocol enums must remain separate |
| Forums | `ForumCategory`, `ForumThread`, `ForumPost`, `ForumPostEdit`, `ForumLastRead`, `ForumThreadLastRead`, `AccountForumVote` | Aggregate size, edit/vote invariants, read-model projections, authorization |
| News | `News`, `LobbyNews` | Duplication and whether lobby news is a projection |
| Search | `Word`, `ForumPostWord` | Likely persistence/search-index records, not domain aggregates |

### 5.5 Content Library

| Target type | Candidate classification | Status | Review focus |
|---|---|---|---|
| `Resource` | Aggregate root | Extracted draft | Identity, versioning, registration, map metadata, tag behavior |
| `ResourceContentFile` | Owned entity/persistence record | Extracted draft | File hashes/links and storage boundary |
| `ResourceDependency` | Owned value/entity | Extracted draft | Direction, cycles, dependency resolution |
| `AccountMapBan` | Player preference/link | Extracted draft | Rename to `PlayerMapBan`; ownership and queue query needs |
| `MapPollOption` | Rating input/history | Extracted draft | Naming conflict and whether append-only record |
| `MapPollOutcomes` | Rating input/history | Extracted draft | Class/file naming inconsistency and pluralization |

Missing or not yet classified legacy content concepts include ContentService request/response DTOs,
engine lists/defaults, mission packages, torrent data, unitsync metadata, mirrors, and downloader
state. Many belong to application/infrastructure rather than the domain.

### 5.6 Matchmaking, Matches, and Ratings

| Target type | Candidate classification | Status | Review focus |
|---|---|---|---|
| `Autohost` | Domain configuration or typed options | Extracted draft | Persistent config versus runtime battle template |
| `DynamicConfig` | Configuration record | Extracted draft | Likely replace DB lookups with typed configuration |
| `GameMode` | Aggregate/configuration | Extracted draft | Content ownership, versioning, maintainer permissions |
| `SpringBattle` | Match-history aggregate root | Extracted draft | Immutable completion record versus mutable live battle |
| `SpringBattlePlayer` | Match-history child | Extracted draft | Snapshot data and account identity |
| `SpringBattleBot` | Match-history child | Extracted draft | Snapshot data and AI identity |
| `PlayerRating` | Aggregate/root record | Implemented draft | Update lifecycle, ranks, concurrency/versioning |
| `WHRGame` | Pure calculation model | Implemented draft | Legacy numeric parity fixtures |
| `WHRPlayer` | Pure calculation model | Implemented draft | Timeline mutation, memory behavior, parity |
| `WHRPlayerDay` | Pure calculation model | Implemented draft | Public mutable numerical workspace is intentional only if tested |
| `RatingCalculatorService` | Domain calculation service/runtime cache mix | Implemented draft | Split pure calculation from cache/state ownership |
| `IPlayerRatingRepository` | Repository contract | Implemented draft | Application/domain placement and batch operations |
| `MatchmakingConsts` | Constants/policy | Extracted draft | Remove deployment-mode/global dependency |

Legacy runtime types not yet represented include queue configuration, player entries, proposed
battles, party membership, invitations, bans/penalties, map veto selection, balancing context,
matchmaker battle variants, and the deterministic tick workflow. These are not automatically
persistent domain entities; most belong to application/server runtime models.

### 5.7 Moderation

| Target type | Candidate classification | Status | Review focus |
|---|---|---|---|
| `Punishment` | Aggregate root/history | Extracted draft | Scope flags, expiry policy, issuer, appeal/audit behavior |
| `AbuseReport` | Aggregate root | Extracted draft | Evidence, status lifecycle, privacy, moderation workflow |
| `BlockedNetwork` | Aggregate/policy record | Extracted draft | Merged host/company semantics, CIDR parsing, reason/expiry |

Determine whether the bounded context should remain `Moderation` or become `TrustAndSafety`; do not
rename repeatedly without a decision record.

### 5.8 Monetization

| Target type | Candidate classification | Status | Review focus |
|---|---|---|---|
| `Contribution` | Payment/contribution record | Extracted draft | Money/currency value objects, idempotency, provider identity |
| `ContributionJar` | Aggregate root | Extracted draft | Ownership, guarantees, balances, permissions |
| `KudosPurchase` | Purchase record/aggregate | Extracted draft | Transaction semantics and unlock link |

PayPal parsing, verification, exchange rates, email, HTTP requests, and provider DTOs belong in
infrastructure. They must not be methods on domain entities or static database helpers.

### 5.9 PlanetWars

All current files are extracted drafts without characterization or integration tests.

| Area | Target types | Review focus |
|---|---|---|
| Galaxy | `Galaxy`, `Event`, `PlanetWarsModes` | Galaxy lifecycle, event history, phase/config split |
| Planets | `Planet`, `PlanetFaction`, `PlanetLink`, `PlanetOwnerHistory`, `PlanetStructure`, `PlayerPlanetAttack` | Ownership boundaries, structures, links, attacks, history |
| Player state | `PlayerMetagameProfile` | Economy, charges, production, concurrency |
| Structure catalog | `StructureType` | Static content/config versus aggregate |
| Policies/constants | `PlanetWarsConsts` | Replace mutable/static environment configuration with explicit policies |

Legacy behavior still requiring characterization includes:

- Attack and defense collection phases.
- Squad formation and defender assignment.
- Attack charge grant/spend timing.
- Metal, bomber, dropship, and warpcore quotas.
- Influence and ownership changes.
- Structure power, destruction, evacuation, decay, and construction.
- Galaxy tick and victory conditions.
- Parallel attacks and attacker-faction keys.
- Battle-result integration and idempotency.

### 5.10 Progression

| Area | Target types | Current status | Review focus |
|---|---|---|---|
| Unlocks | `Unlock`, `PlayerUnlock` | Extracted draft | Prerequisites, count semantics, purchase/progression ownership |
| Campaign definition | `Campaign`, `CampaignPlanet`, `CampaignLink`, `CampaignVar`, `CampaignJournal`, related var types | Extracted draft | Much may be content/configuration rather than transactional aggregate state |
| Player campaign state | `PlayerCampaignProgress`, `PlayerCampaignVar`, `PlayerCampaignJournalProgress` | Extracted draft | Aggregate ownership, sparse storage, concurrency |
| Missions | `Mission`, `MissionScore`, `MissionRating` | Extracted/reference mix | Package generation belongs to infrastructure; result/invariant scope needs review |
| Campaign events | `CampaignEvent` | Extracted draft | Audit/history semantics and source identity |

The copied `MissionUpdater` is a reference implementation and currently depends on deleted
unitsync/resource types, filesystem paths, global configuration, and direct EF access.

### 5.11 Social

| Area | Target types | Current status | Review focus |
|---|---|---|---|
| Clans | `Clan` | Implemented draft | Membership is currently external; validation and permission behavior need tests |
| Factions/treaties | `Faction`, `FactionTreaty`, `TreatyEffect`, `TreatyEffectType` | Implemented draft | Public setters, explicit aggregate inputs, trade formula parity |
| Governance | `Poll`, `PollOption`, `PollVote` | Extracted draft | Poll lifecycle, eligibility, visibility, vote consistency |
| Roles | `RoleType`, `RoleAssignment`, `RoleTypeHierarchy` | Extracted draft | Role graph queries, appointment/recall authority, cycles |

---

## 6. Legacy Lobby Server Subsystem Matrix

| Legacy subsystem | Important legacy files | Externally visible responsibility | Target destination | Status |
|---|---|---|---|---|
| TCP listener | `TcpTransportServerListener`, `TcpTransport`, `ServerRunner` | Accepts raw lobby connections and reads lines | `Zk.Server/Lobby/Transport` | Not implemented |
| Wire registry/serializer | `CommandJsonSerializer`, protocol DTOs | Type-token plus compact JSON framing | `Zk.Protocol` | Documented only |
| Connection lifecycle | `ClientConnection` | Welcome challenge, pre-auth dispatch, close behavior | Connection state owner | Not implemented |
| Authentication | `LoginChecker`, `ClientConnection` | Login/register, Steam/RSA/password, bans, sessions | Identity application use cases + gateways | Domain draft only |
| Authenticated dispatch | `ConnectedUser` | Processes client commands and throttles | Application handlers + session owner | Not implemented |
| Presence/visibility | `ZkLobbyServer`, `ConnectedUser` | User sync, status, disconnect, visibility | Session/presence state owners | Not implemented |
| Channels | `ChannelManager`, `Channel`, `ConnectedUser` | Join/leave/topic/membership/default channels | Channel state owner | Not implemented |
| Chat | `ConnectedUser`, `ChatRelay`, relay sources | Channel/PM/battle/game chat and relays | Messaging application + channel/battle owners | Not implemented |
| Offline messages | `OfflineMessageHandler` | Delivers stored missed messages | Messaging use cases/repository | Not implemented |
| Battles | `ServerBattle` | Room state, players, bots, options, lifecycle | Battle state owner | Not implemented |
| Battle commands | `autohost/Commands` | 50 concrete text commands and permission checks | Battle command handlers/policies | Source-verified inventory documented |
| Battle polls | `CommandPoll`, `ServerBattle` | Vote creation, eligibility, timeout, outcome | Battle state owner | Not implemented |
| Balancing | `Balancer`, `PartitionBalance`, `StartSetup` | Team assignment and start configuration | Domain algorithm + application use case | Inventoried |
| Parties | `PartyManager` | Invites, membership, status | Party state owner | Not implemented |
| Matchmaking | `MatchMaker/*` | Queues, readiness, penalties, match proposal/start | Matchmaking state owner | Protocol documented; runtime absent |
| PlanetWars matchmaking | `PlanetWarsMatchMaker*` | Phase volunteers, assignments, battle launch | PlanetWars state owner | Domain data draft only |
| PlanetWars turn processing | `PlanetWarsTurnHandler` | Economy, ownership, structures, victory | Domain services + application orchestration | Inventoried; not characterized |
| Spring process | `DedicatedServer`, `Spring`, `Talker` | Scripts, process, UDP events, cleanup | `Zk.Infrastructure/SpringEngine` | Not implemented |
| Battle results | `BattleResultHandler`, `ReplayStorage` | History, awards, logs, XP, ratings, replays | Application workflow + infrastructure | Not implemented |
| News/ladder/forum | Manager classes | Post-login/current community summaries | Query services + protocol mapping | Not implemented |
| Chat relay | `ChatRelay`, Discord/Spring/Zk sources | Cross-network messages | Infrastructure relay adapters | Not implemented |
| Content/download | PlasmaDownloader and content services | Engines, games, maps, mission packages | Content application/infrastructure | Reference remnants only |

---

## 7. External Boundary Matrix

| Boundary | Legacy behavior | Target abstraction | Status | Key risks |
|---|---|---|---|---|
| PostgreSQL/database | Legacy primarily SQL Server/EF6-style graph | Repositories/query services in `Zk.Data` | Broken transition | Schema redesign and ID migration |
| Steam authentication | Web API ticket validation | `ISteamAuthenticationGateway` candidate | Copied reference | Ticket secrecy, retries, rate limits |
| Steam profile/DLC | Summary and ownership APIs | Steam profile/ownership gateway | Copied reference | Caching, API failure policy |
| PayPal IPN | Raw post-back verification | Payment verification gateway | Copied reference | Obsolete endpoints, idempotency, fraud |
| Currency conversion | Legacy third-party HTTP endpoint | Exchange-rate gateway/policy | Copied reference | Legacy endpoint availability/accuracy |
| Email | SMTP from static helper | Email notification gateway | Copied reference | Secret/config and retry behavior |
| GeoIP/VPN | Login checks and block lists | Network risk gateway/policy | Not designed | Privacy, false positives, data updates |
| Discord | Chat relay | Discord relay adapter | Not implemented | Rate limits, loops, identity mapping |
| Spring engine | Child process and UDP | Dedicated server gateway/session | Not implemented | Ports, cleanup, crashes, OS portability |
| Zero-K game module | Start modoptions/custom keys and `SPRINGIE:` result events | Versioned game-contract adapter/parsers | Inventoried | Cross-version drift, untrusted strings, result idempotency |
| Replay/content storage | Local paths/uploads | Storage abstractions | Not implemented | Migration, durability, URLs |
| Sentry | None/legacy diagnostics | ASP.NET/worker/process diagnostics | Planned | PII and token scrubbing |
| SignalR | None | Website real-time publisher | Planned | Authorization and missed-event recovery |

---

## 8. HTTP and Website Migration Matrix

### 8.1 Server/API compatibility surfaces

| Surface | Legacy status | Target status | Required work |
|---|---|---|---|
| ContentService framed POST | Documented; source exists | Not implemented | Verify all request types; compatibility controller/serializer |
| Lobby website bridge | Documented routes | Not implemented | Session-to-lobby command application bridge |
| PayPal contribution routes | Documented/reference copied | Not implemented | Modern secure provider adapter and compatibility responses |
| Modern REST `/api/v1` | New target | Empty controller scaffolds | Conventions, auth, OpenAPI, use cases |
| SignalR hubs | New target | Not implemented | Event projection, groups, reconnect/query behavior |

### 8.2 Website areas requiring inventory

The legacy website is too broad to treat as one migration item. Create a row per route/controller
group during Phase 8.

| Website area | Legacy source | Inventory | Blazor design | Implemented | Parity/visual evidence |
|---|---|---:|---:|---:|---:|
| Global layout/navigation | `Zero-K.info/Views/Shared`, styles/scripts | Not inventoried | No | No | None |
| Login/logout/account | Account/user controllers/views | Not inventoried | Direction documented | No | None |
| Home/news/community | Home/news views and managers | Not inventoried | No | No | None |
| Forums | Forum controllers/views/parser | Not inventoried | No | No | None |
| Battles/replays | Battle controllers/views | Not inventoried | No | No | None |
| Ladders/ratings | Ladder/account views | Not inventoried | No | No | None |
| Maps/content | Maps/resources/content service | Not inventoried | No | No | None |
| Missions/campaign | Mission/campaign views | Not inventoried | No | No | None |
| PlanetWars | PlanetWars controllers/views | Not inventoried | No | No | None |
| Clans/factions | Clan/faction views | Not inventoried | No | No | None |
| Contributions/kudos | Contribution/store views | Not inventoried | No | No | None |
| Admin/moderation | Admin/report/punishment views | Not inventoried | No | No | None |
| Wiki/static/development pages | Mixed | Not inventoried | No | No | None |

Current `Zk.Web` Counter/Weather/Home template pages do not count as migration progress.

---

## 9. Test Coverage Matrix

| Test area | Current coverage | Required first milestone |
|---|---|---|
| Entity/value-object invariants | None | Identity constructor and transition suite |
| Password compatibility | None | Legacy MD5 input and BCrypt storage fixtures |
| WHR calculations | None | Legacy characterization fixtures with numeric tolerances |
| PlanetWars calculations | None | Economy/influence/phase fixtures |
| Protocol serializer | None | Golden fixtures for framing/nulls/enums/fields |
| Authentication application flow | None | Success and all legacy result-code branches |
| EF mapping/repositories | None | Account round trip against PostgreSQL |
| TCP lifecycle | None | Welcome/login/disconnect integration test |
| Channel/battle concurrency | None | Ordered join/leave/disconnect race tests |
| Spring process boundary | None | Fake process/UDP harness |
| REST API | None | Auth, validation, ProblemDetails/compatibility response tests |
| SignalR | None | Authorized delivery/reconnect test |
| Website components | Template only | Login form/component tests |
| Website end-to-end | None | Login/logout and one representative page |
| Visual regression/accessibility | None | Shared layout baseline |
| Architecture boundaries | None | Core dependency and forbidden navigation/static-state rules |

---

## 10. Decision and Dependency Queue

Resolve these before the named downstream phase:

| Decision | Needed by | Current state |
|---|---|---|
| Strongly typed ID convention and converters | Domain completion/persistence | Open |
| Legacy integer-to-UUID crosswalk strategy | Persistence schema | Open |
| Aggregate boundaries for Identity relations/fingerprints | Identity acceptance | Open |
| Domain exception versus result convention | Broad domain/application work | Open |
| Repository interface placement | Application project creation | Open |
| Mapping library and allowed use cases | Persistence/application | Candidate: AutoMapper/equivalent |
| MediatR usage conventions | Application project creation | Candidate/likely |
| Runtime state ownership implementation | Server foundation | Channels versus actor framework open |
| Durable outbox/event delivery | SignalR/external side effects | Open |
| Blazor render modes/hosting | Website foundation | Open |
| Authentication mechanism for modern website/API | First REST/Blazor auth slice | Open |
| Legacy password migration strategy | Authentication persistence slice | Open |
| Payment provider modernization | Monetization implementation | Open |
| Content/replay storage target | Game orchestration/deployment | Open |

Each resolved cross-cutting decision should receive an ADR in `docs/decisions/`.

---

## 11. Near-Term Work Queue

Ordered for the current domain-first phase:

1. Add `Zk.Core.Tests` to the solution.
2. Review and test `Entity<TId>` and `ValueObject` foundations.
3. Review Identity classification and aggregate size.
4. Add Identity invariants and legacy password characterization tests.
5. Fix reviewed Identity nullability warnings.
6. Decide typed-ID conventions before proliferating raw `Guid` identities further.
7. Separate pure WHR calculations from mutable cache/state ownership.
8. Capture legacy WHR outputs and add parity tests.
9. Review ContentLibrary classification, especially map poll and resource child types.
10. Review match-history types separately from live battle runtime state.
11. Review Progression/Campaign types for configuration versus aggregates.
12. Characterize social treaty and PlanetWars formulas before cleanup.
13. Continue through remaining bounded contexts.
14. Only then begin the account persistence/authentication vertical slice.

---

## 12. How to Update This Matrix

When completing work:

1. Change only the rows whose exit criteria were met.
2. Add evidence: test file, implementation path, migration, capture, or decision record.
3. Record newly discovered legacy responsibilities instead of hiding scope growth.
4. Move unresolved questions into the decision queue.
5. Update the snapshot date for broad reviews, not every typo.
6. Keep lobby message details in `LEGACY_PROTOCOL.md` and Spring/game details in
   `GAME_ENGINE_CONTRACT.md`; link rather than duplicate exact schemas.

Do not use percentages for individual contexts unless the project later defines measurable
checklists. Terms such as “almost complete” are less useful than explicit missing evidence.
