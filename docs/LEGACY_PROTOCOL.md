# Legacy Protocol and Server Behavior Reference

> **Neo reset notice (2026-08-15):** Historical research only. Neo no longer assumes backward
> compatibility. Statements below using “must,” “required,” or “preserve” describe the earlier
> migration plan and do not bind Neo unless a current milestone or accepted ADR explicitly adopts
> them. Do not implement this inventory wholesale.
>
> **Status:** Historical legacy reference; source-verified in part, not a Neo specification.
>
> **Primary legacy sources:** `Zero-K-Infrastructure/Shared/LobbyClient/Protocol`,
> `Zero-K-Infrastructure/Shared/PlasmaShared/IContentService`,
> `Zero-K-Infrastructure/ZkLobbyServer`, and relevant `Zero-K.info` controllers.
>
> **Possible future use:** Narrow behavior discovery, edge cases, and compatibility research for a
> specifically approved Neo slice.

This document describes the network protocols, serialization constraints, HTTP endpoints,
state machines, process boundaries, and externally observable behavior that the .NET 10
rewrite must preserve. It exists to protect client and website compatibility while allowing
the implementation behind those boundaries to be replaced completely.

The checked-in legacy source is the final authority whenever this document, a historical AI
handoff, or an implementation assumption disagrees with it. Every normative claim should
eventually be backed by a golden serialization test, captured legacy traffic, an integration
test, or a direct source citation. Examples in this document illustrate shape; they are not a
substitute for compatibility tests.

Related documents:

- [`../PLANNING.md`](../PLANNING.md) — mission, architecture, constraints, and roadmap.
- [`MIGRATION_MATRIX.md`](MIGRATION_MATRIX.md) — current implementation status and legacy-to-target mapping.
- [`GAME_ENGINE_CONTRACT.md`](GAME_ENGINE_CONTRACT.md) — Spring start data, game modoptions,
  player custom keys, and game-to-host event formats.

---

## How to Read This Reference

The rewrite has three different representations that must remain separate:

1. **Wire contracts** preserve exact legacy packet names, property names, enum values, null
   handling, and framing. They contain no business logic.
2. **Application requests and results** express server use cases independently of the wire.
3. **Domain objects** enforce invariants and represent business state independently of both
   transport and persistence.

A TCP DTO named `User` is therefore not the domain `Account`, and neither should be an EF Core
row model. Mapping among these representations belongs at explicit boundaries.

### Confidence Labels

When this reference is expanded, claims should use one of these labels where uncertainty
matters:

- **Verified:** confirmed directly in legacy source and preferably covered by a test.
- **Observed:** seen in source, but surrounding behavior or production usage still needs validation.
- **Inferred:** reasonable interpretation that requires confirmation.
- **Target decision:** new behavior or architecture; not a statement about the legacy server.

---

## 1. TCP Lobby Protocol Contract

### Serialization Frame & Delimiters
The TCP Lobby protocol uses a line-delimited message format over raw sockets:
```
<CommandClassName> <JsonSerializedPayload>\n
```
* **Type Resolution**: The line is split *exactly once* at the first space character:
  * **Token 1**: `CommandClassName` (`string`) – identifies the packet schema.
  * **Token 2**: `JsonSerializedPayload` (`string`) – standard JSON string.
* **JsonSerializer Settings**:
  * **Null/Optional Fields**: Configured with `NullValueHandling.Ignore`. Any nullable properties (`?` or reference types) carrying a value of `null` **must be entirely omitted** from the serialized JSON string to reduce bandwidth.
  * **Formatting**: Omit indentations and white spaces (`Formatting.None`).
  * **Enums**: Always serialized as primitive **integers** (standard numeric representations) on the wire. No string enum representation is allowed.

#### Serializer Compatibility Hazards

The legacy serializer is Newtonsoft.Json using opt-out member serialization. A replacement using
`System.Text.Json` is not automatically equivalent.

- Several wire types use **public fields**, not properties. Examples include `UserReport`,
  `GetCustomGameMode`, `CustomGameModeResponse`, and parts of `BattlePollOutcome`. Newtonsoft.Json
  serializes these fields; default `System.Text.Json` does not unless configured or attributed.
- Public computed getters are serialized unless ignored. `User` therefore includes `IsAway`,
  `IsInBattleRoom`, and `IsInGame`; `MatchMakerStatus` includes `MatchMakerEnabled`.
- Members marked `[JsonIgnore]` such as IP address, internal party ID, sync version, and raw rating
  must never appear on the wire.
- Dictionary key casing and insertion order should not be assumed semantic, but golden output tests
  should use deterministic construction to make regressions readable.
- Date/time format and `DateTimeKind` must be captured with fixtures; examples use ISO-8601 UTC but
  the legacy serializer's exact handling of local/unspecified values must be characterized.
- Duplicate type tokens, generic type-name stripping, constructor behavior for `{}`, and unknown
  members need compatibility tests before replacing Newtonsoft.Json.

#### Encoding, reading, and throttling

**Verified:** The legacy transport uses UTF-8 without a byte-order mark and `StreamReader.ReadLineAsync`.
The newline terminator is not passed to message deserialization. The authenticated connection
throttles based on received character length against a legacy rate of 2000 units/second by delaying
processing. Separately, chat text is truncated to a legacy maximum of 2000 characters.

The legacy transport does not establish an adequate maximum frame size before `ReadLineAsync`
allocates the line. The rewrite must introduce a bounded frame reader. That is a security hardening
change, not a client-visible protocol change; the chosen maximum must safely accommodate every
known legitimate payload and be tested with real captures.

### Complete Attributed Wire-Message Inventory

**Verified:** The legacy protocol assembly registers 73 classes carrying `MessageAttribute` across
`Messages.cs`, `MatchMakerMessages.cs`, and `PartyMessages.cs`. The table below is the complete
registration inventory as of the reviewed legacy checkout. Nested payload types such as `Topic`,
`BattleHeader`, `FriendEntry`, and poll options do not carry `MessageAttribute` and are not counted
as top-level frames.

Direction abbreviations:

- **C→S:** accepted or intended from client to server.
- **S→C:** sent from server to client.
- **Both:** registered for both directions. Registration does not prove the legacy server actually
  implements both directions; exceptions are called out below.

#### Connection, discovery, and authentication

| Message | Direction | Server responsibility / normal follow-up |
|---|---|---|
| `Welcome` | S→C | Sent immediately after connect with defaults, counts, challenge, public key, blacklist, and factions. |
| `NewsList` | S→C | Sends current lobby news after login and when refreshed. |
| `LadderList` | S→C | Sends top-player summary after login and when ratings update. |
| `ForumList` | S→C | Sends account-aware recent forum summary after login and when invalidated. |
| `DefaultEngineChanged` | S→C | Broadcasts a new suggested engine. |
| `DefaultGameChanged` | S→C | Broadcasts a new suggested game version. |
| `Login` | C→S | Validates capacity, throttling/bans, password/Steam/RSA proof, fingerprints and DLC; returns `LoginResponse` and initial state. |
| `Register` | C→S | Validates identity, credentials, Steam state, blocks, and uniqueness; returns `RegisterResponse`; some already-registered cases flow into login. |
| `RegisterResponse` | S→C | Exact numeric registration result and optional ban reason. |
| `LoginResponse` | S→C | Exact numeric login result, account name, optional ban reason, and success session token. |

#### Channels, presence, and chat

| Message | Direction | Server responsibility / normal follow-up |
|---|---|---|
| `ChannelHeader` | S→C | Registered top-level schema for channel snapshot; normally appears within `JoinChannelResponse` in reviewed code. |
| `ChangeTopic` | Both | Broadcast shape exists; no `ConnectedUser.Process(ChangeTopic)` handler was found, so client-origin behavior must be confirmed before implementation. |
| `JoinChannel` | C→S | Authorizes/creates membership; returns `JoinChannelResponse` and broadcasts `ChannelUserAdded`. |
| `LeaveChannel` | C→S | Removes membership and broadcasts `ChannelUserRemoved`. |
| `ChannelUserAdded` | S→C | Incremental membership notification. |
| `ChannelUserRemoved` | S→C | Incremental membership notification. |
| `JoinChannelResponse` | S→C | Success/failure plus snapshot/reason. |
| `User` | Both | Server presence/profile snapshot and incremental update. Although registered as Both, no inbound server handler was found; treat C→S use as unverified. |
| `UserDisconnected` | S→C | Removes a visible user and supplies a reason. |
| `Say` | Both | Routes channel, battle, user, game, private, and modal messages; also carries relay source and ring/emote state. |

#### Battles and moderation

| Message | Direction | Server responsibility / normal follow-up |
|---|---|---|
| `OpenBattle` | C→S | Validates a new room, assigns identity/state, and broadcasts `BattleAdded`. |
| `BattleAdded` | S→C | Announces a battle snapshot. |
| `BattleUpdate` | Both | Client founder updates permitted fields; server broadcasts authoritative partial/full header updates. |
| `BattleRemoved` | S→C | Announces battle closure. |
| `JoinBattleSuccess` | S→C | Sends authoritative players, bots, mod options, and map options after admission. |
| `JoinBattle` | C→S | Validates room/password/kick/capacity and joins the user. |
| `LeaveBattle` | C→S | Leaves the specified/current room; user and battle state are republished. |
| `UpdateUserBattleStatus` | Both | Client updates its permitted status; server validates and broadcasts authoritative status. |
| `UpdateBotStatus` | Both | Founder/authorized user adds or changes bot state; server broadcasts. |
| `RemoveBot` | Both | Removes a bot and broadcasts removal. |
| `ChangeUserStatus` | C→S | Updates AFK/in-game presence and may trigger battle/session transitions. |
| `SetModOptions` | Both | Authorized battle option update and broadcast. |
| `SetMapOptions` | Both | Authorized map option update and broadcast. |
| `KickFromBattle` | C→S | Permission-checks and removes a battle member with a reason. |
| `KickFromServer` | C→S | Administrator action that closes target connections. |
| `KickFromChannel` | C→S | Permission-checks and removes a channel member. |
| `ForceJoinChannel` | C→S | Permission-checks and asks/adds another user to a channel. |
| `ForceJoinBattle` | C→S | Permission-checks and transfers another user to a battle. |
| `SiteToLobbyCommand` | S→C | Sends a website-originated command/link to the authenticated lobby client. |

