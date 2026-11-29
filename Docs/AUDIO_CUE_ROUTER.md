# Audio cue router (data-driven voice and SFX hooks)

Code: `Scripts/Audio/AudioCueTable.cs` (table, matching, cooldown gate, menace hysteresis)
and `Scripts/Audio/AudioCueRouter.cs` (subscribes to `GameEvents`, plays the cues).
It is created at runtime in the School scene, so no scene edit is involved.

## How a cue plays

1. A game event becomes a trigger string (see below).
2. Every rule whose trigger matches (exact, then `prefix:*`) is tried in table order.
3. A rule fires if its cooldown has passed and its chance roll succeeds.
4. `sfx` rules call `Sfx.Play(id)` (silent if the id is not in the registry).
   `voice` rules call `VoiceoverPlayer.Play(id)` only if the clip exists for the
   current language (`VoiceoverPlayer.Has`), nothing else is speaking, and no
   other voice cue already played for the same event. The narrator setting is respected.

## Triggers

| Trigger | Raised by |
| --- | --- |
| `puzzle_solved:<id>` / `puzzle_solved:*` | `GameEvents.PuzzleSolved` |
| `puzzle_failed:*` | `GameEvents.PuzzleFailed` |
| `hint_used:*` | `GameEvents.PuzzleHintUsed` |
| `enemy_state:<State>` | `GameEvents.EnemyStateChanged` (Patrol, Stalk, Chase, Repelled, Investigate, ForcedCooldown, Search, Ambush) |
| `menace_high` / `menace_calm` | menace gauge crossing 70% up / 40% down (hysteresis) |
| `caught`, `fuse_restored`, `gate_powered`, `dawn` | matching `GameEvents` |
| `hide_survived` | `GameEvents.HideSurvived` (survived a whole Shadow search while hidden) |
| `item_added:<itemId>` | `Inventory.ItemAdded` |
| `assist_given:<level>` | `GameEvents.AssistGiven` (1 = message, 2 = meter floor and hint) |

## Changing the table without code

Put a JSON file at `Assets/_Project/Resources/AudioCues/audio_cues.json` (plus its
`.meta`) with the same shape as `AudioCueTable.DefaultJson`. It replaces the default
table. Invalid rules are dropped; if nothing valid is left the default is used.
Rule fields: `trigger`, `kind` (`sfx` or `voice`), `id`, `count` (sfx family size),
`volume`, `cooldown` (seconds), `chance` (0-1; list it, a missing chance reads as 0).

## Voice lines to record or generate

Files go to `Resources/VOEG/AR/<id>.ogg` and `Resources/VOEG/EN/<id>.ogg`. Until a file
exists the cue is skipped silently. Lines are short, in Nour's whispered voice.

| id | trigger | English | Arabic |
| --- | --- | --- | --- |
| VO_Cue_PuzzleSolved | puzzle solved | It clicked. One more piece. | تمام، فُتحت. قطعة أخرى. |
| VO_Cue_PuzzleFailed | wrong move | Quiet. Don't let it hear me. | هدوء. لا تدعيه يسمعني. |
| VO_Cue_HintUsed | hint shown | Think. What did I miss? | فكّري. ماذا فاتني؟ |
| VO_Cue_ChaseStart | chase starts | It saw me. Run! | رآني. اركضي! |
| VO_Cue_ShadowSearching | enemy searching | It's looking for me. Stay low. | يبحث عني. ابقي منخفضة. |
| VO_Cue_ShadowRepelled | beam repels it | Back. Stay back. | ابتعد. ابتعد عني. |
| VO_Cue_MenaceHigh | menace high | It's close. I can feel it. | إنه قريب. أشعر به. |
| VO_Cue_MenaceCalm | menace calm again | It went quiet. For now. | هدأ كل شيء. الآن فقط. |
| VO_Cue_Caught | caught | No, not again... | لا، ليس مرة أخرى... |
| VO_Cue_FuseRestored | fuse restored | Power's coming back. | عادت الكهرباء. |
| VO_Cue_GatePowered | gate powered | The gate is alive. Go. | البوابة تعمل. هيا. |
| VO_Cue_HideSurvived | survived a search | It's gone. Breathe. | ذهب. تنفّسي. |
| VO_Cue_FoundMedkit | picked up a medkit | A medkit. Thank goodness. | حقيبة إسعاف. الحمد لله. |
| VO_Cue_FoundMasterKey | picked up the master key | The master key. | المفتاح الرئيسي. |
| VO_Cue_AssistHelp | assist step 2 | Okay. Okay. Again. | حسنًا. حسنًا. مرة أخرى. |
| VO_Cue_Dawn | dawn starts | Light. Almost out. | ضوء. أوشكتُ على الخروج. |

The wording is a draft by the agent for the owner to rewrite; Arabic is the shipped
voice language (English is subtitle-only, per the current story pass).
