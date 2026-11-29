using System;
using LightShadow.Enemy;

namespace LightShadow.Audio
{
    // The trigger names the game can raise on GameTriggerBus (see
    // AudioCueRouter), as patterns: "prefix:*" stands for any id after the
    // colon. Data files (cue table, toasts, side chapters) are checked against
    // this list in EditMode tests, so a typo in a JSON rule fails CI instead
    // of silently never firing. Keep it in step with AudioCueRouter.
    public static class TriggerCatalog
    {
        public static readonly string[] Known =
        {
            "puzzle_solved:*", "puzzle_failed:*", "hint_used:*",  // plus enemy_state:<EnemyBehaviour.State name>
            "menace_high", "menace_calm",
            "caught", "fuse_restored", "gate_powered", "dawn",
            "hide_survived", "assist_given:*", "item_added:*", "chapter_done:*",
        };

        // True when a data rule's trigger can be raised: it is either a known
        // pattern, an exact instance of one ("item_added:medkit"), or a
        // wildcard narrower than a known one ("item_added:*").
        public static bool IsKnown(string trigger)
        {
            if (string.IsNullOrEmpty(trigger)) return false;
            const string enemyPrefix = "enemy_state:";
            if (trigger.StartsWith(enemyPrefix, StringComparison.Ordinal))
                return Array.IndexOf(Enum.GetNames(typeof(EnemyBehaviour.State)), trigger.Substring(enemyPrefix.Length)) >= 0;
            foreach (string k in Known)
            {
                if (k == trigger) return true;
                if (!k.EndsWith(":*")) continue;
                string prefix = k.Substring(0, k.Length - 1);
                if (trigger.StartsWith(prefix, StringComparison.Ordinal) && trigger.Length > prefix.Length) return true;
            }
            return false;
        }
    }
}
