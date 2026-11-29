### 2026-11-29 — Credits synced to the asset registry — Ag (with Claude)
- Tool used: Claude (task agent, repo work through PRs)
- What AI provided: `Art/pipeline/gen_credits_authors.py` regenerates a "Registry authors" section of `Docs/CREDITS.md` (about 30 authors, with their assets) from `Docs/ASSET_LICENSES.md`; `CreditsRegistryTests` fails if a registry author is missing from the credits or a CC-BY entry loses its license line.
- Why: about 60 of 77 registry rows (the Nov 27 SFX/model/texture waves) were not in the in-game credits. Licence audit: every registry row is CC0 except tcarisland and Kevin MacLeod (CC-BY 3.0), both already credited.
- Left out on purpose: procedural/original rows credited to the agent.
- Test result: pending CI. The in-game screen reads the file at scene-build time; not seen in the editor.
