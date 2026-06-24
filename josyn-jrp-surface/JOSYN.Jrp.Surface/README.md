# JOSYN.Jrp.Surface

Read queries and control commands for the JOSYN Remote Protocol (JRP) surface concern:
sessions, jobs, arguments, schedules, and errors — the dashboard/surface verbs.

Surface clients (`JOSYN.Surface.Cli`, `JOSYN.Surface.Web`) bind this package alongside
`JOSYN.Jrp.Launch`. Launch-only consumers (e.g. `JOSYN.Surface.SessionClient`) bind
only `JOSYN.Jrp.Launch` and never pull in this package (ADR-033 T-2).

**Package:** `JOSYN.Jrp.Surface`
