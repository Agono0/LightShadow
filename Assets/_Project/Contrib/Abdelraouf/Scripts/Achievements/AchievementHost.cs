using LightShadow.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LightShadow.Contrib.Abdelraouf.Achievements
{
    // Listens to GameTriggerBus, scores the moment through AchievementTracker,
    // shows a HUD message for each badge, trophy and level-up, and keeps the
    // progress in the save's contrib blob. Self-creates in the school scene, so
    // no scene edit is needed. A fresh load of the school (no saved blob)
    // starts at zero.
    public class AchievementHost : MonoBehaviour
    {
        const float MessageSeconds = 5f;
        const string SchoolScene = "02_School";

        static AchievementHost instance;
        readonly AchievementTracker tracker = new AchievementTracker();

        public static AchievementTracker Tracker { get { return instance != null ? instance.tracker : null; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Ensure()
        {
            if (instance != null || SceneManager.GetActiveScene().name != SchoolScene) return;
            var go = new GameObject("Contrib_Achievements");
            instance = go.AddComponent<AchievementHost>();
        }

        void OnEnable()
        {
            GameTriggerBus.Raised += OnTrigger;
            SaveSystem.SaveCaptured += OnSaveCaptured;
            SaveSystem.SaveApplied += OnSaveApplied;
        }

        void OnDisable()
        {
            GameTriggerBus.Raised -= OnTrigger;
            SaveSystem.SaveCaptured -= OnSaveCaptured;
            SaveSystem.SaveApplied -= OnSaveApplied;
        }

        void OnDestroy() { if (instance == this) instance = null; }

        void OnSaveCaptured(SaveSystem.SaveData data)
        {
            SaveSystem.SetContrib(data, AchievementTracker.SaveKey, tracker.ExportJson());
        }

        void OnSaveApplied(SaveSystem.SaveData data)
        {
            tracker.ImportJson(SaveSystem.GetContrib(data, AchievementTracker.SaveKey));
        }

        void OnTrigger(string fired)
        {
            int before = tracker.Level;
            var won = tracker.Record(fired);
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            bool ar = Localization.Current == GameLanguage.Arabic;
            foreach (Award a in won) gm.ShowMessage(AchievementTracker.Text(a, ar), MessageSeconds);
            if (tracker.Level > before)
            {
                string name = tracker.LevelName(ar);
                gm.ShowMessage(ar ? "المستوى " + tracker.Level + ": " + name : "Level " + tracker.Level + ": " + name, MessageSeconds);
            }
        }
    }
}
