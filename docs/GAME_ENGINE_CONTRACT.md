# Neo ↔ Zero-K Game/Engine Contract

> **Neo reset notice (2026-08-15):** Historical research only. This document predates Neo's
> vertical-slice restart and is not a binding compatibility contract. Its normative language
> describes the earlier migration plan unless a future game-launch milestone adopts it explicitly.
>
> **Document role:** Reference for the legacy boundary between the server, Spring dedicated engine,
> and the Zero-K game module.
>
> **Source checkout reviewed:** `Zero-K-Client/`, repository `ZeroK-RTS/Zero-K`, branch `master`,
> commit `a50c653c5c74`.
>
> **Legacy host reference:** `Zero-K-Infrastructure/Shared/LobbyClient/DedicatedServer.cs` and
> `Zero-K-Infrastructure/ZkLobbyServer/SpringieInterface/`.
>
> **Last substantive review:** 2026-08-10.

Read [`../PLANNING.md`](../PLANNING.md) first. Lobby TCP and HTTP compatibility live in
[`LEGACY_PROTOCOL.md`](LEGACY_PROTOCOL.md).

---

## 1. What This Repository Is

The checkout commonly called the “game client” is the **Zero-K game module**, primarily Lua code,
assets, units, widgets, gadgets, and game configuration running inside the Spring engine. It is
not the Chobby lobby application and it does not directly implement Neo's JSON-lines TCP protocol.

This distinction produces three separate compatibility surfaces:

| Consumer/producer | Boundary |
|---|---|
| Chobby/lobby client | Typed lobby frames over TCP; documented in `LEGACY_PROTOCOL.md` |
| Spring engine | Start script, UDP dedicated-server events, process lifecycle, replay and infolog files |
| Zero-K game module | Modoptions, player custom keys, mapoptions, and `SPRINGIE:` messages carried through Spring |

The game module changes independently from server code. Neo must test supported game versions
rather than assuming the current checkout is the only possible runtime package.

---

## 2. End-to-End Boundary

```mermaid
sequenceDiagram
    participant Neo as "Neo lobby/application"
    participant Host as "Neo Spring host adapter"
    participant Spring as "Spring dedicated engine"
    participant Game as "Zero-K Lua game module"
    participant Results as "Neo result processing"

    Neo->>Host: Authoritative battle/start model
    Host->>Host: Add server modoptions and player custom keys
    Host->>Spring: Generated start script
    Spring->>Game: Modoptions, mapoptions, teams, players, custom keys
    Game->>Spring: "SPRINGIE:<event>" via private host chat
    Spring->>Host: UDP PLAYER_CHAT and lifecycle events
    Host->>Host: Validate/corroborate event text
    Host->>Results: Structured result plus bounded raw extras
    Results->>Neo: Battle history, ratings, XP, awards, PW changes, debriefing
```

The target architecture must not pass unvalidated strings directly from the game into domain
mutations. The host adapter parses external data into typed infrastructure records; application
handlers then authorize and coordinate the corresponding domain operation.

Recommended target concepts:

```text
Zk.Infrastructure/SpringEngine/
├── SpringProcessHost
├── SpringStartScriptWriter
├── SpringUdpListener
├── SpringEventParser
├── SpringArtifactCollector
└── GameEventParsers/
    ├── AwardEventParser
    ├── PlanetWarsEventParser
    ├── ReadyEventParser
    └── StatisticsEventParser
```

The names are illustrative. The required properties are bounded input, explicit parsing, managed
lifecycle, cancellation, and isolation from the domain—not these exact class names.

---

## 3. Server-to-Game Inputs

### 3.1 Start-script ownership

Neo is responsible for producing the authoritative Spring start model containing:

