### 2026-11-29 — Danger post-processing (horror lighting) — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `DangerPostFx` (runtime object in the School scene) and the pure `DangerPostModel`. A URP volume (priority 3) with film grain, chromatic fringe and a colour drain whose blend weight follows the smoothed Danger value (the same signal as music and scares): zero below 0.35, eased in, capped at 0.85, fades out faster than it rises, off after dawn starts. 10 tests.
- Agent design calls, flagged for the owner: the three look values (grain 0.45, chromatic 0.28, saturation -28), the 0.35 start and 0.85 cap, desktop only (mobile post cost is unmeasured), and a PlayerPrefs key `ls_danger_fx` (default on) with no settings row yet.
- Not verified: how it looks. Never seen in an editor; check that it does not fight the scene's own grain or the calm vignette.
- Test result: pending CI.