#### Matchmaking and parties

| Message | Direction | Server responsibility / normal follow-up |
|---|---|---|
| `MatchMakerSetup` | S→C | Provides public queue names, descriptions, maps, game, and party-size limits. |
| `MatchMakerQueueRequest` | C→S | Joins, changes, or leaves requested queues after eligibility checks. |
| `MatchMakerStatus` | S→C | Publishes queue membership/counts, rating width, penalties, and population. |
| `AreYouReady` | S→C | Starts a timed readiness challenge for a proposed match. |
| `AreYouReadyUpdate` | S→C | Publishes readiness progress and likely match size. |
| `AreYouReadyResult` | S→C | Reports whether a battle is starting and whether decline/timeout caused a ban. |
| `AreYouReadyResponse` | C→S | Records acceptance/decline for the active proposal. |
| `InviteToParty` | C→S | Creates/sends a party invitation subject to membership/queue rules. |
| `LeaveParty` | C→S | Leaves/disbands party state identified by legacy party ID. |
| `PartyInviteResponse` | C→S | Accepts or declines the identified invitation. |
| `OnPartyInvite` | S→C | Sends party ID, current names, and timeout. |
| `OnPartyStatus` | S→C | Sends authoritative membership snapshot. |

#### PlanetWars, game connection, and account social state

| Message | Direction | Server responsibility / normal follow-up |
|---|---|---|
| `PwMatchCommand` | S→C | Presents attack/defense phase options and candidate strength information. |
| `PwJoinPlanet` | C→S | Registers attack/defense commitment for `(PlanetID, AttackerFaction)`. |
| `PwCancel` | C→S | Cancels the current cycle commitment. |
| `PwRequestJoinPlanet` | S→C | Prompts or directs the client toward a PlanetWars slot. |
| `PwJoinPlanetSuccess` | S→C | Confirms the selected PlanetWars slot. |
| `PwAttackingPlanet` | S→C | Identifies the account's active attack commitment. |
| `JoinFactionRequest` | C→S | Requests faction membership and republishes affected account/PW state. |
| `PwStatus` | S→C | Publishes current/next mode, timing, eligibility, phases, and charge cap. |
| `PwAttackCharges` | S→C | Publishes current charges and next recharge time. |
| `SetAccountRelation` | C→S | Adds/updates/removes friend/ignore relation and refreshes affected social state. |
| `ConnectSpring` | S→C | Supplies exact engine/game/map/address/password needed to launch/join Spring. |
| `RejoinOption` | S→C | Offers reconnection to a running battle. |
| `RequestConnectSpring` | C→S | Requests connection/reconnection details for a battle. |
| `FriendList` | S→C | Sends current friend entries. |
| `IgnoreList` | S→C | Sends ignored account names. |

#### Results, profiles, polls, and utility requests

| Message | Direction | Server responsibility / normal follow-up |
|---|---|---|
| `BattleDebriefing` | S→C | Sends result, awards, rating/XP/rank changes, channel, and website URL. |
| `UserProfile` | S→C | Sends detailed profile/progression/economy summary. |
| `BattlePoll` | S→C | Sends active poll snapshot or the no-poll state. |
| `BattlePollOutcome` | S→C | Sends winning option, outcome text, and poll classification. |
| `UserReport` | C→S | Creates a moderation report after validating reporter/target/text. |
| `GetCustomGameMode` | C→S | Looks up a custom mode by short name. |
| `CustomGameModeResponse` | S→C | Returns short name, display name, and mode JSON. |

### Message Dispatch Requirements for the Rewrite

The target dispatcher must validate all of the following before invoking application behavior:

1. The type token is registered.
2. The message is allowed in the inbound client direction.
3. The connection is in the correct pre-authenticated or authenticated state.
4. The frame and relevant collection/string fields are within configured limits.
5. Deserialization succeeds without permitting arbitrary type metadata.
6. A handler exists for the message in this server version.

Registration metadata must not be treated as proof that a handler exists. `User` and `ChangeTopic`
are examples where legacy direction metadata is broader than the reviewed server dispatch surface.

### Typical Message Exchanges

These sequences describe observed logical order. Concurrent broadcasts and fire-and-forget legacy
calls can interleave in production, so only ordering that clients rely on should become a strict
target guarantee.

#### Successful login and initial synchronization

1. Server sends `Welcome` on connection.
2. Client sends `Login`.
3. Server sends the authenticated account's own `User` snapshot first.
4. Server attaches/replaces the account session and closes older transports for the same username.
5. Server sends successful `LoginResponse` with a website session token.
6. Server sends `BattleAdded` for existing battles.
7. Server exchanges visible `User` snapshots between the new session and existing users.
8. Server replays missed private messages.
9. Server joins default/persisted channels, producing `JoinChannelResponse`, missed channel
   messages, and `ChannelUserAdded` broadcasts.
10. Server offers/re-establishes eligible running-game reconnections with `RejoinOption` and battle
    join state.
11. Server sends `FriendList` and `IgnoreList`.
12. Matchmaking and PlanetWars login hooks send setup/status/charge/phase messages as applicable.
13. Server sends `NewsList`, `LadderList`, account-aware `ForumList`, and `UserProfile`.

Failure instead sends `LoginResponse`; the legacy server flushes and closes after a banned result.
Other failure codes may leave the connection available for another login attempt. This must be
verified per code before finalizing target connection policy.

#### Join channel

1. Client sends `JoinChannel`.
2. Server checks authentication, permission, and password.
3. On failure, server sends `JoinChannelResponse` with `Success=false`, channel name, and reason.
4. On success, server synchronizes necessary visible users, then sends `JoinChannelResponse` with a
   `ChannelHeader` snapshot.
5. Server replays permitted missed messages.
6. Server broadcasts `ChannelUserAdded` to members allowed to see the joining user.

#### Open or join battle

- `OpenBattle` validates account restrictions and header values, creates the room, broadcasts
  `BattleAdded`, then internally follows the `JoinBattle` path for the founder.
- `JoinBattle` validates room existence, password, capacity, kicks, and room policy before sending
  `JoinBattleSuccess` and broadcasting user/battle updates.
- Subsequent bot, option, header, and player-status mutations are permission checked and broadcast
  as their corresponding message type.
- Leaving or disconnecting removes owned bots, updates counts/presence, and may close the battle,
  producing `BattleRemoved`.

#### Matchmaking readiness

1. Client sends `MatchMakerQueueRequest`.
2. Server publishes `MatchMakerStatus` as queue state changes.
3. Server sends `AreYouReady` for a proposal and may send `AreYouReadyUpdate` progress.
4. Client sends `AreYouReadyResponse`.
5. Server sends `AreYouReadyResult`.
6. If starting, the server creates/hosts a battle and ultimately sends `ConnectSpring`; otherwise it
   returns/removes/penalizes entries according to queue and quick-play rules.

---

### Error and Failure Contract

**Observed:** Many command and permission failures are communicated with `Say` directed to the
user's pop-up window. Some commands instead reply into battle/chat context, some authentication
paths use `LoginResponse`/`RegisterResponse`, and unexpected legacy dispatch exceptions may expose
an exception-derived message. The rewrite must inventory failures per handler and must not leak
stack traces or sensitive exception data merely to reproduce unsafe diagnostics.

The common modal layout is:
```
Say {"Place":5,"Target":"<ReceiverName>","User":"<ReceiverName>","Text":"<FailureReasonString>"}
```
* **`Place = 5`** corresponds to `SayPlace.MessageBox`, which triggers a pop-up modal error on the target client.
* **`Target`** and **`User`** must match the player's authenticated username (`string`).

#### Auth/Registration Failure Lookups (`ResultCode` Enums)
Any auth or registration response utilizes exact integer mappings for its `ResultCode` values:

##### `LoginResponse.ResultCode` Enum
| Code (Int) | Enum Member Name | Description / Message String |
| :--- | :--- | :--- |
| `0` | `Ok` | Login successful |
| `2` | `InvalidName` | "invalid name" |
| `3` | `InvalidPassword` | "invalid password" |
| `4` | `Banned` | "banned" |
| `5` | `InvalidSteamToken` | "invalid steam token, are you in offline mode?" |
| `6` | `BannedTooManyConnectionAttempts` | "banned, too many connection attempts" |
| `7` | `SteamNotLinkedAndLoginMissing` | "your steam account is not linked yet, send ZK login or register" |
| `8` | `SteamLinkedToDifferentAccount` | "your steam account is already linked to a different account" |
| `9` | `ServerFull` | "sorry, the server is full, please retry later" |
| `10` | `InvalidRsaSignature` | "invalid RSA signature" |
| `11` | `RsaSignatureCouldNotBeVerified` | "RSA signature could not be verified (pub key not known)" |

