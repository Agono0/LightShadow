# LIGHT SHADOW — Playtest checklist (v0.1-playtest)

Written 2026-11-29 for whoever installs the `v0.1-playtest` pre-release
(https://github.com/Agono0/LightShadow/releases/tag/v0.1-playtest). The build is from main
`6d02982`, so it does **not** include the later fixes (#135 bug hunt, #136 auto-pause, #137).
Nobody has looked at this game in the editor or on a device since the Egyptian story rewrite,
so everything below is a thing to check, not a thing known to work. Write down what you see:
screenshots and the time are worth more than "felt wrong".

Assets: `LightShadow-windows.zip`, `LightShadow-arm64-v8a.apk` (most phones),
`LightShadow-armeabi-v7a.apk` (older 32-bit phones).

## Controls (from the source)

| Action | Keyboard and mouse | Phone button |
|---|---|---|
| Move | W A S D | left joystick |
| Look | mouse | drag on the right half of the screen |
| Sprint / crouch | hold Left Shift / hold Left Ctrl | RUN / CROUCH |
| Interact | E | E |
| Torch on/off | F | LIGHT |
| Charge the torch | hold F and move the mouse in circles | CRANK (hold and swipe in circles) |
| Banish the Shadow | hold right mouse with the beam on it | long-press LIGHT |
| Hold your breath (hiding) | hold Space | BREATH |
| Throw a carried prop | F | THROW |
| Medkit | M | MEDKIT |
| Inventory | I | BAG |
| Objectives peek | Tab | TASKS |
| Pause | Esc | II |
| Quiz answer | 1 2 3 4 | tap |
| Puzzle hint | H (inside a puzzle) | hint button |
| Skip dialogue text | hold Space | hold on the text |

A gamepad also works (Start pauses, A interacts, hold Y to banish).

## 1. First five minutes

- [ ] The game starts at the main menu, in the language you expect. Switch EN and AR: no
      broken or reversed Arabic, no empty boxes (missing glyphs) anywhere.
- [ ] New Game plays the opening beat. Does the first line show, and does the Arabic voice
      play with it? The voice is Gemini TTS, so judge the accent and the pacing.
- [ ] You can move, look, sprint and crouch. Touch: the joystick and look area do not fight
      each other and the look area does not die after a finger drops.
- [ ] The map is dark. Only the torch and decorations light it. If a whole room is lit by
      something that is not the torch or a decoration, note which room.
- [ ] The torch drains and can be cranked. The battery bar matches what you see.

## 2. Story and voice

- [ ] All seven riddle cards can be found, one per area, and each shows its text. Read
      them in order: they should spell the mother's last message
      ("What you learn is a lamp" through "Keep the light on for the ones who come after").
- [ ] Each fuse box restoration plays a memory beat and then closes with an autosave.
- [ ] A dialogue never plays twice in one run, and a choice never leads to a silent dead end.
- [ ] Voice and subtitle match for every line you hear. Note any line that is silent, any
      clip that plays over the wrong line, and any line that cuts off early.
- [ ] While a dialogue is open the Shadow cannot hurt you (this was added after the tag).
      In the tagged build it can: if you are caught mid-dialogue, note whether the rest of
      the dialogue is lost.
- [ ] The Shadow's name in the text is المنسي (Arabic) and "The Forgotten" (English).

## 3. The Shadow

- [ ] It patrols, notices the torch and you, chases, and loses you when you hide.
- [ ] Hiding: enter a hide spot, hold your breath, and it does not extract you unless it
      watched you go in.
- [ ] A lit zone stops it. A banish (hold the beam on it) makes it retreat for a while.
- [ ] Two hits end the run at the last checkpoint with full health. Does the fade feel fair?
- [ ] Dawn: after the gate is powered the lamps rise over a couple of seconds, the chase
      gets harder, and two catches after dawn give the Dawnless ending.

## 4. Puzzles

For each: can it be solved, does a wrong move cost the meter, does the hint help, does the
key or battery reward appear, and is the solved state still there after Continue.

- [ ] Chalkboard cipher (drawer and battery)
- [ ] Catalogue sort (tray and battery)
- [ ] First-aid order (drawer and battery)
- [ ] Map locker (master key)
- [ ] Optics bench (drawer and battery)
- [ ] Stage lights (hatch and battery)
- [ ] Gate circuit (the finale board, only after all three fuse boxes)
- [ ] Doors: they are double doors and need keys. A key is used up or kept as designed.

## 5. Save, quit and Continue

- [ ] Save, quit to the menu, Continue: position, solved puzzles, collected cards, fuses,
      batteries and the story flags are all back.
- [ ] Phone: press Home in the middle of play and come back. Tagged build: it autosaves.
      Later build: the pause card also opens by itself.
- [ ] Continue after saving inside the open exit zone finishes the run.

## 6. Endings

Play to each ending if you can: Full Recovery (all six cards, good quiz accuracy, the
confrontation), Partial Memory, Hollow Escape, Dawnless. For each, check the cinematic lines
(14 of them), the voice, the text on screen and that the credits and menu work afterwards.

## 7. Phone only

- [ ] The HUD is not cut off by the notch or the corners.
- [ ] Frame rate: note the phone model and whether it holds a steady feel. Play 15 minutes:
      does it get hot or stutter?
- [ ] Audio: is the voice louder than the music and the Shadow? Is anything painfully loud?

## What to send back

Phone or PC model, build asset name, language, the minute it happened, a screenshot or a
short screen recording, and what you expected. One problem per message.
