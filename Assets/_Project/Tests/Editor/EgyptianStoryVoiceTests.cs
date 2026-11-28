using LightShadow.Core;
using LightShadow.UI;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Egyptian-story pass guards (uncompiled until CI): recordings load from
    // the new VOEG root so the old, now-obsolete clips never voice new text,
    // and the synthetic narrator stays off by default.
    public class EgyptianStoryVoiceTests
    {
        [Test]
        public void VoiceRoot_IsTheNewFolder()
        {
            Assert.AreEqual("VOEG", VoiceoverPlayer.VoRoot);
        }

        [Test]
        public void SyntheticNarrator_IsOffByDefault()
        {
            Assert.IsFalse(StoryTeller.TtsEnabled);
        }

        [Test]
        public void EndingCinematic_StillHasFourteenLinesWithBothLanguages()
        {
            Assert.AreEqual(14, EndingCinematicController.Lines.Length);
            foreach (EndingCinematicController.EndingLine line in EndingCinematicController.Lines)
            {
                Assert.IsNotEmpty(line.en, line.nodeId);
                Assert.IsNotEmpty(line.ar, line.nodeId);
            }
        }
    }
}
