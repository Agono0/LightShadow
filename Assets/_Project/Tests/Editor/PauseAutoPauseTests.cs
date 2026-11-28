using LightShadow.UI;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Auto-pause when the app loses focus: only while plain gameplay is
    // running, never stacked on a pause card, an overlay, a catch fade or the
    // escape.
    public class PauseAutoPauseTests
    {
        [Test]
        public void PlainGameplay_Pauses()
        {
            Assert.IsTrue(PauseMenu.ShouldAutoPause(false, false, false, false));
        }

        [Test]
        public void AlreadyOpen_OrOverlay_OrRespawn_OrEscape_DoesNotPause()
        {
            Assert.IsFalse(PauseMenu.ShouldAutoPause(true, false, false, false));
            Assert.IsFalse(PauseMenu.ShouldAutoPause(false, true, false, false));
            Assert.IsFalse(PauseMenu.ShouldAutoPause(false, false, true, false));
            Assert.IsFalse(PauseMenu.ShouldAutoPause(false, false, false, true));
        }
    }
}
