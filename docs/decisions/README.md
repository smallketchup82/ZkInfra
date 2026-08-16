# Architecture Decision Records

Use this directory for decisions that change project-wide structure, dependencies, compatibility,
data modeling, concurrency, deployment, or security.

Name records sequentially:

```text
0001-strongly-typed-id-strategy.md
0002-application-messaging-and-mediatr.md
0003-runtime-state-ownership.md
```

Use this template:

```markdown
# ADR NNNN: Decision title

- Status: Proposed | Accepted | Superseded | Rejected
- Date: YYYY-MM-DD
- Decision owners: names or project role
- Supersedes: ADR link, if any

## Context

What problem must be solved? Which constraints and verified facts matter?

## Decision drivers

- Driver one
- Driver two

## Considered options

### Option A

Description, advantages, disadvantages, risks.

### Option B

Description, advantages, disadvantages, risks.

## Decision

The selected option and the precise scope of the decision.

## Consequences

Positive, negative, operational, migration, and testing consequences.

## Compatibility impact

Effect on the legacy client, website routes, stored data, and deployments.

## Validation

Tests, benchmarks, spikes, or migration rehearsals required to confirm the decision.
```

An ADR records a decision; it does not replace implementation documentation. Update
[`../../PLANNING.md`](../../PLANNING.md) and [`../MIGRATION_MATRIX.md`](../MIGRATION_MATRIX.md) when
an accepted ADR changes their stated architecture or status.