- Engine version, game archive/version, map, host address, and ports.
- Player and bot names, teams, ally teams, spectator state, colors, and start positions.
- Per-player script passwords and any engine-required authentication material.
- Game modoptions and mapoptions selected through the battle state.
- Neo-generated modoptions for commanders, PlanetWars, host integration, and current date.
- Per-player custom keys for display, moderation, social, balance, commander, and PlanetWars data.

Do not build this script by concatenating untrusted values without escaping. Start-script values,
Lua-table values, usernames, room titles, bot names, and option keys/values each need format-aware
validation and size limits.

### 3.2 Ordinary game and map options

The game package's root `ModOptions.lua` is the primary schema for ordinary Zero-K game options.
The reviewed checkout declares options covering, among other areas:

- Spectator/lobby chat visibility and commshare behavior.
- Start boxes, resources, speed, unit limits, and team income multipliers.
- Rating validity (`noelo`) and automatic handicap.
- Terraform, pathfinding, damage/health/economy multipliers, and unit restrictions.
- Chicken, zombie, campaign, experimental, and custom game modes.
- Encoded unit/definition modifications such as `tweakunits`, `tweakdefs`, and `extraunits`.

Mapoptions are supplied by the selected map package and are therefore versioned external input too.
Neo should preserve supported unknown options rather than hard-coding a list that silently discards
new keys. It should still enforce:

- Who may change options.
- Key/value length, collection count, and complete start-script size limits.
- Options forbidden by a queue, tournament, ranked mode, or autohost policy.
- Canonical ranked-game defaults and a recorded snapshot of the options actually launched.

Options capable of changing definitions or enabling cheats are powerful executable game inputs.
Their authorization must be at least as strict as the legacy host/founder/vote rules.

### 3.3 Neo-generated general modoptions

Legacy `StartSetup.GetDedicatedServerStartSetup` adds these integration values:

| Key as written by legacy | Meaning in the game package | Compatibility status |
|---|---|---|
| `commanderTypes` | Base64-encoded custom-key/Lua table describing all available player commander profiles | Actively read by modular commander generation |
| `serverType` | General server identifier; legacy value is `ZKLS` | Written by legacy; no reader found in reviewed game checkout |
| `cheatCommandPrefix` | Prefix used by the cheat UI to route engine cheat commands through `!hostsay /` | Actively read; security-sensitive |
| `sendSpringieData` | Signals that a dedicated host is listening for `SPRINGIE:` messages | Actively read by game UI |
| `date_day` | UTC day supplied because synced Lua cannot use `os.date` | Written by legacy; direct reader not found in reviewed checkout |
| `date_month` | UTC month | Same |
| `date_year` | UTC year | Same |

Spring presents modoption keys to Lua in lower case in the reviewed execution paths. Neo should
generate the established keys, but compatibility tests should assert what the chosen engine
version exposes rather than relying on case assumptions.

### 3.4 PlanetWars modoptions

PlanetWars games receive a server-calculated snapshot:

| Key family | Meaning / consumer |
|---|---|
| `attackingFaction`, `attackingFactionName`, `attackingFactionColor` | Attacker identity used by PW UI and start-box naming |
| `defendingFaction`, `defendingFactionName`, `defendingFactionColor` | Defender identity; neutral legacy fallback is `Mercenary`, `Local militia`, `#CCCCCC` |
| `planet` | Planet display name and feature switch for PW UI/game logic |
| `pw_galaxyTurn` | Galaxy turn snapshot; legacy writes it, but no reader was found in the reviewed checkout |
| `pw_baseIP` | Base influence contribution |
| `pw_dropshipIP` | Attacker dropship influence bonus |
| `pw_defenseIP` | Planetary defense influence reduction |
| `pw_attackerIP` | Attacker's influence before the battle |
| `pw_maxIP` | Maximum influence; legacy writes it, but no reader was found in the reviewed checkout |
| `pw_neededIP` | Influence required to conquer the planet |
| `pw_attackerWinLoseCC` | Multiplier shown for attacker win with destroyed command centre |
| `pw_defenderWinKillCC` | Multiplier shown for defender win with destroyed attacker command centre |
| `planetwarsStructures` | Base64-encoded Lua table defining structure units, owner, state, display name, and destruction/evacuation rules |

