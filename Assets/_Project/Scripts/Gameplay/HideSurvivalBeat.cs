using LightShadow.Core;
using LightShadow.Enemy;
using LightShadow.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Gameplay
{
    // Pure state machine of the hide-and-seek beat: Nour is hidden while the
    // Shadow searches, and the search ends without finding her. No Unity types,
    // so the rules are covered by EditMode tests.
    //
    //   Search starts while she is hidden, or she slips into a spot during the
    //   search            -> armed.
    //   she leaves the spot, or Chase, or caught        -> disarmed (no reward).
    //   the Shadow leaves Search for anything but Chase while still armed
    //   and she is still hidden                          -> Survived (once).
    public class HideBeat
    {
        public enum Outcome { None, Survived, Failed }

        public bool Armed { get; private set; }
        public bool InSearch { get; private set; }
        public int Survivals { get; private set; }

        const int SearchState = (int)EnemyBehaviour.State.Search;
        const int ChaseState = (int)EnemyBehaviour.State.Chase;

        public Outcome OnEnemyState(int state, bool hidden)
        {
            if (state == SearchState)
            {
                InSearch = true;
                Armed = hidden;
                return Outcome.None;
            }
            bool wasSearching = InSearch;
            bool wasArmed = Armed;
            InSearch = false;
            Armed = false;
            if (!wasSearching) return Outcome.None;
            if (state == ChaseState) return wasArmed ? Outcome.Failed : Outcome.None;
            if (wasArmed && hidden)
            {
                Survivals++;
                return Outcome.Survived;
            }
            return Outcome.None;
        }

        // Called every frame (or on change) with the current hidden flag.
        public void OnHiddenChanged(bool hidden)
        {
            if (!InSearch) return;
            Armed = hidden;
        }

        public void OnCaught()
        {
            InSearch = false;
            Armed = false;
        }

        public void ResetRun()
        {
            InSearch = false;
            Armed = false;
            Survivals = 0;
        }

        // Meter reward after n survivals: the full bonus the first time, then
        // it tapers so hiding is a tool and not a farm. Never negative.
        public static float Reward(float bonus, int survivalNumber)
        {
            if (bonus <= 0f || float.IsNaN(bonus) || survivalNumber <= 0) return 0f;
            float factor = survivalNumber == 1 ? 1f : survivalNumber == 2 ? 0.75f : survivalNumber == 3 ? 0.5f : 0.25f;
            return bonus * factor;
        }
    }

    // Runtime wrapper: created in the School scene, listens to the Shadow's
    // state changes, polls the hidden flag, pays the reward and raises
    // GameEvents.HideSurvived (the audio cue router and any HUD can hook it).
    public class HideSurvivalBeat : MonoBehaviour
    {
        static HideSurvivalBeat instance;
        readonly HideBeat beat = new HideBeat();
        bool lastHidden;

        public static int SurvivalsThisRun => instance != null ? instance.beat.Survivals : 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook()
        {
            SceneManager.sceneLoaded += (scene, mode) => EnsureFor(scene);
            EnsureFor(SceneManager.GetActiveScene());
        }

        static void EnsureFor(Scene scene)
        {
            if (scene.name != SceneNames.School || instance != null) return;
            var go = new GameObject("HideSurvivalBeat");
            instance = go.AddComponent<HideSurvivalBeat>();
        }

        void OnEnable()
        {
            GameEvents.EnemyStateChanged += OnEnemyState;
            GameEvents.PlayerCaught += OnCaught;
        }

        void OnDisable()
        {
            GameEvents.EnemyStateChanged -= OnEnemyState;
            GameEvents.PlayerCaught -= OnCaught;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void Update()
        {
            bool hidden = HidingSystem.IsHidden;
            if (hidden == lastHidden) return;
            lastHidden = hidden;
            beat.OnHiddenChanged(hidden);
        }

        void OnCaught() { beat.OnCaught(); }

        void OnEnemyState(int state)
        {
            HideBeat.Outcome outcome = beat.OnEnemyState(state, HidingSystem.IsHidden);
            if (outcome != HideBeat.Outcome.Survived) return;

            GameManager gm = GameManager.Instance;
            float bonus = gm != null && gm.config != null ? gm.config.hideSurvivalMeterBonus : 12f;
            float reward = HideBeat.Reward(bonus, beat.Survivals);
            BrightIdeaMeter meter = gm != null ? gm.GetMeter() : null;
            if (meter != null && reward > 0f) meter.SetMeter(meter.Meter + reward);
            if (gm != null)
            {
                gm.ShowMessage(Localization.Current == GameLanguage.Arabic
                    ? "ابتعد الظل. بقيتِ هادئة. ضوؤك يقوى."
                    : "The Shadow moves on. You stayed quiet. Your light steadies.", 4f);
            }
            GameEvents.RaiseHideSurvived(beat.Survivals);
        }
    }
}
