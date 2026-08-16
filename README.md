# ZkInfraNeo
This repo contains the code for my rewrite of [Zero-K-Infrastructure](https://github.com/ZeroK-RTS/Zero-K-Infrastructure).

The new system is referred to as **ZkInfraNeo** or **Neo**. The .NET Framework reference system is
referred to as the **legacy server** or **legacy**.

## Project Documentation

Before contributing or making architectural changes, read:

- [`PLANNING.md`](PLANNING.md) for the project mission, fixed constraints, target layout, current
  state, technology direction, definitions of done, and phased roadmap.
- [`docs/LEGACY_PROTOCOL.md`](docs/LEGACY_PROTOCOL.md) for the unchanged-client TCP protocol,
  ContentService/API compatibility surface, server loops, and external process boundaries.
- [`docs/GAME_ENGINE_CONTRACT.md`](docs/GAME_ENGINE_CONTRACT.md) for Spring start data, Zero-K game
  modoptions/player keys, and game-to-host result events.
- [`docs/MIGRATION_MATRIX.md`](docs/MIGRATION_MATRIX.md) for the living legacy-to-target inventory,
  evidence-based status, unresolved decisions, and current work queue.

The project is currently in its domain-discovery and modernization phase. Several server, data,
and web files are legacy reference copies or scaffolds and should not be interpreted as completed
target architecture merely because they exist.

While the original repo is very mature and stable, with 2 decades of bug fixes and improvements, it is built on top of heavily outdated technologies and coding practices. This repo aims to modernize the infrastructure codebase, with a focus on modularity, performance, and scalability.

## Target Direction

- Build the new infrastructure on .NET 10.
- Organize the solution using Clean Architecture, DDD, and clear Presentation, Application,
  Domain, and Infrastructure boundaries.
- Keep domain models separate from database records, wire contracts, and web DTOs.
- Replace mutable global state with dependency injection and explicitly owned concurrent state.
- Use asynchronous, cancellable I/O throughout database, network, process, and HTTP boundaries.
- Use EF Core with PostgreSQL as a first-class persistence target.
- Support Linux and other practical development/deployment environments rather than requiring a
  Windows server.
- Preserve compatibility with the existing game client and modernize the website faithfully with
  Blazor and Tailwind CSS.

These are migration goals, not claims that every layer is already implemented. Consult the
migration matrix for evidence-based status.

## Notes

- Secrets must come from environment variables or an external secret provider and must not be
  stored in source control or general application tables.
- The target database schema will intentionally differ from the legacy schema. A repeatable,
  rehearsed migration tool is therefore a required deliverable before cutover.