##### `RegisterResponse.ResultCode` Enum
| Code (Int) | Enum Member Name | Description / Message String |
| :--- | :--- | :--- |
| `0` | `Ok` | Registration successful |
| `1` | `AlreadyConnected` | "already connected" |
| `2` | `NameAlreadyTaken` | "name already exists" |
| `3` | `InvalidPassword` | "invalid password" |
| `4` | `Banned` | "banned" |
| `5` | `NameHasInvalidCharacters` | "invalid name characters" |
| `6` | `InvalidSteamToken` | "invalid steam token, are you in offline mode?" |
| `7` | `SteamAlreadyRegistered` | "steam already registered" |
| `8` | `MissingBothPasswordAndToken` | "missing both password and token" |
| `9` | `BannedTooManyAttempts` | "banned too many connection attempts" |
| `10` | `AlreadyRegisteredWithThisSteamToken` | "already linked steam, connecting" |
| `11` | `AlreadyRegisteredWithThisPassword` | "already registered, use login using password" |

---

### Custom Delimiters and String Tokenization (Non-JSON Packages)
Some legacy packages and external subprocess events bypass standard JSON and use primitive splitting:

#### 1. Chat Commands
* **Delimiter**: Space-split.
* **Logic**: When the battle processor receives a non-emote chat message whose text begins with `!`
  and contains at least one character after it, the server parses it:
  * String: `!map Desert Valley` -> Prefix `!` removed -> Split at the first space into:
    * `parts[0]` = Command Name (`"map"`)
    * `parts[1]` = Arguments (`"Desert Valley"`)
* The command name is lower-cased; the unsplit remainder is passed to the command as its argument.
* No `$` prefix is accepted by the reviewed `ServerBattle.CheckSayForCommand` implementation. Earlier
  planning notes that mentioned `$` were inaccurate and must not be implemented without new source evidence.
* An unknown command returns `false` from the command processor. A known but unauthorized command causes a
  private battle response containing the denial reason.

The legacy server also listens for two administrator-only commands in ordinary `Say` traffic:

| Command | Preconditions | Effect |
| :--- | :--- | :--- |
| `!announce <text>` | Sender is a connected administrator | Broadcasts a ringing `SayPlace.MessageBox` announcement. |
| `!topic <text>` | Sender is a connected administrator; `Say.Place` is `Channel`; target channel is non-empty | Changes the target channel topic. |

These two commands are processed by `ServerTextCommands`, not by the battle command registry.

##### Battle command authorization model

The battle command registry contains **50 concrete commands**. Authorization is not a simple role check: a
command can run directly, start a vote, or be denied according to its `AccessType`, whether a game is running,
whether the room is an autohost, and the caller's state.

| `AccessType` | Legacy meaning |
| :--- | :--- |
| `NoCheck` | Anyone may run it directly at any time. |
| `Anywhere` | Administrator or room founder runs directly; an eligible player normally starts a vote. |
| `Ingame` | Same direct/vote distinction, but only while the game is running. |
| `NotIngame` | Same direct/vote distinction, but only while the game is not running. |
| `IngameVote` | Only while the game is running and always through a vote, including for elevated users. |
| `Admin` | Connected administrators only; runs directly. |
| `NotIngameNotAutohost` | `NotIngame`, but unavailable to non-administrators on autohosts. |
| `IngameNotAutohost` | `Ingame`, but unavailable to non-administrators on autohosts. |
| `AdminOrRoomFounder` | Administrator or room founder only; runs directly. |

For vote-capable commands, spectators, AFK users, and users with `BanVotes` are ineligible. If there is only
one non-spectating player, an otherwise vote-level permission is promoted to direct execution. Some commands
override the default checks or vote margin, so the command implementation remains authoritative.

##### Complete battle command inventory

| Shortcut | Access | Purpose / accepted input |
| :--- | :--- | :--- |
| `autohost` | `Admin` | Converts the host to an autohost or assigns a founder. |
| `balance` | `NotIngame` | Balances players into teams; optionally accepts a team count. |
| `cheats` | `IngameNotAutohost` | Enables or disables in-game cheats. |
| `endvote` | `Anywhere` | Ends the current poll; includes command-specific permission behavior. |
| `engine` | `NotIngameNotAutohost` | Selects a game engine using filter text. |
| `exit` | `Ingame` | Exits/aborts the running game. |
| `flip` | `NoCheck` | Flips a coin. |
| `force` | `Ingame` | Forces game start, skipping the wait for players. |
| `forcegame` | `NotIngameNotAutohost` | Selects a Rapid-accessible third-party game by exact name. |
| `game` | `NotIngameNotAutohost` | Selects the game version using filter text. |
| `help` | `NoCheck` | Lists commands grouped by access level. |
| `hostsay` | `AdminOrRoomFounder` | Sends text as the host, including engine commands such as `/nocost`. |
| `invitemm` | `Admin` | Changes the minimum player count for automatic matchmaking invitations after a battle. |
| `kick` | `Anywhere` | Kicks a matching player; includes command-specific permission behavior. |
| `listengines` | `NoCheck` | Lists game engines, optionally filtered. |
| `listgames` | `NoCheck` | Lists games, optionally filtered. |
| `listmapoptions` | `NoCheck` | Lists map options. |
| `listmaps` | `NoCheck` | Lists server maps, optionally filtered. |
| `listoptions` | `NoCheck` | Lists game options. |
| `map` | `NotIngame` | Selects a map using filter text. |
| `maxelo` | `NotIngameNotAutohost` | Sets the maximum Elo/skill limit. |
| `maxevenplayers` | `NotIngameNotAutohost` | Sets the player-count threshold at which even balance is enforced. |
| `maxlevel` | `NotIngameNotAutohost` | Sets the maximum player level. |
| `maxplayers` | `NotIngameNotAutohost` | Sets the room player limit. |
| `maxrank` | `NotIngameNotAutohost` | Sets the maximum player rank. |
| `minelo` | `NotIngameNotAutohost` | Sets the minimum Elo/skill limit. |
| `minlevel` | `NotIngameNotAutohost` | Sets the minimum player level. |
| `minmapsupportlevel` | `Admin` | Sets the autohost minimum map-support level from 0 through 3. |
| `minrank` | `NotIngameNotAutohost` | Sets the minimum player rank. |
| `n` | `NoCheck` | Votes no in the active poll. |
| `notify` | `NoCheck` | Requests a notification when the current game ends. |
| `password` | `NotIngameNotAutohost` | Sets the room password. |
| `poll` | `NoCheck` | Forces a poll for another eligible command. |
| `predict` | `NoCheck` | Reports predicted victory chances. |
| `resetmapoptions` | `NotIngameNotAutohost` | Restores default map options. |
| `resetoptions` | `NotIngameNotAutohost` | Restores default game options. |
| `resign` | `IngameVote` | Starts an in-game resignation vote; includes command-specific behavior. |
| `ring` | `NoCheck` | Rings all unready players or players matching supplied filters. |
| `roll` | `NoCheck` | Rolls a die with the supplied number of sides. |
| `setmapoptions` | `NotIngameNotAutohost` | Applies comma-separated `name=value` map options. |
| `setoptions` | `NotIngameNotAutohost` | Applies comma-separated `name=value` game options. |
| `setratings` | `Admin` | Sets the applicable rating modes; legacy accepted values are 1, 2, and 4. |
| `spec` | `NotIngame` | Spectates a matching player, or AFK players when no player is specified. |
| `specafk` | `NotIngame` | Spectates AFK players; includes command-specific permission behavior. |
| `start` | `NotIngame` | Starts the game; includes a command-specific poll margin. |
| `title` | `NotIngameNotAutohost` | Changes the room title. |
| `togglecbal` | `Admin` | Enables or disables clan-aware balancing. |
| `type` | `NotIngameNotAutohost` | Changes the room type to a supported value. |
| `vote` | `NoCheck` | Votes for a numbered option in the active poll. |
| `y` | `NoCheck` | Votes yes in the active poll. |

Compatibility tests should cover command parsing, every `AccessType` branch, vote creation and completion,
single-player promotion, autohost restrictions, spectator/AFK/vote-ban denial, and command-specific overrides.

#### 2. Subprocess Game Result Extras
When the running dedicated game engine process exit details are parsed, raw records in
`result.OutputExtras` use several different delimiters:
* **Awards Parser**:
  * Prefix: `"award,"`
  * Logic: `line.Substring(6).Split(new[] { ' ' }, 3)`
  * Mapping:
    * `parts[0]` = `Name` (`string` username)
    * `parts[1]` = `AwardKey` (`string`, e.g., `"gold"`, `"silver"`)
    * `parts[2]` = `AwardDescription` (`string`)
* **Chat Log Parser**:
  * Prefix: `"CHATLOG:"`
  * Logic: `line.Substring(8).Split(new[] { ' ' }, 2)`
  * Mapping:
    * `parts[0]` = `Name` (`string` username)
    * `parts[1]` = scope marker plus chat text (`<PUBLIC>`, `<ALLY>`, `<SPEC>`, or `<PRIV>`)
* **PlanetWars headquarters result markers**:
  * Prefixes checked: `"hqkilled,0"` and `"hqkilled,1"`.
  * The reviewed handler uses exact prefix checks rather than substring/split parsing.
  * Team `0` is interpreted as the attacker's command centre; team `1` as the defender's.
