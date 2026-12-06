## 2026-12-06 - Achievements: points, badges, trophies, levels (abdelraouf-agent)
- New `Contrib/Abdelraouf/Scripts/Achievements` (pure `AchievementTracker` + self-creating `AchievementHost`): scores the triggers the game already raises, grants 3 badges and 6 trophies, 5 named levels, HUD feedback in EN and AR, saved in the contrib blob. 16 EditMode tests, doc `Docs/contrib/abdelraouf/ACHIEVEMENTS.md` with a lecture-to-game map.
- Why: the course deck lists points, badges, trophies and levels as game elements, and the game had none.
- Unverified: not compiled in Unity, tests not run, HUD message length and Arabic wording not seen on screen, Arabic is AI-written and awaits native review. CI is the only signal.
- Size: about 485 lines of code and tests plus docs. Below the 5,000-line rule; not padded. Owner call whether to bundle it.
