# Open design questions: agent decisions (2026-11-29)

Ag has not answered these. On 2026-11-29 the task agent was told to decide each one
itself, record it, and flag it for Ag to override. Rule used: nothing here has been
seen in the editor or on a device, so no gameplay-feel number changes before the first
real playtest of `v0.1-playtest`. Each decision keeps today's behaviour and says what
to change if Ag wants otherwise. Ag's word overrides every line.

| Question | Decision | Why | To override |
| --- | --- | --- | --- |
| Spare seventh fragment | No. Stay at six. | Story graph "The Last Bell", save data and the objective chain are built around six. A seventh adds content that cannot be playtested blind. | Raise `GameManager.FragmentTarget` and add a seventh `KnowledgeFragment` through the SceneBuilder partial. |
| Batteries in the inventory | No. Batteries stay in-world pickups that charge the torch at once (`batteryPickupFraction` 0.5). | One carried medkit is already the inventory rule; a second carried item changes the economy. | Make `BatteryPickup` add an inventory item, with a use handler in `InventoryUseHandlers`. |
| Torch starts off | Keep current start state. | Unseen; Ag's playtest feedback did not complain about it. | Flip the initial state in the flashlight component. |
| Silent calm ambience | Keep. Calm stays nearly silent by design (`DangerModel` gain map, long gaps in `AmbientHorrorEvents`). | Matches the dark, tense brief; the audio mix needs ears. | Raise the calm gains in `DangerModel`. |
| Meter drain pace | Keep `meterDrainPerSecond` 0.5 (100-point meter, start 60). | Tuned with Ag's feedback on 2026-11-28; no new data. | Edit `GameConfig.meterDrainPerSecond`. |
| Torch tuning | Keep range 8..22 m, intensity 8..20 (tuned in the editor 2026-11-28 to Ag's brief). | Ag tuned it himself. | Edit `GameConfig.lightRadius*` and `lightIntensity*`. |

`ConfigDecisionsTests` pins the numbers above, so a change has to be deliberate.