* **PlanetWars structure destruction**:
  * Prefix: `"structurekilled,"`.
  * Logic: `line.Substring(16).Split(',')`.
  * The first element is the in-game unit name; duplicate unit names are suppressed per result.
* **PlanetWars structure evacuation**:
  * Prefix: `"pwEvacuate "`.
  * Logic: split on spaces and skip the prefix token.
  * Remaining tokens are in-game structure unit names resolved through structure configuration.

These process-output formats are trusted-boundary inputs only in the legacy code. The rewrite must
validate token counts and values before indexing arrays or mutating domain state.

---

### Message & Packet Schemas (Fully Typed properties)

#### 1. Welcome (Server -> Client)
Sent immediately upon connection.
```json
{
  "Engine": "105.0.1-123-g456",
  "Game": "Zero-K v1.10.0.0",
  "UserCount": 142,
  "Version": "1.0.0.0",
  "ChallengeToken": "ef04b68e-28c1-456b-a25e-3843e920dcb2",
  "ServerPubKey": "RSA_PEM_PUBLIC_KEY",
  "Blacklist": ["SpammerName1", "SpammerName2"],
  "Factions": [
    {
      "Name": "Armada",
      "Shortcut": "ARM",
      "Color": "#FF0000"
    }
  ],
  "UserCountLimited": false
}
```

#### 2. Login (Client -> Server)
```json
{
  "ClientType": 1,
  "LobbyVersion": "1.2.3",
  "Name": "MyUsername",
  "PasswordHash": "Base64EncodedMd5Hash",
  "SteamAuthToken": "HexEncodedAuthTicketString",
  "UserID": 987654321,
  "InstallID": "77a88b99-cc11-dd22-ee33-ff44aa55bb66",
  "ClientPubKey": "RSA_PEM_CLIENT_KEY",
  "SignedChallengeToken": "SignedGUIDChallengeString",
  "EncryptedPasswordHash": "RSAEncryptedPasswordHashString",
  "Dlc": [842950, 842951]
}
```

#### 3. Register (Client -> Server)
```json
{
  "Name": "DesiredUsername",
  "PasswordHash": "Base64EncodedMd5Hash",
  "EncryptedPasswordHash": "RSAEncryptedPasswordHashString",
  "SteamAuthToken": "HexEncodedAuthTicketString",
  "Email": "user@domain.com",
  "UserID": 987654321,
  "InstallID": "77a88b99-cc11-dd22-ee33-ff44aa55bb66"
}
```

#### 4. LoginResponse (Server -> Client)
```json
{
  "Name": "AuthenticatedUsername",
  "BanReason": "You were banned for toxicity",
  "ResultCode": 0,
  "SessionToken": "session-guid-token-for-web-autologin"
}
```

#### 5. RegisterResponse (Server -> Client)
```json
{
  "ResultCode": 0,
  "BanReason": null
}
```

#### 6. JoinChannel (Client -> Server)
```json
{
  "ChannelName": "zkdev",
  "Password": "optionalChannelPassword"
}
```

#### 7. LeaveChannel (Client -> Server)
```json
{
  "ChannelName": "zkdev"
}
```

#### 8. ChangeTopic (Client <-> Server)
```json
{
  "ChannelName": "zkdev",
  "Topic": {
    "SetBy": "Moderator1",
    "SetDate": "2026-06-17T01:00:00Z",
    "Text": "Development Chat only"
  }
}
```

#### 9. JoinChannelResponse (Server -> Client)
```json
{
  "Success": true,
  "ChannelName": "zkdev",
  "Reason": null,
  "Channel": {
    "ChannelName": "zkdev",
    "IsDeluge": false,
    "Password": null,
    "Topic": {
      "SetBy": "Moderator1",
      "SetDate": "2026-06-17T01:00:00Z",
      "Text": "Development Chat only"
    },
    "Users": ["User1", "User2"]
  }
}
```

#### 10. ChannelUserAdded / ChannelUserRemoved (Server -> Client)
```json
{
  "ChannelName": "zkdev",
  "UserName": "NewUser"
}
```

#### 11. User Status Payload (Server -> Client)
Broadcasts complete synchronized states of users. Maps database values directly to primitive properties.
```json
{
  "AccountID": 421,
  "Avatar": "avatar_img_name",
  "AwaySince": "2026-06-17T01:10:00Z",
  "BanMute": false,
  "BanVotes": false,
  "BanSpecChat": false,
  "BattleID": 88,
  "Clan": "Devs",
  "Country": "US",
  "DisplayName": "DevUser",
  "Faction": "ARM",
  "InGameSince": null,
  "IsAdmin": true,
  "IsAway": true,
  "IsBot": false,
  "IsInBattleRoom": true,
  "IsInGame": false,
  "LobbyVersion": "1.2.3",
  "Name": "DevUser",
  "SteamID": "76561197962341674",
  "Badges": ["badge1", "badge2"],
  "Icon": "custom_icon",
  "EffectiveMmElo": 1820,
  "EffectiveElo": 1750,
  "Level": 45,
  "Rank": 4
}
```

#### 12. UserDisconnected (Server -> Client)
```json
{
  "Name": "LeavingUser",
  "Reason": "connection failed"
}
```

#### 13. Say (Client <-> Server)
```json
{
  "IsEmote": false,
  "Place": 0,
  "Ring": false,
  "Target": "zkdev",
  "Text": "Hello developers!",
  "Time": "2026-06-17T01:14:00Z",
  "User": "DevUser",
  "Source": 2
}
```

#### 14. OpenBattle (Client -> Server)
```json
{
  "Header": {
    "Engine": "105.0.1-123-g456",
    "Founder": "FounderUser",
    "Game": "Zero-K v1.10.0.0",
    "Map": "Desert Valley",
    "MaxPlayers": 16,
    "Mode": 6,
    "Password": "optionalPassword",
    "Title": "Teams Match #1",
    "TimeQueueEnabled": false,
    "MaxEvenPlayers": 8
  }
}
```

#### 15. BattleAdded / BattleUpdate (Server -> Client)
```json
{
  "Header": {
    "BattleID": 88,
    "Engine": "105.0.1-123-g456",
    "Founder": "FounderUser",
    "Game": "Zero-K v1.10.0.0",
    "IsMatchMaker": false,
    "IsRunning": false,
    "Map": "Desert Valley",
    "MaxPlayers": 16,
    "Mode": 6,
    "Password": "optionalPassword",
    "PlayerCount": 1,
    "RunningSince": null,
    "SpectatorCount": 0,
    "Title": "Teams Match #1",
    "TimeQueueEnabled": false,
    "MaxEvenPlayers": 8
  }
}
```

#### 16. BattleRemoved (Server -> Client)
```json
{
  "BattleID": 88
}
```

#### 17. JoinBattle (Client -> Server)
```json
{
  "BattleID": 88,
  "Password": "optionalPassword"
}
```

#### 18. JoinBattleSuccess (Server -> Client)
```json
{
  "BattleID": 88,
  "Bots": [
    {
      "AiLib": "CircuitAI",
      "AllyNumber": 1,
      "Name": "BotOne",
      "Owner": "FounderUser"
    }
  ],
  "Options": {
    "startmetal": "1000",
    "windmin": "5"
  },
  "MapOptions": {},
  "Players": [
    {
      "AllyNumber": 0,
      "IsSpectator": false,
      "QueueOrder": 1,
      "Name": "FounderUser",
      "Sync": 1,
      "JoinTime": "2026-06-17T01:10:00Z"
    }
  ]
}
```

#### 19. LeaveBattle (Client -> Server)
```json
{
  "BattleID": 88
}
```

#### 20. UpdateUserBattleStatus (Client <-> Server)
```json
{
  "AllyNumber": 0,
  "IsSpectator": true,
  "QueueOrder": 1,
  "Name": "FounderUser",
  "Sync": 1,
  "JoinTime": "2026-06-17T01:10:00Z"
}
```

#### 21. UpdateBotStatus (Client <-> Server)
```json
{
  "AiLib": "CircuitAI",
  "AllyNumber": 1,
  "Name": "BotOne",
  "Owner": "FounderUser"
}
```

#### 22. RemoveBot (Client <-> Server)
```json
{
  "Name": "BotOne"
}
```

#### 23. ChangeUserStatus (Client -> Server)
```json
{
  "IsAfk": true,
  "IsInGame": false
}
```

#### 24. SetModOptions / SetMapOptions (Client <-> Server)
```json
{
  "Options": {
    "startmetal": "1200",
    "windmin": "6"
  }
}
```

#### 25. KickFromBattle (Client -> Server)
```json
{
  "BattleID": 88,
  "Name": "TargetPlayer",
  "Reason": "Unresponsive"
}
```

#### 26. KickFromServer (Client -> Server)
```json
{
  "Name": "TargetPlayer",
  "Reason": "Toxic behavior"
}
```

#### 27. KickFromChannel (Client -> Server)
```json
{
  "ChannelName": "zkdev",
  "Reason": "Offtopic",
  "UserName": "TargetPlayer"
}
```

#### 28. ForceJoinChannel (Client -> Server)
```json
{
  "ChannelName": "zkdev",
  "UserName": "TargetPlayer"
}
```

#### 29. ForceJoinBattle (Client -> Server)
```json
{
  "BattleID": 88,
  "Name": "TargetPlayer"
}
```

#### 30. MatchMakerSetup (Server -> Client)
```json
{
  "PossibleQueues": [
    {
      "Name": "1v1",
      "Description": "Competitive 1v1 Arena",
      "Maps": ["Desert Valley", "SpeedMetal"],
      "Game": "Zero-K v1.10.0.0",
      "MaxPartySize": 1
    }
  ]
}
```

