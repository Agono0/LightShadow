### 2026-11-29 — ExitGate, BatteryPickup and HideSpot tests — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `ExitGateAndPickupTests` (gate restore opens both leaves opposite ways and is idempotent, scan seam null-safety, pickup fallback charge, hide-spot registry and prompt). Test-only.
- What I changed myself: nothing.
- Teach-back check: tests that need no GameManager skip themselves if one is live in the run.
- Test result: pending CI. Not seen in the editor or on a device.
