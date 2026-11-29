using LightShadow.Player;
using NUnit.Framework;

namespace LightShadow.Tests.Editor
{
    // Kind is serialized by integer into the built scene, so new kinds must be
    // appended. Never run in an editor by the author; CI is the first run.
    public class TouchButtonKindTests
    {
        [Test]
        public void ExistingKinds_KeepTheirSerializedValues()
        {
            Assert.AreEqual(0, (int)TouchButton.Kind.SprintHold);
            Assert.AreEqual(1, (int)TouchButton.Kind.CrouchToggle);
            Assert.AreEqual(2, (int)TouchButton.Kind.Flashlight);
            Assert.AreEqual(3, (int)TouchButton.Kind.Interact);
            Assert.AreEqual(4, (int)TouchButton.Kind.Pause);
            Assert.AreEqual(5, (int)TouchButton.Kind.Objectives);
            Assert.AreEqual(6, (int)TouchButton.Kind.CrankHold);
            Assert.AreEqual(7, (int)TouchButton.Kind.BreathHold);
            Assert.AreEqual(8, (int)TouchButton.Kind.Medkit);
            Assert.AreEqual(9, (int)TouchButton.Kind.Throw);
            Assert.AreEqual(10, (int)TouchButton.Kind.Inventory);
        }

        [Test]
        public void Hint_IsAppendedLast()
        {
            Assert.AreEqual(11, (int)TouchButton.Kind.Hint);
            Assert.AreEqual(12, System.Enum.GetValues(typeof(TouchButton.Kind)).Length);
        }
    }
}
