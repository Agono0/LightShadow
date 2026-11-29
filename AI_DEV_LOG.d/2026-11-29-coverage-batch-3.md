### 2026-11-29 — Coverage batch 3: ObjectPool and cinematic holds — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `ObjectPoolTests` (reuse, park state, double release, growth past the initial ring, destroyed instances, null tolerance) and `CinematicHoldTests` (hold times per shot, default hold). Test-only.
- What I changed myself: nothing.
- Teach-back check: ObjectPool's pool root calls DontDestroyOnLoad, so the fixture ignores failing log messages in EditMode and restores the setting afterwards.
- Test result: pending CI. Not seen in the editor or on a device.