Numeric values were serialized with invariant culture in the legacy server. Neo must preserve that
rule: the game expects decimal strings with `.` regardless of the host machine's locale.

The game package reads `planetwarsStructures` during unit-definition generation and again in the
synced PW gadget. Invalid encoding can prevent game loading, not merely hide a UI element.

### 3.5 Player custom keys

Legacy StartSetup writes player parameters into the Spring start script. Spring exposes these as
lower-case `customKeys` to Lua in the reviewed game paths.

| Legacy key | Purpose / known game use |
|---|---|
| `LobbyID` | Legacy numeric account identifier; used by the context-menu/player lookup UI |
| `CountryCode` | Country/flag code, using `XX` when hidden/unknown |
| `muted` | Suppresses messages from punished users |
| `faction` | Faction icon, PW team identity, and presentation |
| `clan`, `clanfull` | Clan icon/name and clan-aware UI/start behavior |
| `level` | Display/progression information |
| `elo` | Balance, lag-monitor, player-list, and auto-handicap input |
| `elo_order` | Legacy ordinal snapshot; no reader found in reviewed checkout |
| `icon` | Lobby rank icon key |
| `avatar` | In-game chat avatar |
| `badges` | Comma-separated badge identifiers |
| `admin` | Moderator/admin presentation and behavior |
| `room_boss` | Marks the room founder; reader exists in game package |
| `PartyID` | Legacy party grouping; no reader found in reviewed checkout |
| `can_spec_chat` | Enforces spectator-chat punishment in game UI |
| `ignored` | Comma-separated ignored usernames used by chat filtering |
| `friends` | Comma-separated friends; limited direct use found |
| `pwRank` | Determines PW structure/rank behavior |
| `canAttackPwStructures` | Legacy authorization hint; current gadget contains disabled/commented checking |
| `pwInstructions` | Base64 UTF-8 instructions; no direct reader found in reviewed checkout |
| `extracomm` | Grants extra commanders to compensate uneven teams |
| `jokecomm` | Marks commander-ban fallback; no direct reader found in reviewed checkout |
| `commanders` | Base64 list of commander profile identifiers assigned to the player |

Absence of a reader in one checkout does not prove a key is safe to remove. Replays and older/newer
game versions may consume it. Removal requires a version-support decision and captured tests.

These values are launch snapshots. They are not domain entities and should not be used as the
authoritative source for account or punishment state after a game.

---

## 4. Game-to-Host `SPRINGIE:` Events

### 4.1 Transport path

The game emits private chat to engine player number `255` using:

```text
wbynum 255 SPRINGIE:<payload>
```

The dedicated host receives a Spring `PLAYER_CHAT` UDP event, requires the `SPRINGIE:` prefix,
removes the nine-character prefix, and records reports by exact remaining text and reporting
player number.

For most messages, the legacy host only accepts the payload when the number of distinct reporters
is **exactly** `playerCount / 2 + 1`. This is an attempt to corroborate synchronized game output.
`READY:<name>` updates readiness before that majority gate; `FORCE` is acted upon after it. Neo
should preserve the intended corroboration but replace the fragile string/count implementation
with explicit event schemas and tests.

Never trust the `SPRINGIE:` prefix by itself. Validate sender, phase, event type, token count, value
range, maximum size, uniqueness, and whether the event is valid for the launched game mode.

### 4.2 Observed event inventory

The reviewed game checkout contains these **12 payload families**:

