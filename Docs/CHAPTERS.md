# LIGHT SHADOW — Chapter flow (three chapters, one school)

**Date:** 2026-12-10 · **Owner request:** "Make exit in chapter 1 navigate to chapter two" and
"و من الفصل التاني لي الفصل التالت" (and from chapter 2 into chapter 3).

## What a chapter is

The night is played in three chapters — the story's ACT I, II and III, and the three sheets the
owner approved on 2026-12-10. The school is **one continuous level** (`02_School`), so a chapter
is a stretch of that night, not a separate scene: crossing a boundary never reloads anything.

| # | Title | Covers | Exit (what ends it) |
|---|-------|--------|---------------------|
| 1 | `CHAPTER 1 · LOCKED IN` / `الفصل الأول · مقفولة جوه` | the entrance hall, her classroom, the library | the night's **first fuse box** comes back (any of the three) |
| 2 | `CHAPTER 2 · THE DARK WINGS` / `الفصل الثاني · الأجنحة الضلمة` | the lab, the garden, the optics bench, the assembly hall, the back stairs | the **second fuse box** comes back |
| 3 | `CHAPTER 3 · DAWN` / `الفصل الثالث · الفجر` | the staff room, the main hall fuse, the crank, the dawn run | the **main gate**: the crank, then walking out (`ExitGate` → `GameManager.Escape()` → `03_Ending`) |

The rule is one line: **chapter N is over when the night's Nth fuse box comes back**, and the
third chapter carries the last fuse and the gate. The fuse boxes can be restored in any order,
so the rule counts them rather than naming rooms - the card's purpose lines count too
("Two fuse boxes are still dark", "One fuse box left, then the gate"). `ChapterFlow.ChapterForFuses` holds it, so the
HUD, the save-slot label and the director can never disagree.

## What the player sees at a boundary

1. The card: the chapter's title over the line that says what the chapter is for, held for
   `GameConfig.chapterCardSeconds` (6 s).
2. The school bell (`SFX_SchoolBell`).
3. The objectives panel peeks for the same 6 s, now headed by the chapter's title.
4. An autosave, so a boundary is a place you can come back to.

A new night opens on chapter 1's card once the opening line has played
(`GameConfig.chapterOpeningDelaySeconds`). A run that starts with fuse boxes already restored
(a loaded save, or a dev skip) lines the chapter up silently and replays no card.

## What carries across

Nothing is torn down between chapters, so the player's state carries by construction: health,
inventory (cards, keys, medkits, fuses), torch charge and Bright Idea Meter, language, the
answers collected for the study recap, and the save itself. The chapter number is written into
the save as a contrib blob (`chapter`), and the fuse count is the floor on restore: a save that
says "chapter 1" but already holds two fuse boxes belongs to chapter 3.

Chapter 3's exit is the ending, unchanged: `ExitGate` → `GameManager.Escape()` → fade →
`03_Ending` (cinematic, dawn screen, recap). The chapter system never takes the ending's place,
and the chapter-1 checkpoint (`CheckpointManager`, lit zones) is untouched.

## Where it lives

- `Scripts/Core/ChapterFlow.cs` — `ChapterFlow` (titles, purpose line, exit line, fuse→chapter)
  and `ChapterProgress` (forward-only state, save JSON, damaged-blob tolerance).
- `Scripts/Gameplay/ChapterDirector.cs` — runtime director, created on scene load the same way
  `AssistDirector` is (no scene edit, no rebuild). Listens to `GameEvents.FuseRestored`, saves and
  restores through `SaveSystem.SaveCaptured/SaveApplied`, raises `GameEvents.ChapterStarted`.
- `Scripts/UI/HUDController.cs` — `ShowChapterCard`, and the chapter title as the first line of
  the objectives panel.
- `Scripts/UI/SaveSlotUI.cs` — the slot label's chapter now comes from the same table.
- `Scripts/Core/Localization.cs` — Arabic for the three titles and the three purpose lines.
- `Scripts/Core/GameConfig.cs` — `chapterCardSeconds`, `chapterOpeningDelaySeconds`.
- `Tests/Editor/ChapterFlowTests.cs` — the table, the card, the progress rules, save round trip,
  Arabic coverage, config defaults.

## Verify

CI (`test-editmode`) is the first run for the pure half. On a device or the editor:

1. New game → after the opening line, chapter 1's card and the bell.
2. Restore the **library** fuse → the card changes to chapter 2, the objectives header follows,
   health and inventory are unchanged, and an autosave exists.
3. Restore the **science lab** fuse → chapter 3's card.
4. Save and reload mid-chapter → no card replay, and the objectives header shows the chapter you
   are in.
5. Power the gate and walk out → the ending still plays exactly as before.

## Open question for the owner

"Chapter" here means a stretch of the one school level, which is what the code can support
without new scenes. If he wants each chapter to be its own loadable level (its own scene, its own
loading screen), that is a level-building job (new scenes through the SceneBuilder partials plus a
Unity rebuild), not a code-only change — worth confirming before anyone starts it.
