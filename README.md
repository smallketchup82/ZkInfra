# ZkInfraNeo

ZkInfraNeo (**Neo**) is a from-scratch experiment in building a modern Zero-K server one complete,
understood capability at a time.

## Current status

The `main` branch is intentionally documentation-only. The previous horizontal migration attempt
was archived on the `alpha` branch at commit `451eb42` before its implementation was removed from
`main`.

No solution or source project currently exists on `main`. This is deliberate: the next project
will be created only when it is needed by the first executable milestone.

## Development approach

Neo is now developed through vertical slices:

1. Choose a small, externally observable milestone.
2. Implement it end to end with the minimum architecture it actually requires.
3. Test and document the working behavior.
4. Refactor only after the slice exposes a real abstraction or boundary.
5. Continue from a codebase whose behavior and structure are understood.

The first milestone is a successful, observable connection between Neo and a chosen client. It
does not include accounts, EF Core, matchmaking, the website, or a speculative domain model.

Backward compatibility with the legacy server is no longer a default requirement. Legacy source
is research material, not a template or an automatic specification for Neo.

## Documentation

Read these before implementing anything:

- [`PLANNING.md`](PLANNING.md) — canonical mission, constraints, vertical-slice method, milestones,
  and rules for using legacy code.
- [`docs/MIGRATION_MATRIX.md`](docs/MIGRATION_MATRIX.md) — living milestone/status and decision
  matrix. The filename is retained for stable links, although it now tracks vertical delivery.
- [`docs/decisions/0001-vertical-slice-restart.md`](docs/decisions/0001-vertical-slice-restart.md) —
  accepted decision explaining the reset.
- [`docs/LEGACY_PROTOCOL.md`](docs/LEGACY_PROTOCOL.md) — historical lobby/server protocol research;
  not a binding Neo compatibility contract.
- [`docs/GAME_ENGINE_CONTRACT.md`](docs/GAME_ENGINE_CONTRACT.md) — historical Spring/game boundary
  research; not a binding Neo contract.

## Repository terminology

- **Neo** or **ZkInfraNeo**: the new implementation developed on `main`.
- **Legacy** or **legacy server**: the .NET Framework implementation in
  `Zero-K-Infrastructure`.
- **Alpha**: the archived first modernization attempt on the `alpha` branch.

## Copying policy

Do not copy complete classes, entities, services, project layouts, or object graphs from legacy.
Exceptionally difficult functional algorithms may be reused only after their inputs, outputs, and
assumptions are understood and characterized. Reused algorithmic code must be isolated, attributed,
tested, and adapted to Neo-owned types.
