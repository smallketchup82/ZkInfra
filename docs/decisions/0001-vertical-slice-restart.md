# ADR 0001: Restart Neo with Vertical Slices

- Status: Accepted
- Date: 2026-08-15
- Decision owners: Project maintainer

## Context

Neo's first modernization attempt copied and adapted broad areas of the legacy server before a
complete capability worked. It produced many domain/data/server types but did not produce a clear,
maintainer-owned mental model of the running system. Database shapes and copied object boundaries
were influencing architecture before use cases established what Neo needed.

## Decision drivers

- The maintainer must understand and be able to explain the codebase.
- Progress should be measured by working behavior rather than migrated file counts.
- Architecture should respond to demonstrated needs.
- Difficult legacy algorithms must remain available without importing their surrounding design.
- The project needs a safe recovery point for prior work.

## Considered options

### Continue horizontal domain/database migration

Retain the extracted domain catalog and complete layers in sequence. This preserves visible work but
continues speculative placement and leaves long periods without executable feature feedback.

### Reset and build vertical slices

Archive the existing implementation, clear `main`, then implement one small observable capability
end to end. Introduce projects, layers, dependencies, and domain concepts only as slices need them.

## Decision

The current implementation is archived on `alpha` at commit `451eb42`. The new `main` retains only
planning and historical research documents.

Neo will be built through vertical slices. The first milestone is a successful, bounded, observable
client connection and handshake. It explicitly excludes database and unrelated domain work.

Backward compatibility is no longer assumed. A legacy behavior becomes a Neo requirement only
through a current milestone or accepted ADR.

Complete legacy classes, services, entities, and project layouts must not be copied. Narrow
functional algorithms may be reused after characterization and isolation from legacy state/I/O.

## Consequences

### Positive

- Each architectural element is connected to a working outcome.
- Feedback arrives through real boundaries early.
- The maintainer can build a mental model incrementally.
- Legacy database and object graphs no longer preselect Neo's model.
- The alpha archive keeps prior work recoverable.

### Negative

- Much extracted code is no longer present on `main`.
- Later capabilities may require deliberate rediscovery.
- Dropping automatic compatibility may require client changes or parallel operation.
- Some abstractions will be refactored as later slices expose new needs.

## Compatibility impact

No legacy client, protocol, database schema, route, or website behavior is promised by default.
Compatibility can be adopted narrowly with explicit tests and lifetime documentation.

## Validation

- `alpha` resolves to the archival implementation commit.
- `main` contains documentation but no implementation projects after the reset commit.
- Milestone 1 is not accepted until a real selected client connects, handshakes, and disconnects
  safely under the tests in `PLANNING.md`.
