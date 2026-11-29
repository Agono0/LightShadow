### 2026-11-29 — Coverage batch 3: ObjectPool and cinematic holds — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `ObjectPoolTests` (reuse, park state, double release, growth past the initial ring, destroyed instances, null tolerance) and `CinematicHoldTests` (hold times per shot, default hold). Test-only.
- What I changed myself: one line in `ObjectPool.PoolRoot` (play-mode guard).
- Teach-back check: The first CI run showed ObjectPool's pool root calls DontDestroyOnLoad, which throws outside play mode. One code change: it is now guarded with Application.isPlaying, so editor tools and EditMode tests can use the pool.
- Test result: pending CI. Not seen in the editor or on a device.