| Payload after `SPRINGIE:` | Producer | Intended/observed host behavior |
|---|---|---|
| `READY:<playerName>` | `init_auto_ready.lua` | Marks a named participant ready during pregame synchronization |
| `FORCE` | `init_auto_ready.lua` | Tells the dedicated host to force start after synchronized readiness delay |
| `noElo` | `game_over.lua` | Reports that the game should not affect rating, notably for FFA/no-Elo conditions; legacy result validity primarily also checks launch modoptions |
| `stats,dmg,<attackerUnit>,<victimUnit>,<damage>,<count>` | `mod_stats.lua` | Per-unit damage statistics; main lobby result handler does not consume it directly |
| `stats,plist...` | `LuaUI/cawidgets.lua` | Player-list/statistics payload; main lobby result handler does not consume it directly |
| `score,ID: <base64>` | `unit_spawner.lua` | Chicken/mission-style score containing encoded frame/score data |
| `award,<playerName> <awardType> <description>` | `awards.lua` | Creates stored battle awards after protected award types are rejected |
| `autoHandicapValue,<number>` | `unit_econ_mult.lua` | Reports the applied automatic handicap multiplier |
| `facplop,<unitName>,<teamId>,<side>,<accountName>,END_PLOP` | `start_unit_setup.lua` | Reports the factory-plop choice/statistic |
| `structurekilled,<unitName>` | `unit_planetwars.lua` | Removes/destroys the corresponding PW structure once per unique unit name |
| `pwEvacuate <unitName> [<unitName>...]` | `unit_planetwars.lua` | Reports one or more structure unit types selected for evacuation |
| `hqkilled,<allyTeamId>` | `unit_planetwars.lua` | Reports destruction of attacker (`0`) or defender (`1`) command centre |

The server should retain unknown, bounded events in diagnostics when safe, but must not mutate
state for unregistered event families.

### 4.3 Exact delimiter corrections

The game checkout confirms delimiter details that older planning notes had blurred:

- Awards begin with `award,`, not `award `.
- PlanetWars destruction begins with `structurekilled,`.
- PlanetWars evacuation uses `pwEvacuate ` followed by space-separated unit names.
- Headquarters destruction uses `hqkilled,0` or `hqkilled,1`.
- Host-generated chat records begin with `CHATLOG:`, not `CHATLOG `.

For awards, legacy `Substring(6)` removes the six characters `award,`, after which the remaining
text is split into at most three space-separated fields. That makes usernames containing spaces
impossible and preserves spaces in the award description.

### 4.4 Host-generated chat logs

`CHATLOG:` entries are not emitted by Lua. The dedicated host creates them from Spring chat events:

```text
CHATLOG:<playerName> <scope> <chat text>
```

`<scope>` is one of `<PUBLIC>`, `<ALLY>`, `<SPEC>`, or `<PRIV>`. The legacy result handler stores
the entire scope-plus-text portion as the game-chat history text.

Neo must define retention, moderation access, privacy, and maximum message size before persisting
chat. Raw control codes and malformed UTF-8 must not reach logs, Sentry, or web rendering unsafely.

### 4.5 Legacy result-collection hazards

Do not reproduce these implementation hazards merely for internal similarity:

- Corroboration is based on exact untyped strings, so formatting differences create separate votes.
- The equality threshold check is subtle and tied to distinct player IDs.
- `READY:<name>` changes readiness before majority corroboration.
- The no-award process-exit fallback can replace the entire `OutputExtras` list with majority-voted
  private messages, potentially losing independently collected extras.
- Several event families are collected but have no consumer in the main lobby result handler.
- Legacy parsers index split arrays without consistently validating token counts.

Preserve externally relevant outcomes while replacing these with typed parsing, explicit event
ownership, bounded collections, and failure diagnostics.

---

## 5. Dynamic Join and Host-to-Game Commands

The dedicated host also sends runtime commands to Spring:

| Command shape | Purpose |
|---|---|
| `/adduser <name> <scriptPassword>` | Authorizes a mid-game joining/rejoining user |
| `SPRINGIE:User <pipe-separated-user-data>` | Supplies UI metadata for a dynamically added user |
| Arbitrary host text through the Talker command path | Chat, `/cheat`, force/start, and game administration |

