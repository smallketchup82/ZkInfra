# Chobby Runtime

This directory contains feature-neutral machinery for the selected Chobby protocol. Capability
contracts and adapters belong beside their feature under `Adapters/Chobby/<Capability>`, not here.

| Folder | Responsibility |
|---|---|
| `Composition` | Discovers the bounded protocol type set and registers the runtime with DI. |
| `Connection` | Bridges one framed TCP connection to Chobby initialization, dispatch, and typed responses. |
| `Dispatch` | Builds the immutable command catalog, resolves adapters and validators, and dispatches typed client messages. |
| `Messages` | Defines the direction markers and command attribute shared by all Chobby wire contracts. |
| `Wire` | Separates command/payload bytes and serializes typed server messages into exact bounded frames. |

All runtime types keep the cohesive `Zk.Server.Adapters.Chobby.Runtime` namespace even though their
files are grouped by responsibility. The folders improve navigation without turning internal
implementation categories into additional namespace boundaries.
