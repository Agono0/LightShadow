using System.Collections;
using LightShadow.Contrib.Abdelraouf.Hints;
using LightShadow.Core;
using LightShadow.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Gameplay
{
    // Pure rules of the adaptive assist: the game stays hard, but a player who
    // keeps getting struck at the same stretch gets a nudge instead of a wall.
    // Strikes are counted since the last checkpoint (a lit room); a checkpoint
    // resets them. Each step fires once per stretch.
    public class AssistRules
    {
        public enum Step { None, Offer, Help }

        public int Strikes { get; private set; }
        bool offered, helped;

        // offerAt/helpAt <= 0 turns the assist off; helpAt is forced above offerAt.
        public Step OnStrike(int offerAt, int helpAt)
        {
            Strikes++;
            if (offerAt <= 0) return Step.None;
            if (helpAt <= offerAt) helpAt = offerAt + 1;
            if (!helped && Strikes >= helpAt) { helped = true; offered = true; return Step.Help; }
            if (!offered && Strikes >= offerAt) { offered = true; return Step.Offer; }
            return Step.None;
        }

        public void OnCheckpoint()
        {
            Strikes = 0;
            offered = false;
            helped = false;
        }

        // The meter value after the help step: never lowers it, never above max.
        public static float ApplyFloor(float current, float max, float floorFraction)
        {
            if (max <= 0f || float.IsNaN(current) || float.IsNaN(floorFraction)) return current;
            float floor = Mathf.Clamp01(floorFraction) * max;
            return Mathf.Min(max, Mathf.Max(current, floor));
        }
    }

    // Runtime wrapper, created in the School scene (no scene edit).
    public class AssistDirector : MonoBehaviour
    {
        static AssistDirector instance;
        readonly AssistRules rules = new AssistRules();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            var go = new GameObject("AssistDirector");
            instance = go.AddComponent<AssistDirector>();
        }

        void OnEnable()
        {
            GameEvents.PlayerCaught += OnStrike;
            GameEvents.CheckpointReached += OnCheckpoint;
        }

        void OnDisable()
        {
            GameEvents.PlayerCaught -= OnStrike;
            GameEvents.CheckpointReached -= OnCheckpoint;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void OnCheckpoint(string label) { rules.OnCheckpoint(); }

        void OnStrike()
        {
            GameManager gm = GameManager.Instance;
            GameConfig cfg = gm != null ? gm.config : null;
            int offerAt = cfg != null ? cfg.assistOfferStrikes : 3;
            int helpAt = cfg != null ? cfg.assistHelpStrikes : 5;
            AssistRules.Step step = rules.OnStrike(offerAt, helpAt);
            if (step == AssistRules.Step.None) return;
            StartCoroutine(Deliver(step, cfg));
        }

        // Waits out the catch fade and the checkpoint wake so the message and
        // the meter change land on a visible, playable Nour.
        IEnumerator Deliver(AssistRules.Step step, GameConfig cfg)
        {
            yield return new WaitForSecondsRealtime(4f);
            GameManager gm = GameManager.Instance;
            if (gm == null) yield break;
            bool arabic = Localization.Current == GameLanguage.Arabic;
            if (step == AssistRules.Step.Offer)
            {
                gm.ShowMessage(arabic
                    ? "خذي نفسًا. الأضواء المحيطة آمنة، والأحاجي لها تلميحات."
                    : "Take a breath. Lit rooms are safe, and puzzles have hints.", 5f);
                GameEvents.RaiseAssistGiven(1);
                yield break;
            }
            BrightIdeaMeter meter = gm.GetMeter();
            if (meter != null)
            {
                float floor = cfg != null ? cfg.assistMeterFloor : 0.5f;
                meter.SetMeter(AssistRules.ApplyFloor(meter.Meter, meter.Max, floor));
            }
            if (HintService.Instance != null) HintService.Instance.RequestHint();
            gm.ShowMessage(arabic
                ? "ضوؤك يقوى قليلًا. لا بأس، حاولي مرة أخرى."
                : "Your light steadies. It's okay. Try again.", 5f);
            GameEvents.RaiseAssistGiven(2);
        }
    }
}
