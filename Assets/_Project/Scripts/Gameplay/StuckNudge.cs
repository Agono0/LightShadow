using LightShadow.Core;
using LightShadow.UI;
using UnityEngine;

namespace LightShadow.Gameplay
{
    // Stuck-player nudge. The Nov 28 playtest said "you don't make it clear how
    // to escape chapter 1". The objectives list answers that, but only when the
    // player opens it. This watches for a long stretch with no progress (a fuse,
    // a fragment, a solved puzzle, a new item, a checkpoint, the gate) and then
    // helps, gently and rarely:
    //   1st nudge  -> peek the objectives panel for a few seconds,
    //   later ones -> a chalk line with the next step that is actually open.
    // It never fires during a story conversation, a pause, a hide, or a chase,
    // and it stops after MaxNudges so it cannot nag.
    //
    // Design call made without the owner (flagged in the PR body, easy to
    // override): the thresholds below. Set FirstNudgeSeconds very high to
    // turn the feature off.
    public static class StuckNudge
    {
        public enum Action { None, PeekObjectives, SpeakNextStep }

        public const float FirstNudgeSeconds = 150f;   // 2.5 minutes without progress
        public const float RepeatSeconds = 240f;       // then every 4 minutes
        public const int MaxNudges = 6;

        // When is nudge number `given` (0-based) due, in idle seconds?
        public static float DueAt(int given)
        {
            return FirstNudgeSeconds + Mathf.Max(0, given) * RepeatSeconds;
        }

        // What to do now, given the idle time and how many nudges were already
        // given since the last progress. Pure so the schedule can be tested.
        public static Action Decide(float idleSeconds, int given)
        {
            if (given >= MaxNudges) return Action.None;
            if (idleSeconds < DueAt(given)) return Action.None;
            return given == 0 ? Action.PeekObjectives : Action.SpeakNextStep;
        }

        // English source line for the next open step. Reuses the objective
        // chain (already translated) so the nudge and the list never disagree:
        // fuse boxes first, then the gate step that is actually next, then the
        // escape once the gate is live.
        public static string NextStepTemplate(int fuses, int fuseTarget, int frags, int fragTarget,
            bool hasKey, bool wiringSolved, bool gatePowered)
        {
            string[] lines = HUDController.ObjectiveLines(fuses, fuseTarget, frags, fragTarget,
                hasKey, wiringSolved, gatePowered);
            if (gatePowered) return lines[3];
            if (fuses < fuseTarget) return lines[0];
            return lines[2];
        }
    }

    // Runtime half: counts idle time and applies StuckNudge.Decide. Created by
    // GameManager.Awake, lives and dies with it (one per school scene).
    public class StuckNudgeRunner : MonoBehaviour
    {
        float idle;
        int given;

        void OnEnable()
        {
            GameEvents.FragmentCollected += OnCountProgress;
            GameEvents.FuseRestored += OnCountProgress;
            GameEvents.GatePowered += OnProgress;
            GameEvents.PuzzleSolved += OnIdProgress;
            GameEvents.CheckpointReached += OnIdProgress;
            Inventory.ItemAdded += OnIdProgress;
        }

        void OnDisable()
        {
            GameEvents.FragmentCollected -= OnCountProgress;
            GameEvents.FuseRestored -= OnCountProgress;
            GameEvents.GatePowered -= OnProgress;
            GameEvents.PuzzleSolved -= OnIdProgress;
            GameEvents.CheckpointReached -= OnIdProgress;
            Inventory.ItemAdded -= OnIdProgress;
        }

        void OnProgress() { Reset(); }
        void OnCountProgress(int a, int b) { Reset(); }
        void OnIdProgress(string id) { Reset(); }

        public void Reset()
        {
            idle = 0f;
            given = 0;
        }

        public float IdleSeconds => idle;
        public int NudgesGiven => given;

        void Update()
        {
            if (!CanCount()) return;

            idle += Time.deltaTime;
            StuckNudge.Action action = StuckNudge.Decide(idle, given);
            if (action == StuckNudge.Action.None) return;

            GameManager gm = GameManager.Instance;
            given++;
            if (action == StuckNudge.Action.PeekObjectives)
            {
                if (gm.hud != null) gm.hud.PeekObjectives(8f);
                return;
            }

            bool hasKey = Inventory.Has("master_key")
                || (PuzzleManager.Instance != null && PuzzleManager.Instance.IsSolved("Puzzle_MapLocker"));
            ExitGate gate = FindFirstObjectByType<ExitGate>();
            bool wiringSolved = gate != null && gate.circuitPuzzle != null && gate.circuitPuzzle.Solved;
            string template = StuckNudge.NextStepTemplate(gm.FusesRestored, GameManager.FuseTarget,
                gm.FragmentsCollected, GameManager.FragmentTarget, hasKey, wiringSolved, gm.GatePowered);
            gm.ShowMessage(Localization.Format(template, gm.FusesRestored, GameManager.FuseTarget), 6f);
        }

        // Idle time only counts while the player is actually playing.
        static bool CanCount()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || gm.HasEscaped) return false;
            if (Time.timeScale <= 0.01f) return false;                              // paused
            if (LightShadow.Story.StoryDirector.ConversationActive) return false;   // talking
            if (LightShadow.Player.HidingSystem.IsHidden) return false;             // hiding
            if (gm.enemy != null && gm.enemy.IsAggressive) return false;            // being chased
            return true;
        }
    }
}
