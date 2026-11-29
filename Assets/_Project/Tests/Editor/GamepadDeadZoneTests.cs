using LightShadow.Player;
using NUnit.Framework;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // GamepadInput had no tests. The stick maths is the part that can be wrong
    // without a pad in hand: drift inside the dead zone must be zero, full
    // deflection must stay at 1, and the direction must never change.
    // Not run in an editor by the author; CI test-editmode is the first run.
    public class GamepadDeadZoneTests
    {
        const float Dz = 0.15f;

        [Test]
        public void InsideDeadZone_IsZero()
        {
            Assert.AreEqual(Vector2.zero, GamepadInput.ApplyDeadZone(new Vector2(0.1f, 0.05f), Dz));
            Assert.AreEqual(Vector2.zero, GamepadInput.ApplyDeadZone(Vector2.zero, Dz));
            Assert.AreEqual(Vector2.zero, GamepadInput.ApplyDeadZone(new Vector2(Dz, 0f), Dz), "the edge itself is still dead");
        }

        [Test]
        public void FullDeflection_StaysAtOne()
        {
            Vector2 r = GamepadInput.ApplyDeadZone(new Vector2(1f, 0f), Dz);
            Assert.AreEqual(1f, r.magnitude, 0.0001f);
            Vector2 diagonal = GamepadInput.ApplyDeadZone(new Vector2(0.7071f, 0.7071f), Dz);
            Assert.AreEqual(1f, diagonal.magnitude, 0.001f);
        }

        [Test]
        public void JustOutside_StartsNearZero_NoJump()
        {
            Vector2 r = GamepadInput.ApplyDeadZone(new Vector2(Dz + 0.01f, 0f), Dz);
            Assert.Less(r.magnitude, 0.02f, "rescaling must remove the jump at the dead-zone edge");
            Assert.Greater(r.magnitude, 0f);
        }

        [Test]
        public void Direction_IsPreserved()
        {
            var raw = new Vector2(-0.6f, 0.3f);
            Vector2 r = GamepadInput.ApplyDeadZone(raw, Dz);
            Assert.AreEqual(raw.normalized.x, r.normalized.x, 0.0001f);
            Assert.AreEqual(raw.normalized.y, r.normalized.y, 0.0001f);
        }

        [Test]
        public void Magnitude_IsMonotonic()
        {
            float last = -1f;
            for (float m = 0f; m <= 1.0001f; m += 0.05f)
            {
                float now = GamepadInput.ApplyDeadZone(new Vector2(m, 0f), Dz).magnitude;
                Assert.GreaterOrEqual(now, last - 0.0001f, "stick response must never go backwards at " + m);
                last = now;
            }
        }

        [Test]
        public void OverRangeInput_IsClampedToOne()
        {
            Assert.AreEqual(1f, GamepadInput.ApplyDeadZone(new Vector2(1.4f, 0f), Dz).magnitude, 0.0001f);
        }

        [Test]
        public void SillyDeadZones_DoNotDivideByZero()
        {
            Vector2 r = GamepadInput.ApplyDeadZone(new Vector2(1f, 0f), 1f);
            Assert.IsFalse(float.IsNaN(r.x) || float.IsInfinity(r.x));
            Vector2 neg = GamepadInput.ApplyDeadZone(new Vector2(0.5f, 0f), -3f);
            Assert.AreEqual(0.5f, neg.magnitude, 0.0001f, "a negative dead zone behaves as none");
        }

        [Test]
        public void EnsureOn_ReusesTheComponent_AndIgnoresNull()
        {
            Assert.IsNull(GamepadInput.EnsureOn(null));
            var go = new GameObject("GamepadDeadZoneTests_Player");
            try
            {
                GamepadInput first = GamepadInput.EnsureOn(go);
                GamepadInput second = GamepadInput.EnsureOn(go);
                Assert.NotNull(first);
                Assert.AreSame(first, second);
                Assert.AreEqual(1, go.GetComponents<GamepadInput>().Length);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
