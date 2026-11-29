using System;
using System.Collections.Generic;
using LightShadow.Enemy;
using LightShadow.Gameplay;
using LightShadow.Player;
using LightShadow.Systems;
using LightShadow.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Core
{
    // The conductor of the night: keeps score (fuse boxes, fragments, every
    // answered question), sets quiz difficulty, and handles the big beats -
    // restore, caught, gate powered, escape at dawn (Doc 4.3 / 4.4).
    public class GameManager : MonoBehaviour
    {
        // One answered (or skipped) question, kept for the study recap.
        public struct AnswerRecord
        {
            public QuestionData question;
            public int chosenIndex; // -1 means the timer ran out
            public bool correct;
        }

        public const int FuseTarget = 3;
        public const int FragmentTarget = 6;

        public static GameManager Instance { get; private set; }

        [Header("Wiring")]
        public GameConfig config;
        public Transform player;
        public EnemyBehaviour enemy;
        public HUDController hud;
        public QuizUIController quizUI;
        public RecapScreen recapScreen;
        public QuestionDatabase database;

        [Header("Audio")]
        public AudioClip caughtClip;

        public int FusesRestored { get; private set; }
        public int FragmentsCollected { get; private set; }
        public bool GatePowered { get; private set; }

        readonly List<AnswerRecord> answers = new List<AnswerRecord>();
        public List<AnswerRecord> Answers => answers;

        bool respawning;
        bool escaped;
        public bool HasEscaped { get { return escaped; } }

        // Doc 4.4: Act I recall -> Act II apply (one fuse) -> Act III mixed (all).
        public QuestionDifficulty CurrentDifficulty
        {
            get
            {
                if (FusesRestored >= FuseTarget) return QuestionDifficulty.ActIII;
                if (FusesRestored >= 1) return QuestionDifficulty.ActII;
                return QuestionDifficulty.ActI;
            }
        }

        public bool CanPowerGate => FusesRestored >= FuseTarget;

        void Awake()
        {
            Instance = this;
            SaveSystem.SaveCaptured += CaptureEnemyState;
            SaveSystem.SaveApplied += ApplyEnemyState;
            SaveSystem.SaveCaptured += CaptureAnswers;
            SaveSystem.SaveApplied += ApplyAnswers;
            // Gentle help for a player who has not progressed for minutes.
            if (GetComponent<StuckNudgeRunner>() == null) gameObject.AddComponent<StuckNudgeRunner>();
            if (config == null)
            {
                // So the game still runs if the asset was never assigned.
                config = ScriptableObject.CreateInstance<GameConfig>();
                Debug.LogWarning("LightShadow: no GameConfig assigned, using code defaults.");
            }
        }

        void OnDestroy()
        {
            SaveSystem.SaveCaptured -= CaptureEnemyState;
            SaveSystem.SaveApplied -= ApplyEnemyState;
            SaveSystem.SaveCaptured -= CaptureAnswers;
            SaveSystem.SaveApplied -= ApplyAnswers;
            if (Instance == this) Instance = null;
        }

        // Enemy state in saves: where the wraith was and how full the menace
        // gauge was. It comes back as a patrolling wraith at that spot, and
        // only when that spot is not on top of the player.
        void CaptureEnemyState(SaveSystem.SaveData data)
        {
            if (enemy == null) return;
            MenaceDirector menace = MenaceDirector.Instance;
            SaveSystem.SetContrib(data, EnemySaveState.Key, EnemySaveState.ToJson(
                enemy.transform.position, menace != null ? menace.Gauge : 0f, enemy.IsAggressive));
        }

        // Study recap and question history in saves: without them a loaded run
        // repeated questions and the recap lost everything answered before the save.
        [Serializable]
        class AnswerSave { public string q; public int chosen; public bool correct; }
        [Serializable]
        class AnswersBlob { public List<AnswerSave> answers = new List<AnswerSave>(); }
        const string AnswersKey = "answers";

        void CaptureAnswers(SaveSystem.SaveData data)
        {
            AnswersBlob blob = new AnswersBlob();
            for (int i = 0; i < answers.Count; i++)
            {
                if (answers[i].question == null) continue;
                blob.answers.Add(new AnswerSave { q = answers[i].question.name, chosen = answers[i].chosenIndex, correct = answers[i].correct });
            }
            SaveSystem.SetContrib(data, AnswersKey, JsonUtility.ToJson(blob));
        }

        void ApplyAnswers(SaveSystem.SaveData data)
        {
            string json = SaveSystem.GetContrib(data, AnswersKey);
            if (string.IsNullOrEmpty(json) || database == null) return;
            AnswersBlob blob = null;
            try { blob = JsonUtility.FromJson<AnswersBlob>(json); } catch (Exception) { blob = null; }
            if (blob == null || blob.answers == null) return;
            answers.Clear();
            for (int i = 0; i < blob.answers.Count; i++)
            {
                QuestionData question = database.FindByName(blob.answers[i].q);
                if (question == null) continue;
                database.MarkAsked(question.name);
                answers.Add(new AnswerRecord { question = question, chosenIndex = blob.answers[i].chosen, correct = blob.answers[i].correct });
            }
        }

        void ApplyEnemyState(SaveSystem.SaveData data)
        {
            EnemySaveState.Blob blob;
            if (enemy == null || player == null) return;
            if (!EnemySaveState.TryParse(SaveSystem.GetContrib(data, EnemySaveState.Key), out blob))
            {
                // Old save with no enemy blob: the scene spawn must still not sit on her.
                enemy.EnsureAwayFrom(player.position, EnemySaveState.MinPlayerDistance);
                return;
            }
            if (EnemySaveState.ShouldPlace(blob.Position, player.position)) enemy.PlaceFromSave(blob.Position);
            else enemy.EnsureAwayFrom(player.position, EnemySaveState.MinPlayerDistance); // refused spot: do not keep a spawn inside 10 m
            MenaceDirector menace = MenaceDirector.Instance;
            if (menace != null) menace.RestoreGauge(blob.gauge);
        }

        void Start()
        {


            // No background music anywhere (user decision 2026-11-27): stop whatever

            // looped in from the menu. Endings start their own one-shot afterwards.

            if (AudioManager.Instance != null) AudioManager.Instance.StopMusic();
            // A previous run may have been paused or slowed when the scene ended.
            Time.timeScale = 1f;
            // A restore applies before Start: keep the questions it marked as asked.
            bool restoring = SaveSystem.RestorePending | SaveSystem.ConsumeRestoredFlag();
            if (database != null && !restoring) database.ResetBag();
            if (hud != null) hud.RefreshObjectives();
            Debug.Log("[LightShadow] The night begins: Nour entered the school.");

            // Opening story beat: the stakes on the HUD while the narrator sets
            // the tone over the speakers. Only on a new night: loading a
            // save must not replay the intro.
            if (!restoring)
            {
                ShowMessage("The demolition crew comes at dawn. Restore the light. Carry her memories home.", 6f);

                // The narrator (Windows SAPI voice) opens the night once. Audio is
                // quiet enough not to hide the Shadow's cues; the option is offable
                // in Settings.
                StoryTeller.Speak(Localization.Tr(
                    "The school remembers her mother. Nour must carry what is precious out before dawn."), true);
            }
        }

        // ---- Small services other scripts call --------------------------------

        public void ShowMessage(string text, float seconds = 4f)
        {
            if (hud != null) hud.ShowMessage(text, seconds);
        }

        BrightIdeaMeter cachedMeter;

        // Cached after the first lookup; the meter lives on the player rig for
        // the whole scene, so one GetComponentInChildren per scene is enough.
        public BrightIdeaMeter GetMeter()
        {
            if (cachedMeter == null && player != null) cachedMeter = player.GetComponentInChildren<BrightIdeaMeter>();
            return cachedMeter;
        }

        // Used by fragments and memory flashes (meter + recap in one call).
        public void ApplyQuizResult(QuestionData question, int chosenIndex, bool correct)
        {
            BrightIdeaMeter meter = GetMeter();
            if (meter != null)
            {
                if (correct) meter.AddCorrect();
                else meter.AddWrong();
            }
            RecordAnswer(question, chosenIndex, correct);
            GameEvents.RaiseQuestionAnswered(correct);
        }

        // Doc 4.1: the study recap remembers every question of the run.
        public void RecordAnswer(QuestionData question, int chosenIndex, bool correct)
        {
            answers.Add(new AnswerRecord
            {
                question = question,
                chosenIndex = chosenIndex,
                correct = correct
            });
        }

        // ---- Story beats -------------------------------------------------------

        // P3 dev console: jump the run to the start of an act by restoring the
        // right number of fuse boxes (their lights come back on) and, for act
        // III, powering the gate. No UI, no save - a testing shortcut only.
        public void DevSkipToAct(int act)
        {
            act = Mathf.Clamp(act, 1, 3);
            int fuses = act == 1 ? 0 : act == 2 ? 1 : FuseTarget;

            FuseBox[] boxes = FindObjectsByType<FuseBox>(FindObjectsSortMode.None);
            for (int i = 0; i < boxes.Length && i < fuses; i++) boxes[i].RestoreFromSave();
            FusesRestored = Mathf.Max(FusesRestored, Mathf.Min(fuses, FuseTarget));

            if (act == 3 && !GatePowered)
            {
                ExitGate gate = FindFirstObjectByType<ExitGate>();
                if (gate != null) gate.PowerFromSave();
                GatePowered = true;
                if (enemy != null) enemy.SetAggressive(true);
            }

            if (hud != null) hud.RefreshObjectives();
            ShowMessage("DEV: skipped to act " + act, 3f);
        }

        // One line after every fuse box so the night always knows what is next.
        static readonly string[] FuseBeats =
        {
            "The library hums awake. Two fuse boxes are still dead.",
            "The staff room remembers her red pen. One fuse box left.",
            "The last fuse is alive. The gate crank is waiting.",
        };

        public void OnFuseRestored(string memoryFlash)
        {
            FusesRestored = Mathf.Min(FusesRestored + 1, FuseTarget);
            if (!string.IsNullOrEmpty(memoryFlash))
            {
                ShowMessage(memoryFlash, 4f);
                int beat = Mathf.Clamp(FusesRestored - 1, 0, FuseBeats.Length - 1);
                if (hud != null) hud.QueueMessage(FuseBeats[beat], 4.5f);
            }
            if (hud != null) { hud.RefreshObjectives(); hud.PeekObjectives(8f); } // show the next step
            GameEvents.RaiseFuseRestored(FusesRestored, FuseTarget);
        }

        public void OnFragmentCollected()
        {
            // The school holds one spare fragment (7 placed, 6 needed), so the
            // "all found" line plays only on the pickup that reaches the target.
            int before = FragmentsCollected;
            FragmentsCollected = Mathf.Min(FragmentsCollected + 1, FragmentTarget);
            if (before < FragmentTarget && FragmentsCollected == FragmentTarget)
            {
                ShowMessage("Every fragment is found. The memory box is full of her voice.", 5f);
            }
            if (hud != null) hud.RefreshObjectives();
            GameEvents.RaiseFragmentCollected(FragmentsCollected, FragmentTarget);
        }

        public void OnGatePowered()
        {
            GatePowered = true;
            // Doc 4.4: the Shadow follows Nour through the whole main hall at dawn.
            if (enemy != null) enemy.SetAggressive(true);
            ShowMessage("The gate is powered. Run.", 5f);
            StoryTeller.Speak(Localization.Tr(
                "The gate is powered. The Shadow is right behind you. Run for the dawn."), false);
            if (hud != null) hud.RefreshObjectives();
            GameEvents.RaiseGatePowered();
            // A powered gate is a milestone worth surviving: autosave it (D12).
            SaveSystem.Autosave();
        }

        // Escaping ends the run: fade to black, then 03_Ending shows the study recap.
        public void Escape()
        {
            if (escaped) return;
            escaped = true;

            // One final scripted angle while the fade runs; it no-ops harmlessly
            // if the cinematic rigs are missing (premium-pass Cinemachine shots).
            CinematicDirector.PlayShot(CinematicDirector.ShotGate);
            GameEvents.RaiseEscapeStarted();

            if (enemy != null) enemy.enabled = false;

            // The answer list must survive the scene change to 03_Ending.
            RunResults.CopyFrom(answers);

            if (hud != null) hud.FadeToBlack(2f, GoToEnding);
            else GoToEnding();
        }

        void GoToEnding()
        {
            // If the ending scene is missing (for example a developer pressed Play
            // directly in 02_School before running the scene builder), still show
            // the recap instead of breaking the run.
            if (Application.CanStreamedLevelBeLoaded(SceneNames.Ending))
            {
                SceneManager.LoadScene(SceneNames.Ending);
                return;
            }

            ShowRecap();
        }

        void ShowRecap()
        {
            if (recapScreen != null) recapScreen.Show(answers);
        }

        // Doc 4.3: caught -> quick fade, lose 15 meter, wake at the last lit checkpoint.
        // Two-hit health (user brief 2026-11-27): a strike costs half; the
        // second ends the run and Nour wakes at the chapter checkpoint at full
        // health. Rigs without PlayerHealth keep the old one-hit flow.
        // Returns true when Nour survived the strike, false when it ended the
        // run (or the strike was ignored because a respawn is already running).
        public bool EnemyHitPlayer()
        {
            if (respawning || escaped) return false;
            // Nour is locked in a story conversation: a catch now would cut the chain.
            // Report "survived" so the wraith retreats instead of freezing as if lethal.
            if (LightShadow.Story.StoryDirector.ConversationActive) return true;

            PlayerHealth health = player != null ? player.GetComponentInChildren<PlayerHealth>() : null;
            if (health == null)
            {
                CaughtPlayer();
                return false;
            }

            GameEvents.RaisePlayerCaught();
            // A PlayerCaught listener (Dawnless rule) may have started the escape.
            if (escaped) return false;

            // P3 haptics: the strike lands with a heavy buzz (Android only).
            LightShadow.Platform.HapticsService.Heavy();

            if (caughtClip == null) caughtClip = ProceduralSfx.Wrong;
            if (caughtClip != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(caughtClip);
            }

            BrightIdeaMeter meter = GetMeter();
            if (meter != null && config != null) meter.RemoveMeter(config.caughtMeterPenalty);

            if (health.ApplyHit())
            {
                // Survived: scare beat only, no respawn. The wraith withdraws
                // (EnemyBehaviour enters ForcedCooldown) so the second hit is
                // never free.
                if (hud != null) hud.ShowMessage("It struck her - she is barely standing. Find a medkit.", 4f);
                return true;
            }

            // Lethal: a slower, heavier fade than the old catch, then the
            // checkpoint wake restores her to full.
            respawning = true;
            if (hud != null) hud.FadeToBlack(2f, WakeAtCheckpoint);
            else WakeAtCheckpoint();
            return false;
        }

        // True during the catch fade and the checkpoint wake. Autosave skips it so a
        // save never stores the death position with one hit.
        public bool IsRespawning { get { return respawning; } }

        public void CaughtPlayer()
        {
            if (respawning || escaped) return;
            if (LightShadow.Story.StoryDirector.ConversationActive) return;
            respawning = true;
            if (quizUI != null) quizUI.Cancel(); // no post-mortem wrong answer
            GameEvents.RaisePlayerCaught();
            if (escaped) { respawning = false; return; }

            // P3 haptics: the catch lands with a heavy buzz (Android only).
            LightShadow.Platform.HapticsService.Heavy();

            if (caughtClip == null) caughtClip = ProceduralSfx.Wrong;
            if (caughtClip != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(caughtClip);
            }

            BrightIdeaMeter meter = GetMeter();
            if (meter != null && config != null) meter.RemoveMeter(config.caughtMeterPenalty);

            if (hud != null) hud.FadeToBlack(1f, WakeAtCheckpoint);
            else WakeAtCheckpoint();
        }

        void WakeAtCheckpoint()
        {
            if (quizUI != null) quizUI.Cancel();
            // Recovery: clear any hiding state the catch interrupted. A stale
            // IsHidden would blind the Shadow (EnemySight) and make the next E
            // hop teleport Nour back into the spot; idempotent with the
            // RespawnReset call below.
            HidingSystem.ResetState();
            ThrowableProp.ResetCarried();

            Transform spawn = CheckpointManager.Instance != null ? CheckpointManager.Instance.SpawnPoint : null;
            if (spawn != null && player != null)
            {
                // CharacterController fights direct moves; switch it off for the hop.
                CharacterController controller = player.GetComponent<CharacterController>();
                if (controller != null) controller.enabled = false;
                player.SetPositionAndRotation(spawn.position, spawn.rotation);
                if (controller != null) controller.enabled = true;
            }

            // Full rig reset: pitch, camera local pose, crouch state, input lock
            // and cursor. Without this the catch's cinematic could leave the
            // camera facing the Shadow and movement feeling reversed.
            PlayerController playerController = player != null ? player.GetComponent<PlayerController>() : null;
            if (playerController != null) playerController.RespawnReset();

            // Two-hit health: waking at the checkpoint restores her to full.
            PlayerHealth health = player != null ? player.GetComponentInChildren<PlayerHealth>() : null;
            if (health != null) health.ResetHealth();

            if (enemy != null) enemy.ResetToPatrol();

            if (hud != null)
            {
                hud.FadeIn(1f);
                string line = CheckpointManager.Instance != null ? CheckpointManager.Instance.ChalkLine : "";
                if (!string.IsNullOrEmpty(line)) hud.ShowMessage(line, 4f);
            }

            respawning = false;
        }

        // ---- Save restore (premium pass, D12) ---------------------------------
        // Called by SaveSystem.Restore after the right scene is live. What this
        // restores, honestly:
        //   - counts (fuses/fragments/gate), meter, battery, flashlight state
        //   - player position + yaw
        //   - the exact fuse boxes and fragments (by name, SaveIdentity) for new
        //     saves; saves made before that fall back to the first N found, where
        //     WHICH pickups come back may differ from the original run.
        //   - gate powered: the gate and the dawn chase light up again
        //   - NOT restored: quiz answer history for the recap (per-run data),
        //     the Shadow's exact position/state (it restarts from patrol)
        // Set by ApplyLoadedState (F5); CompleteRestore runs the escape once every
        // SaveApplied subscriber (story flags, puzzles) has the restored state,
        // so the ending is picked from the restored flags, not the old ones.
        bool escapeAfterRestore;

        public void CompleteRestore()
        {
            if (!escapeAfterRestore) return;
            escapeAfterRestore = false;
            Escape();
        }

        public void ApplyLoadedState(SaveSystem.SaveData data)
        {
            if (data == null) return;

            FusesRestored = Mathf.Clamp(data.fusesRestored, 0, FuseTarget);
            FragmentsCollected = Mathf.Clamp(data.fragmentsCollected, 0, FragmentTarget);
            GatePowered = data.gatePowered;

            // Restore by identity when the save carries it (new saves); older
            // saves fall back to "the first N found".
            SaveIdentity.Blob identity = SaveIdentity.Read(data);

            FuseBox[] boxes = FindObjectsByType<FuseBox>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            string[] boxNames = new string[boxes.Length];
            for (int i = 0; i < boxes.Length; i++) boxNames[i] = boxes[i].name;
            bool[] boxPick = SaveIdentity.SelectRestores(boxNames, identity != null ? identity.fuses : null, FusesRestored);
            for (int i = 0; i < boxes.Length; i++) if (boxPick[i]) boxes[i].RestoreFromSave();

            KnowledgeFragment[] fragments = FindObjectsByType<KnowledgeFragment>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            string[] fragNames = new string[fragments.Length];
            for (int i = 0; i < fragments.Length; i++) fragNames[i] = fragments[i].SaveId;
            bool[] fragPick = SaveIdentity.SelectRestores(fragNames, identity != null ? identity.fragments : null, FragmentsCollected);
            for (int i = 0; i < fragments.Length; i++) if (fragPick[i]) fragments[i].RestoreFromSave();

            MedkitPickup[] kits = FindObjectsByType<MedkitPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            string[] kitNames = new string[kits.Length];
            for (int i = 0; i < kits.Length; i++) kitNames[i] = kits[i].SaveId;
            bool oldCarried = !string.IsNullOrEmpty(data.inventoryJson) && data.inventoryJson.Contains("\"" + MedkitPickup.ItemId + "\"");
            bool[] kitPick = SaveIdentity.SelectMedkitRestores(kitNames, identity, oldCarried);
            for (int i = 0; i < kits.Length; i++) if (kitPick[i]) kits[i].RestoreFromSave();

            if (GatePowered)
            {
                ExitGate gate = FindFirstObjectByType<ExitGate>();
                if (gate != null) gate.PowerFromSave();
                if (enemy != null) enemy.SetAggressive(true);
            }

            BrightIdeaMeter meter = GetMeter();
            if (meter != null) meter.SetMeter(data.meterValue);

            if (player != null)
            {
                FlashlightBattery flashlight = player.GetComponentInChildren<FlashlightBattery>();
                if (flashlight != null) flashlight.RestoreBattery(data.batteryFraction, data.flashlightOn);

                // Same hop as the checkpoint wake: switch the capsule off for
                // the teleport so it does not fight the direct move.
                if (SaveSystem.HasUsablePosition(data))
                {
                    CharacterController controller = player.GetComponent<CharacterController>();
                    if (controller != null) controller.enabled = false;
                    Vector3 target = data.position;
                    Vector3 projected;
                    if (SaveSystem.TryProjectToNavMesh(target, 1.5f, out projected)) target = projected;
                    player.SetPositionAndRotation(target, Quaternion.Euler(0f, data.yaw, 0f));
                    if (controller != null) controller.enabled = true;
                }
                else
                {
                    Debug.LogWarning("[LightShadow] Saved position is not usable; the player stays at the spawn.");
                }
            }

            // F5: a save made inside the open exit zone must still finish the
            // run; the trigger will not refire for a player placed inside it.
            if (GatePowered)
            {
                Physics.SyncTransforms();
                ExitGate exitGate = FindFirstObjectByType<ExitGate>();
                if (exitGate != null && exitGate.Powered && exitGate.PlayerInsideEscapeZone()) escapeAfterRestore = true;
            }

            if (hud != null) hud.RefreshObjectives();
        }
    }
}