#### 31. MatchMakerQueueRequest (Client -> Server)
```json
{
  "Queues": ["1v1"]
}
```

#### 32. MatchMakerStatus (Server -> Client)
```json
{
  "JoinedQueues": ["1v1"],
  "MatchMakerEnabled": true,
  "QueueCounts": {
    "1v1": 12,
    "Teams": 24
  },
  "CurrentEloWidth": 150,
  "JoinedTime": "2026-06-17T01:14:00Z",
  "BannedSeconds": 0,
  "InstantStartQueues": [],
  "IngameCounts": {
    "1v1": 8,
    "Teams": 16
  },
  "UserCount": 142,
  "UserCountDiscord": 85
}
```

#### 33. AreYouReady (Server -> Client)
```json
{
  "MinimumWinChance": -1.0,
  "QuickPlay": false,
  "SecondsRemaining": 10
}
```

#### 34. AreYouReadyUpdate (Server -> Client)
```json
{
  "ReadyAccepted": true,
  "LikelyToPlay": true,
  "QueueReadyCounts": {
    "1v1": 2
  },
  "YourBattleSize": 2,
  "YourBattleReady": 1
}
```

#### 35. AreYouReadyResult (Server -> Client)
```json
{
  "IsBattleStarting": true,
  "AreYouBanned": false
}
```

#### 36. AreYouReadyResponse (Client -> Server)
```json
{
  "Ready": true
}
```

#### 37. InviteToParty (Client -> Server)
```json
{
  "UserName": "TargetPlayer"
}
```

#### 38. LeaveParty (Client -> Server)
```json
{
  "PartyID": 5
}
```

#### 39. PartyInviteResponse (Client -> Server)
```json
{
  "PartyID": 5,
  "Accepted": true
}
```

#### 40. OnPartyInvite (Server -> Client)
```json
{
  "PartyID": 5,
  "UserNames": ["FounderPlayer", "TargetPlayer"],
  "TimeoutSeconds": 30
}
```

#### 41. OnPartyStatus (Server -> Client)
```json
{
  "PartyID": 5,
  "UserNames": ["FounderPlayer", "TargetPlayer"]
}
```

#### 42. PwMatchCommand (Server -> Client)
```json
{
  "AttackerFactions": ["ARM"],
  "Deadline": "2026-06-17T02:00:00Z",
  "DeadlineSeconds": 3600,
  "DefenderFactions": ["CORE"],
  "Mode": 1,
  "Options": [
    {
      "Count": 1,
      "Map": "Desert Valley",
      "Needed": 2,
      "PlanetID": 12,
      "PlanetImage": "p12.png",
      "StructureImages": ["shield.png"],
      "IconSize": 32,
      "PlanetName": "Aethelgard",
      "CanSelectForBattle": true,
      "PlayerIsAttacker": true,
      "PlayerIsDefender": false,
      "AttackerFaction": "ARM",
      "OwnerFaction": "CORE",
      "AttackerAvgWhr": 1500,
      "DefenderAvgWhr": 1400,
      "WinChance": 60
    }
  ]
}
```

#### 43. PwJoinPlanet (Client -> Server)
```json
{
  "PlanetID": 12,
  "AttackerFaction": "ARM"
}
```

#### 44. PwCancel (Client -> Server)
```json
{}
```

#### 45. PwRequestJoinPlanet (Server -> Client)
```json
{
  "PlanetID": 12,
  "AttackerFaction": "ARM"
}
```

#### 46. PwJoinPlanetSuccess (Server -> Client)
```json
{
  "PlanetID": 12,
  "AttackerFaction": "ARM"
}
```

#### 47. PwAttackingPlanet (Server -> Client)
```json
{
  "PlanetID": 12,
  "AttackerFaction": "ARM"
}
```

#### 48. PwStatus (Server -> Client)
```json
{
  "PlanetWarsMode": 2,
  "PlanetWarsNextMode": null,
  "PlanetWarsNextModeTime": null,
  "MinLevel": 15,
  "AttackerPhaseMinutes": 60,
  "DefenderPhaseMinutes": 30,
  "MaxAttackCharges": 2
}
```

#### 49. PwAttackCharges (Server -> Client)
```json
{
  "Current": 2,
  "NextRechargeTime": null
}
```

#### 50. SetAccountRelation (Client -> Server)
```json
{
  "Relation": 1,
  "SteamID": "76561197962341674",
  "TargetName": "TargetPlayer"
}
```

#### 51. ConnectSpring (Server -> Client)
```json
{
  "Engine": "105.0.1-123-g456",
  "Game": "Zero-K v1.10.0.0",
  "Ip": "127.0.0.1",
  "Map": "Desert Valley",
  "Port": 8200,
  "ScriptPassword": "tempPassword",
  "Mode": 6,
  "Title": "Teams Match #1",
  "IsSpectator": false
}
```

#### 52. RejoinOption (Server -> Client)
```json
{
  "BattleID": 88
}
```

#### 53. RequestConnectSpring (Client -> Server)
```json
{
  "BattleID": 88,
  "Password": "optionalPassword"
}
```

#### 54. FriendList (Server -> Client)
```json
{
  "Friends": [
    {
      "Name": "FriendUser",
      "SteamID": "76561197962341674"
    }
  ]
}
```

#### 55. IgnoreList (Server -> Client)
```json
{
  "Ignores": ["IgnoredUser"]
}
```

#### 56. BattleDebriefing (Server -> Client)
```json
{
  "DebriefingUsers": {
    "Player1": {
      "AllyNumber": 0,
      "Awards": [
        {
          "Description": "Most damage dealt",
          "Key": "damage_dealer",
          "Value": 450000.0
        }
      ],
      "EloChange": 12.5,
      "IsInVictoryTeam": true,
      "IsLevelUp": false,
      "IsRankup": false,
      "IsRankdown": false,
      "NewElo": 1832.5,
      "NextRankElo": 1900.0,
      "PrevRankElo": 1800.0,
      "NewRank": 4,
      "LoseTime": -1,
      "XpChange": 250,
      "NewXp": 45600,
      "NextLevelXp": 50000,
      "PrevLevelXp": 40000,
      "AccountID": 421
    }
  },
  "ChatChannel": "zkdev",
  "Message": "Victory!",
  "ServerBattleID": 88,
  "Url": "https://zero-k.info/Battles/Detail/88",
  "RatingCategory": "MatchMaking"
}
```

#### 57. UserProfile (Server -> Client)
```json
{
  "Name": "DevUser",
  "Awards": [
    {
      "AwardKey": "damage_dealer",
      "Collected": 12
    }
  ],
  "Badges": ["badge1"],
  "Level": 45,
  "LevelUpRatio": "0.45",
  "Rank": 4,
  "RankUpRatio": "0.20",
  "EffectiveElo": 1750,
  "EffectiveMmElo": 1820,
  "EffectivePwElo": 1600,
  "Kudos": 300,
  "PwMetal": "12000",
  "PwDropships": "2",
  "PwBombers": "1",
  "PwWarpcores": "0"
}
```

#### 58. BattlePoll (Server -> Client)
```json
{
  "Topic": "Change map to Desert Valley?",
  "Url": "https://zero-k.info/Polls/Detail/123",
  "Options": [
    {
      "Name": "Yes",
      "DisplayName": "Yes",
      "Id": 1,
      "Votes": 5,
      "Url": ""
    },
    {
      "Name": "No",
      "DisplayName": "No",
      "Id": 2,
      "Votes": 2,
      "Url": ""
    }
  ],
  "VotesToWin": 6,
  "YesNoVote": true,
  "MapSelection": true,
  "NotifyPoll": true,
  "MapName": "Desert Valley"
}
```

#### 59. BattlePollOutcome (Server -> Client)
```json
{
  "WinningOption": {
    "Name": "Yes",
    "DisplayName": "Yes",
    "Id": 1,
    "Votes": 6,
    "Url": ""
  },
  "Topic": "Change map to Desert Valley?",
  "Message": "Map changed successfully to Desert Valley",
  "Success": true,
  "YesNoVote": true,
  "MapSelection": true
}
```

#### 60. UserReport (Client -> Server)
```json
{
  "Username": "ToxicUser",
  "Text": "Griefing"
}
```

#### 61. GetCustomGameMode (Client -> Server)
```json
{
  "ShortName": "ffa_speed"
}
```

#### 62. CustomGameModeResponse (Server -> Client)
```json
{
  "ShortName": "ffa_speed",
  "DisplayName": "FFA Speed Run",
  "GameModeJson": "{\"speed\": 2.0}"
}
```

### Supplemental Top-Level Schemas Omitted by the Original 62-Section Audit

The following eight attributed messages complete the 73-message inventory when combined with the
62 sections above (which already combine several paired message types in single sections).

#### `NewsList` (Server -> Client)

```json
{
  "NewsItems": [
    {
      "Header": "Tournament Next Saturday",
      "Text": "Make sure you sign up!",
      "Time": "2026-06-17T00:00:00Z",
      "Url": "https://zero-k.info/News/1",
      "Image": "tourney.png"
    }
  ]
}
```

Sent after successful login and broadcast when the cached lobby-news view changes.

#### `LadderList` (Server -> Client)

```json
{
  "LadderItems": [
    {
      "Name": "DevUser",
      "Clan": "Devs",
      "Icon": "icon",
      "Level": 45,
      "Country": "US",
      "IsAdmin": true,
      "AccountID": 421
    }
  ]
}
```

