# josyn-jrp — JOSYN Remote Protocol Contracts

JRP (JOSYN Remote Protocol) is the cross-machine contract layer between the surface clients
and the platform-resident Gateway (ADR-033, ADR-032).

| Package | Concern |
|---------|---------|
| `JOSYN.Jrp.Launch` | `start-session` request/response — small, stable, core/orchestration |
| `JOSYN.Jrp.Surface` | Read queries + control commands — the dashboard/surface verbs |

A thin launch-only consumer (e.g. `JOSYN.Surface.SessionClient`) binds only `JOSYN.Jrp.Launch`
and never pulls in the dashboard contract.

See `decisions/ADR-033-surface-three-concerns.md` in `josyn-platform` for the full rationale.
