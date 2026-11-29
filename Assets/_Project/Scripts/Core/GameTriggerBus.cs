using System;

namespace LightShadow.Core
{
    // One string per notable game moment ("puzzle_solved:lab_optics",
    // "hide_survived", "item_added:medkit", ...), raised by the audio cue router
    // after it turns a GameEvent into a trigger. Other data-driven systems (side
    // chapters) listen here instead of each re-subscribing to every GameEvent.
    // See Docs/AUDIO_CUE_ROUTER.md for the trigger names.
    public static class GameTriggerBus
    {
        public static event Action<string> Raised;

        public static void Raise(string trigger)
        {
            if (string.IsNullOrEmpty(trigger)) return;
            Raised?.Invoke(trigger);
        }
    }
}