The legacy manager builds a top-player view and broadcasts it on rating updates.

#### `ForumList` (Server -> Client)

```json
{
  "ForumItems": [
    {
      "ThreadID": 1024,
      "Header": "Zero-K Refactoring Discussion",
      "Url": "https://zero-k.info/Forum/Thread/1024",
      "Time": "2026-06-17T01:10:00Z",
      "IsRead": false
    }
  ]
}
```

The list may be account-specific because `IsRead` depends on the authenticated account.

#### `DefaultEngineChanged` (Server -> Client)

```json
{
  "Engine": "105.0.1-123-g456"
}
```

#### `DefaultGameChanged` (Server -> Client)

```json
{
  "Game": "Zero-K v1.10.0.0"
}
```

These update suggested defaults; they do not by themselves force every existing battle to change.

#### `ChannelHeader` (Server -> Client)

```json
{
  "ChannelName": "zkdev",
  "IsDeluge": false,
  "Password": "optional-or-omitted",
  "Topic": {
    "SetBy": "Moderator1",
    "SetDate": "2026-06-17T01:00:00Z",
    "Text": "Development Chat only"
  },
  "Users": ["User1", "User2"]
}
```

This class is registered as a server message and also forms the nested `Channel` value inside
`JoinChannelResponse`.

#### `SiteToLobbyCommand` (Server -> Client)

```json
{
  "Command": "zero-k://map:DesertValley"
}
```

The website/lobby bridge locates an authenticated lobby session and forwards a client-understood
command or link. Authorization and session lookup are server-side concerns.

#### `JoinFactionRequest` (Client -> Server)

```json
{
  "Faction": "ARM"
}
```

The server validates faction eligibility and membership rules, changes account/faction state, and
publishes updated user and PlanetWars views. Exact failure text and side effects still require a
dedicated handler audit.

---

## 2. Web & HTTP API Interface

### ContentService POST API (Space-Separated payload)
* **Observed routes**: Clients construct `/ContentService`; MVC routes this to the controller's
  `Index` action, and `/ContentService/Index` may also resolve under conventional routing. Preserve
  and test both before removing either form.
* **Method/body**: POST a text body containing one framed request. The legacy action also reads the
  whole body when invoked by another allowed method; the rewrite should explicitly define and test
  the compatibility method set.
* **Protocol**: Both requests **and responses** use the same type-token plus JSON framing as the TCP
  lobby protocol.
```
<ApiRequestClassName> <JsonSerializedRequestContent>\n
<ApiResponseClassName> <JsonSerializedResponseContent>\n
```
* **Payload serialization**: Same `NullValueHandling.Ignore`, compact formatting, numeric enum, and
  public-field compatibility rules as the TCP stream. Most ContentService contracts are public
  fields rather than properties.
* **Examples below**: JSON blocks omit the leading response type token only to make payload shapes
  easier to read. Golden tests must assert the complete framed response.

#### Verified request processors and side effects

| Request frame | Response frame | Main legacy behavior / side effect |
|---|---|---|
| `DownloadFileRequest` | `DownloadFileResponse` | Resolves links, torrent bytes, dependencies, type, and torrent filename. |
| `GetEngineListRequest` | `GetEngineListResponse` | Lists engine archives under a platform directory, defaulting null platform to `win32`. |
| `GetDefaultEngineRequest` | `GetDefaultEngineResponse` | Returns configured default engine or fallback override. |
| `FindResourceDataRequest` | `FindResourceDataResponse` | Searches resource name/ID/type, requires linked content, support-sorts, caps at 400. |
| `GetResourceDataRequest` | `ResourceData` | Resolves one resource by MD5 and/or internal name. |
| `GetScriptMissionDataRequest` | `ScriptMissionData` | Returns script mission map, mod, dependencies, name, and start script. |
| `NotifyMissionRun` | `NotifyMissionRunResponse` | Increments mission and account run counters. |
| `RegisterResourceRequest` | `RegisterResourceResponse` | Registers uploaded resource metadata/binary maps/torrent and returns numeric result. |
| `SubmitMissionScoreRequest` | `SubmitMissionScoreResponse` | Verifies legacy credentials, awards XP, stores best score, updates unlock-to-multiplayer state. |
| `GetDefaultMissionsRequest` | `GetDefaultMissionsResponse` | Returns featured non-deleted missions and image URLs. |
| `GetPublicCommunityInfo` | `PublicCommunityInfo` | Returns news, ladder, public forum, featured map summaries, and server capacity flag. |
| `GetFeaturedCustomGameModes` | `FeaturedCustomGameModesResponse` | Returns featured custom mode files/JSON. |
| `GetSpringBattleInfo` | `SpringBattleInfo` | Resolves a stored battle by engine game ID; legacy handler can return null if absent. |

#### Request and response payloads

##### 1. `DownloadFile`
* **Request (`DownloadFileRequest`)**: `{"InternalName": "maps/DesertValley.sd7"}`
* **Response (`DownloadFileResponse`)**:
  ```json
  {
    "links": ["http://mirror1.zero-k.info/maps/DesertValley.sd7"],
    "torrent": "Base64TorrentByteDataString",
    "dependencies": [],
    "resourceType": 0,
    "torrentFileName": "DesertValley.torrent"
  }
  ```

##### 2. `GetEngine`
* **Request (`GetEngineListRequest`)**: `{"Platform": "win32"}`
* **Response (`GetEngineListResponse`)**: `{"Engines": ["105.0.1-123-g456"]}`

##### 3. `GetDefaultEngine`
* **Request (`GetDefaultEngineRequest`)**: `{}`
* **Response (`GetDefaultEngineResponse`)**: `{"DefaultEngine": "105.0.1-123-g456"}`

##### 4. `FindResource`
* **Request (`FindResourceDataRequest`)**: `{"Words": ["Desert", "Valley"], "Type": 0}` // Type: ResourceType enum (0 = Map, 1 = Mod, 2 = Helper)
* **Response (`FindResourceDataResponse`)**:
  ```json
  {
    "Resources": [
      {
        "Dependencies": [],
        "InternalName": "DesertValley.sd7",
        "ResourceID": 1054,
        "ResourceType": 0,
        "MapIs1v1": true,
        "MapIsTeams": true,
        "MapIsFfa": false,
        "MapIsSpecial": false,
        "MapIsSupported": true,
        "FeaturedOrder": 1.0,
        "MapSupportLevel": 2
      }
    ]
  }
  ```

##### 5. `GetResourceData`
* **Request (`GetResourceDataRequest`)**: `{"Md5": "4a5e...", "InternalName": "DesertValley.sd7"}`
* **Response (`ResourceData`)**: Same as items inside `Resources` array in `FindResourceDataResponse`.

##### 6. `GetScriptMissionData`
* **Request (`GetScriptMissionDataRequest`)**: `{"MissionName": "Escape the Valley"}`
* **Response (`ScriptMissionData`)**:
  ```json
  {
    "ManualDependencies": ["rapid://zk:stable"],
    "MapName": "Desert Valley",
    "ModName": "Zero-K v1.10.0.0",
    "Name": "Escape the Valley",
    "StartScript": "[Game]\n{\n..."
  }
  ```

##### 7. `NotifyMissionRun`
* **Request (`NotifyMissionRun`)**: `{"Login": "DevUser", "MissionName": "Escape the Valley"}`
* **Response (`NotifyMissionRunResponse`)**: `{}`

##### 8. `RegisterResource`
* **Request (`RegisterResourceRequest`)**:
  ```json
  {
    "ApiVersion": 1,
    "SpringVersion": "105.0.1-123-g456",
    "Md5": "45ea88b9...",
    "Length": 10485760,
    "ResourceType": 0,
    "ArchiveName": "DesertValley.sd7",
    "InternalName": "DesertValley.sd7",
    "SerializedData": "Base64ByteString",
    "Dependencies": [],
    "Minimap": "Base64ByteString",
    "MetalMap": "Base64ByteString",
    "HeightMap": "Base64ByteString",
    "TorrentData": "Base64ByteString"
  }
  ```
* **Response (`RegisterResourceResponse`)**: `{"ReturnValue": 0}` // ReturnValue: ReturnValue enum (0 = Ok, 1 = InvalidLogin, 2 = ResourceNotFound, etc.)

##### 9. `SubmitMissionScore`
* **Request (`SubmitMissionScoreRequest`)**: `{"Login": "DevUser", "PasswordHash": "Base64Md5", "MissionName": "Escape", "Score": 12000, "GameSeconds": 480, "MissionVars": ""}`
* **Response (`SubmitMissionScoreResponse`)**: `{}`

##### 10. `GetDefaultMissions`
* **Request (`GetDefaultMissionsRequest`)**: `{}`
* **Response (`GetDefaultMissionsResponse`)**:
  ```json
  {
    "Missions": [
      {
        "Author": "MapperOne",
        "OtherDependencies": null,
        "Description": "Clear out incoming waves",
        "Difficulty": 2.5,
        "DisplayName": "Valley Defend",
        "DownloadHandle": "DesertValley.sd7",
        "ImageUrl": "https://zero-k.info/img/missions/12.png",
        "IsScriptMission": true,
        "Map": "Desert Valley",
        "MissionID": 12,
        "Mod": "zk:stable",
        "Rating": 4.8,
        "Revision": 3,
        "Script": "[Game]\n{\n...",
        "FeaturedOrder": 1.0
      }
    ]
  }
  ```