The legacy dynamic user metadata order is:

```text
Name|Avatar|Icon|Badges|IsAdmin|Clan|Faction|Country
```

This format has no escaping and is unsafe if a value contains `|`. Neo should verify what supported
engine/game versions require, constrain values, and preferably introduce a versioned encoding only
when old clients/game packages can continue to understand it.

Script passwords are secrets. Do not log them, put them in Sentry breadcrumbs, return them from
website APIs, or retain them after the battle/session no longer needs them.

---

## 6. Artifacts and Result Finalization

After Spring exits, Neo must coordinate:

1. Stop accepting runtime events for that process instance.
2. Record exit code, crash/killed distinction, engine game ID, timing, participants, winners, and
   validated extras.
3. Locate and store/upload the replay and corresponding infolog using bounded, safe paths.
4. Persist the battle and participant result atomically where practical.
5. Apply ratings, XP, awards, campaign/PW state, and other side effects idempotently.
6. Publish debriefing and real-time website updates only after authoritative state commits.
7. Clean up the generated script and process resources even on cancellation or crash.

Result processing needs an idempotency key, likely the engine game ID plus a Neo battle/run ID.
Process-exit callbacks, retries, and host restarts must not award XP or apply PlanetWars destruction
twice.

---

## 7. Compatibility and Test Requirements

### 7.1 Golden start-script tests

Maintain representative fixtures for:

- Ordinary team game.
- Matchmaking game with competitive options.
- Passworded custom room.
- Spectators and a mid-game rejoin.
- Bots/chicken game.
- Uneven teams receiving `extracomm`.
- Custom commanders and commander-banned fallback.
- PlanetWars battle with owned, unowned, active, inactive, destructible, and evacuable structures.

Parse generated scripts with a real parser or supported engine where possible; string snapshots
alone can miss quoting and case behavior.

### 7.2 Event parser tests

For every event family, test:

- Valid minimum and maximum payloads.
- Truncated/missing tokens.
- Invalid numeric formats, overflow, NaN, and locale-specific decimals.
- Duplicate reports and conflicting reports.
- Spoofed sender/name/team/unit combinations.
- Wrong battle phase or game mode.
- Oversized text and collection exhaustion.
- Cancellation and events arriving during process shutdown.

### 7.3 Cross-version testing

Record the game archive/version and engine version for each compatibility fixture. Before changing
or removing a modoption, custom key, or event parser, test the oldest and newest supported game
versions. A current-source search is evidence for the reviewed commit only.

### 7.4 Operational telemetry

Collect bounded metrics for:

- Process launch duration, startup failure, crash, and forced termination.
- UDP event parse failures and unknown event families.
- Corroboration conflicts/timeouts.
- Result-finalization retries and idempotent duplicates.
- Replay/infolog upload success and latency.
- Game/engine version distribution.

Telemetry must exclude script passwords, Steam/authentication secrets, private chat, raw IP
addresses, and full generated start scripts.

---

## 8. Migration Checklist

- [ ] Define a typed application battle-start model independent of Spring syntax.
- [ ] Implement and fuzz a bounded start-script writer.
- [ ] Inventory every player custom key against supported game versions.
- [ ] Snapshot game and map option schemas per supported archive/version.
- [ ] Implement the 12 known `SPRINGIE:` event parsers.
- [ ] Decide and document a replacement for legacy majority corroboration.
- [ ] Add process, UDP, and result-finalization integration tests.
- [ ] Add replay/infolog storage abstractions and retention policies.
- [ ] Make result application idempotent.
- [ ] Add PlanetWars and award end-to-end fixtures.
- [ ] Verify dynamic join/user metadata behavior with the supported engine.
- [ ] Re-audit this document whenever the supported Zero-K game or Spring engine baseline changes.
