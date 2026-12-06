# Achievements: points, badges, trophies and levels (Package C6)

AI-prepared for Abdelraouf (Abdo1590). Not compiled in Unity and the tests were not run:
CI is the only signal. Nothing here was seen in the editor or on a device.

## Why

The Multimedia course ("Game Elements" and "Gameplay", lecture deck) lists the building
blocks of a game: Points, Badges (collected after a number of points), Trophies (awarded
for a behavioural goal), Level, Ranks, Status, Progression and Feedback. A search of
`Assets/_Project` for badge, trophy, achievement, leaderboard and rank found none of them
in the game (the Bright Idea Meter is a resource, not a score). This package adds them.

## What it does

`AchievementTracker` (pure rules) reads the trigger names the game already raises on
`GameTriggerBus` and keeps one score:

| Trigger | Points |
| --- | --- |
| `puzzle_solved:<id>` (once per id) | 100 |
| `fuse_restored` | 150 |
| `hide_survived` | 75 |
| `gate_powered` | 200 |
| `dawn` | 300 |
| `caught`, `hint_used:*` | 0 (counted for trophies only) |

- Level 1 to 5 from points (floors 0, 200, 500, 900, 1400), named in EN and AR.
- Badges at 300, 700 and 1200 points (lecture: badges follow a points threshold).
- Trophies for behaviour (lecture: trophies follow a behavioural goal): First Light (first puzzle),
  All Wings (seven puzzles), Hide and Seek (two searches survived), Fuse Keeper (three fuses),
  Self-Taught (gate powered with no hints), Untouchable (gate powered with no catches).
- Feedback: each badge, trophy and level-up shows a HUD message through `GameManager.ShowMessage`,
  EN or AR by the current language.
- Saved in the save's contrib blob under `abdelraouf.achievements` (`SaveSystem.SetContrib`),
  restored on load; bad or old JSON starts fresh.

`AchievementHost` self-creates in `02_School` after scene load, so no scene or builder edit.
No `Scripts/**`, `ProjectSettings`, `Packages` or `.github` file is touched.

## Tests

`Tests/Editor/AchievementTrackerTests.cs`: 16 EditMode tests (points, once-per-puzzle,
thresholds, levels, trophies, EN+AR text, JSON round trip, bad JSON, clamping, trigger
names against `TriggerCatalog`).

## Lecture to game map (read from code, not played)

| Lecture topic | In the game | Status |
| --- | --- | --- |
| Input: events and polling | Input is read by polling (`WasPressedThisFrame`, `ReadValue`) in about 8 controllers; no `performed +=` event callbacks found | Gap: polling only. Fixing it means touching `Scripts/Player` and `Scripts/UI`, which are the owner's lane |
| Graphics: lighting, shadows, blending animation | URP lighting, torch, danger post FX, animations | Present |
| Physics: Collider, Rigidbody | Rigidbody used in `PlayerPush`, `ThrowableProp`, doors; colliders widely | Present |
| AI / behaviour tree | Shadow is an `EnemyBehaviour` state machine (8 states) | Present (state machine, not a behaviour tree) |
| Sound | Mixer, adaptive music, cue router, captions | Present |
| Networking | Single player, none | Gap, out of scope for this game |
| Points, badges, trophies, levels, status, feedback | None before this package | Added here |
| Leaderboard, ranks | None; the game is single player | Gap (a local best-run board is possible later) |
| ARCS-V motivation | Not documented in the repo | Gap in docs only; mapping is the deck author's inference |
| Challenge, goals, rules, reward, story | Quiz challenge, side chapters, story "The Last Bell" | Present |