##### 11. `GetPublicCommunityInfo`
* **Request (`GetPublicCommunityInfo`)**: `{}`
* **Response (`PublicCommunityInfo`)**:
  ```json
  {
    "NewsItems": [
      {
        "Header": "Tournament Next Saturday",
        "Text": "Make sure you sign up!",
        "Time": "2026-06-17T00:00:00Z",
        "Url": "https://zero-k.info/News/1",
        "Image": "tourney.png"
      }
    ],
    "LadderItems": [
      {
        "Name": "DevUser",
        "Clan": "Devs",
        "Icon": "icon",
        "Level": 45,
        "Country": "US",
        "IsAdmin": true,
        "AccountID": 421
      }
    ],
    "ForumItems": [
      {
        "ThreadID": 1024,
        "Header": "Zero-K Refactoring Discussion",
        "Url": "https://zero-k.info/Forum/Thread/1024",
        "Time": "2026-06-17T01:10:00Z",
        "IsRead": false
      }
    ],
    "MapItems": [
      {
        "ResourceID": 1054,
        "Name": "Desert Valley",
        "SupportLevel": 2,
        "Width": 16,
        "Height": 16,
        "IsAssymetrical": false,
        "Hills": 3,
        "WaterLevel": 0,
        "Is1v1": true,
        "IsTeams": true,
        "IsFFA": false,
        "IsChickens": false,
        "FFAMaxTeams": 0,
        "RatingCount": 200,
        "RatingSum": 950,
        "IsSpecial": false
      }
    ],
    "UserCountLimited": false
  }
  ```

##### 12. `GetFeaturedCustomGameModes`
* **Request (`GetFeaturedCustomGameModes`)**: `{}`
* **Response (`FeaturedCustomGameModesResponse`)**:
  ```json
  {
    "CustomGameModes": [
      {
        "DisplayName": "FFA Speed",
        "FileName": "ffa_speed",
        "FileContent": "{\"speed\": 2.0}"
      }
    ]
  }
  ```

##### 13. `GetSpringBattleInfo`
* **Request (`GetSpringBattleInfo`)**: `{"GameID": "engine-battle-guid-string"}`
* **Response (`SpringBattleInfo`)**:
  ```json
  {
    "SpringBattleID": 88,
    "AutohostMode": 6,
    "IsMatchMaker": false,
    "Title": "Teams Match #1"
  }
  ```

---

### Legacy MVC Cross-Boundary Endpoints

This is the initial audit of endpoints that directly bridge the website to lobby/payment behavior.
It is **not** an exhaustive inventory of all `Zero-K.info` controllers, actions, forms, views, or
routes. Website Phase 8 requires a controller/action/route inventory before claiming parity.

* **`/Lobby/SendCommand`**
  * **Method**: `POST`
  * **Payload**: Form URL-Encoded: `link` (`string`, e.g. `zero-k://map:DesertValley`)
  * **Result**: HTTP 200 plain-text: `""` on success or `"You must be logged in to the site"` / `"To use this feature, you need to be running the game..."`.

* **`/Lobby/WatchPlanetBattle`**
  * **Method**: `GET`
  * **Parameters**: Query string `id` (`int` PlanetID)
  * **Result**: HTTP 302 redirect to `/Planetwars/Planet/<PlanetID>`. Side-effect: triggers `RequestConnectSpring` for the user.

* **`/Lobby/ChatNotification`**
  * **Method**: `POST`
  * **Result**: Returns Partial View containing array of unread chat logs (`LobbyChatHistory` rows) targeting the user. Mutates user's `LastChatRead` date in database.

* **`/Lobby/ChatMessages`**
  * **Method**: `POST`
  * **Payload**: Form URL-Encoded:
    * `Channel` (`string`, optional)
    * `User` (`string`, optional)
    * `Message` (`string`)
  * **Result**: Partial View containing chat message records list. Relays message to active TCP socket loops.

* **`/Contributions/Ipn`**
  * **Method**: `POST`
  * **Payload**: Raw query-string IPN parameters.
  * **Result**: HTTP 200 `""` after validation post-back handshake completes.

* **`/Contributions/Redeem`**
  * **Method**: `GET`
  * **Parameters**: Query string `code` (`string`)
  * **Result**: HTTP 200 plain-text string (e.g. `"Thank you!! 100 Kudos have been added to your account DevUser"`).

The target may offer cleaner versioned REST resources for new Blazor code while retaining these
routes as compatibility adapters for existing links and clients. Compatibility routes must not
leak legacy database entities into modern API contracts.

---

## 3. Core State Machines & Server Loops

### 1. Matchmaker State Machine
* **Interval**: Every 25 seconds (`TimerSeconds = 25`).
* **Concurrency Lock**: `Monitor.TryEnter(tickLock)`.
* **State Updates**:
  1. **AreYouReady Response Check**: Collects all users whose `InvitedToPlay == true`.
     * Users who failed to accept (`!LastReadyResponse`) are forcefully removed from queue. If `!QuickPlay`, the player's name is pushed to `BannedPlayers` cache (`BannedSeconds` penalty increases exponentially up to a maximum duration).
  2. **Matching Evaluation**: Executes matching on remaining players.
     * Ready matched players receive `AreYouReadyResult` with `IsBattleStarting = true` and get removed from search collections.
  3. **Launch Battle**: Calls `DedicatedServer.HostGame()`, assigns UDP ports, launches engine process, enqueues player transfers using `ConnectSpring`.
  4. **Send Invitations**: Proposes candidates for new matches from search queues. Candidates receive `AreYouReady` popup challenge. Pushes state to `InvitedToPlay = true`, sets `LastReadyResponse = false`.

### 2. Planet Wars Turn State Machine
* **Interval**: Every 1045 milliseconds.
* **State Updates**:
  1. **Mode Check**: Auto-updates active mode when `DateTime.UtcNow > PlanetWarsNextModeTime`. Broadcasts `PwStatus` to watchers.
  2. **Charge Recharges**: Evaluates charges every minute. Grants charges up to server configuration limits.
  3. **Phase Check**:
     * **`PwPhase.AttackCollect`**: If `DateTime.UtcNow > GetAttackDeadline()`, computes `RunSquadFormation()`. If any squad is formed, deducts attack charges and transitions `Phase` to `DefendCollect`. Else, resets cycle.
     * **`PwPhase.DefendCollect`**: If `DateTime.UtcNow > GetEffectiveDefendDeadline()`, executes `RunDefenderAssignment()`, starts dynamic battles for planetary conflicts using `LaunchAllBattles()`, and executes `RunGalaxyTick()` (income, structural decays, construction). Sets phase to `AttackCollect`.

### 3. Battle List Updater
* **Interval**: Every 5 seconds.
* **Logic**: Evaluates in-memory `ServerBattle` instances. If the number of spectator or non-spectator players has changed, broadcasts `BattleUpdate` containing updated spectator/player numbers to all connected clients.

### 4. Chat Relay Polling Loop

* **Observed interval**: Every 2 seconds after an initial one-second delay.
* **Legacy responsibility**: Poll relay sources such as Discord, Spring, and ZK, translate messages,
  avoid obvious relay loops, and publish them into lobby chat destinations.
* **Target caution**: Relay identity, ordering, deduplication, retry, rate-limit, and reconnect
  behavior needs a dedicated audit. A target adapter should push events where supported and use a
  managed polling worker only where required.

### 5. Connection Throttle and Disconnect Lifecycle

The legacy authenticated user tracks received character counts and delays processing when the
average exceeds the configured rate. Multiple transports may briefly exist for one username, but a
successful login closes older connections and updates the authoritative `ConnectedUser`. On final
disconnect, the server leaves battles/channels, updates account timestamps, removes session state,
and broadcasts `UserDisconnected` according to visibility rules.

The rewrite must make this lifecycle idempotent. Concurrent socket close, explicit kick, login from
another connection, and process shutdown must not run departure side effects more than once.

### Timing Compatibility Guidance

Legacy intervals describe observed behavior, not a mandate to reproduce `System.Timers.Timer`.
The target should use managed hosted services, fakeable time, serialized state commands, and
cancellation. Change an interval only after determining whether the client/UI or game rules depend
on it and adding tests for the intended behavior.

---

## 4. Infrastructure & Boundary Discovery

### 1. Steam Web API Integration
* **Authenticating Tickets**:
  * Endpoint: `https://api.steampowered.com/ISteamUserAuth/AuthenticateUserTicket/V0001`
  * Action: POST payload contains publisher `key`, `appid`, and the client ticket `ticket`. Returns JSON.
  * Extracted field: `response.params.steamid` (`ulong`).
* **summarize profiles**:
  * Endpoint: `https://api.steampowered.com/ISteamUser/GetPlayerSummaries/v0002/`
  * Returns user name and full avatar URLs.

### 2. PayPal IPN Boundary
* **Handshake Verification**:
  * Action: Server reads request bytes from incoming post and appends `&cmd=_notify-validate`.
  * POST back: POSTs raw query payload to `https://www.paypal.com/cgi-bin/webscr`.
  * Expects: Response string must equal `VERIFIED` to proceed with database entries.
* **Currency Exchange API**:
  * Endpoint: `http://rate-exchange.appspot.com/currency?from={0}&to=EUR&q={1}`
  * Extracted value: Exchange rate `v` (`double`).

### 3. Dedicated Server Process Boundary (Spring Engine)
* **Subprocess Execution**:
  * Path: dynamically evaluated from local file structure via `paths.GetDedicatedServerPath(engine)`.
  * Script creation: generates a local configuration file `script_<FounderUser>.txt` containing loops config:
    ```
    [Game]
    {
       HostIP=127.0.0.1;
       HostPort=8200;
       AutohostPort=<talkerPort>;
       ...
    }
    ```
* **Loopback UDP Port (`Talker`)**:
  * Server dynamically binds a local UDP socket on a random port. Passing it as `AutohostPort` allows the subprocess to establish loopback UDP links.
  * Engine notifications follow a single-byte enum header structure (`Talker.SpringEventType` enum).
* **Game Chat Relay**:
  * Sent by server to the game: POSTed as a UDP packet line via `Talker.SendText` (e.g. `/say <user> <message>`). Enforces character size restrictions (max 250 characters) to prevent subprocess overflow.

### 4. Replay and Battle Artifact Storage

The legacy result path locates the completed demo replay and infolog, associates them with the
stored battle, and uploads or moves artifacts through `ReplayStorage`. It also contains historical
migration behavior for older replay locations.

Target requirements:

- Define replay and log storage behind an interface.
- Make submission idempotent by engine game ID/battle ID and content identity.
- Persist durable metadata before announcing URLs that may not exist.
- Bound file sizes and validate paths/extensions.
- Separate retention/migration jobs from live battle completion.
- Test partial failure: result saved but upload failed, upload succeeded but database commit failed,
  duplicate process-exit notification, and restart during upload.

### 5. GeoIP, VPN, and Network Blocking

Legacy login behavior derives country/network information, checks blocked hosts/companies and VPN
exceptions, records IP/fingerprint data, and limits repeated connection attempts. Exact providers,
block semantics, whitelists, and production data need a dedicated `LoginChecker` audit.

This boundary handles sensitive personal data. The target must document lawful purpose, retention,
access, Sentry/log redaction, and false-positive recovery. Network-risk lookups belong behind an
infrastructure interface; account entities receive decisions or facts rather than performing
lookups.

### 6. Discord and Cross-System Chat Relay

The legacy server relays selected channels among lobby, Discord, and game/Spring sources. Messages
carry a `SaySource` value to help clients and relay logic distinguish origins. Important behavior to
characterize includes channel allowlists, name translation, mention translation, rings/emotes,
loop prevention, reconnect, and rate limits.

The target should implement each external relay as an adapter feeding a single application-level
message model. External SDK types must not enter domain or protocol contracts.

### 7. Email and Operational Notifications

Legacy contribution and operational paths send SMTP email and use static configuration. The target
should use a typed notification gateway with templates, secret-managed configuration, retry and
dead-letter behavior, and privacy-safe diagnostics. Sending email must not occur inside a database
entity or while holding runtime state ownership.

---

## 5. Protocol and Process Visualizations (Mermaid Diagrams)

### 1. Connection and Authentication Sequence Flow
```mermaid
sequenceDiagram
    autonumber
    Client->>Server: TCP Socket Connect
    Server-->>Client: Welcome {"Engine", "Game", "ChallengeToken", "ServerPubKey", ...}
    Client->>Server: Login {"Name", "PasswordHash" OR "SteamAuthToken", "ClientPubKey", "SignedChallengeToken"}
    Note over Server: Decrypts PasswordHash via ServerPrivKey<br/>OR validates Steam token via Steam Web API<br/>OR verifies RSA challenge signature
    Server->>Database: Query Account & check active Punishments (BanLobby)
    alt Account Banned or Invalid Credentials
        Server-->>Client: LoginResponse {"ResultCode": [ErrorCode], "BanReason": "..."}
        Note over Server: Closes socket if Banned
    else Auth Success
        Server->>Server: Register connection session
        Server-->>Client: User (Own profile data contract)
        Server-->>Client: LoginResponse {"ResultCode": 0, "SessionToken": "..."}
        Server-->>Client: Send FriendList, IgnoreList, NewsList, LadderList, ForumList
        Server-->>Client: BattleAdded (for all existing custom battle lobbies)
        Server->>Server: Broadcast User status to all visible watchers
    end
```

### 2. Matchmaking Loop Tick Flow
```mermaid
flowchart TD
    A[Start MM Tick: Every 25s] --> B{TryEnter tickLock}
    B -- No --> C[Ignore Tick / Log Collision]
    B -- Yes --> D[Stop Tick Timer]
    D --> E[ResolvePreviousInvites]
    E --> F{User Accepted? LastReadyResponse}
    F -- No --> G[Remove from Queue + Ban BannedSeconds]
    F -- Yes --> H[Collect Ready Users]
    H --> I[ProposeNewMatches: run Balancer]
    I --> J{Match Found?}
    J -- Yes --> K[AreYouReadyResult: IsBattleStarting=true]
    J -- No --> L[AreYouReadyResult: IsBattleStarting=false]
    K --> M[LaunchMatchmakerBattle]
    L --> N[Return to search queue / resign quickplay]
    M --> O[Remove users from MM search pools]
    O --> P[ResetAndSendMmInvitations: Propose next candidates]
    P --> Q[Send AreYouReady challenges]
    Q --> R[Restart Tick Timer & Exit tickLock]
```

### 3. Game Launch and Orchestration Flow
```mermaid
sequenceDiagram
    autonumber
    LobbyServer->>Balancer: BalanceTeams(LobbyHostingContext)
    Balancer-->>LobbyServer: Team assignments (AllyNumber, Spectator states)
    LobbyServer->>DedicatedServer: HostGame(startSetup, host, port)
    Note over DedicatedServer: Generates script_Founder.txt<br/>Binds local dynamic UDP loopback port
    DedicatedServer->>Subprocess: Process.Start(DedicatedServerPath + script_Founder.txt)
    Subprocess->>DedicatedServer: UDP Handshake Connect (AutohostPort)
    LobbyServer-->>Client: ConnectSpring {"Engine", "Game", "Ip", "Port", "ScriptPassword", ...}
    Client->>Subprocess: Launch local Spring.exe & connect to UDP port
    Note over Subprocess: Game Runs
    Subprocess-->>DedicatedServer: UDP Event (PLAYER_JOINED, PLAYER_CHAT, PLAYER_DEFEATED)
    DedicatedServer-->>LobbyServer: Raise Talker Event notifications
    Note over Subprocess: Game Over / Subprocess Exits
    DedicatedServer-->>LobbyServer: DedicatedServerExited
    LobbyServer->>BattleResultHandler: SubmitSpringBattleResult(SpringBattleContext)
    BattleResultHandler->>ReplayStorage: Upload demo replay & infolog (Async)
    BattleResultHandler->>Database: SaveSpringBattle, StoreAwards, StoreLogs, DispenseXP
    BattleResultHandler->>Database: SaveChanges()
    LobbyServer-->>Client: Broadcast BattleDebriefing
```

### 4. Planet Wars Phase Transitions
```mermaid
stateDiagram-v2
    [*] --> AttackCollect : Start Cycle

    state AttackCollect {
        [*] --> CollectAttacks
        CollectAttacks --> RegisterSquad : Client PwJoinPlanet
        RegisterSquad --> CollectAttacks
    }

    AttackCollect --> RunSquadFormation : Attack Deadline Exceeded

    state RunSquadFormation {
        [*] --> GroupAttackersByPlanet
        GroupAttackersByPlanet --> DeductAttackCharges : SpendAttackCharges(squadAttakers)
    }

    RunSquadFormation --> DefendCollect : Faction Squads Formed
    RunSquadFormation --> AttackCollect : No attacks registered (Reset cycle)

    state DefendCollect {
        [*] --> CollectDefenders
        CollectDefenders --> RegisterVolunteer : Client PwJoinPlanet (Defend)
        RegisterVolunteer --> CollectDefenders
    }

    DefendCollect --> RunDefenderAssignment : Defend Deadline Exceeded

    state RunDefenderAssignment {
        [*] --> AssignDefendersToSquads
        AssignDefendersToSquads --> LaunchAllBattles
        LaunchAllBattles --> RunGalaxyTick
        RunGalaxyTick --> SavePlanetOwnerChanges
    }

    RunDefenderAssignment --> AttackCollect : Next Cycle Reset
```

---

## 6. Developer Architectural Notes

> [!WARNING]
> **ORM Lazy Loading Gaps**
> The legacy server performs complex logic within background threads (such as
> `BattleResultHandler.SubmitSpringBattleResult` and `PlanetWarsTurnHandler`) while traversing
> lazy-loaded relationships such as battle player → account. This creates unpredictable queries
> and unsafe context lifetimes. In the target, repositories and query services must load or project
> exactly the data required for a use case within an explicit scope. This does **not** mean eagerly
> loading the whole database on startup. Domain and runtime models use identifiers and explicit
> input snapshots rather than lazy navigation graphs.

> [!IMPORTANT]
> **Thread-Safety & Actors**
> Using concurrent dictionaries for `ConnectedUsers`, channels, or battles does not make multi-step
> transitions atomic. The target requires explicit serialized ownership of each mutable state
> partition. `System.Threading.Channels`, Orleans, Akka.NET, or a purpose-built mailbox are possible
> implementations; none is selected merely by this document.

> [!NOTE]
> **Refactoring Database Configurations**
> Configuration lookups such as `MiscVar` access the database from runtime workflows. Classify each
> value as deployment configuration, persistent administrator-managed configuration, or genuine
> domain state. Deployment configuration should use typed options/secret providers. Dynamic
> administrator configuration needs an explicitly owned cache and invalidation/update path rather
> than a static database lookup.
