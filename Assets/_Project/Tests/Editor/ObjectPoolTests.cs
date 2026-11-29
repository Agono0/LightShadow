using System.Collections.Generic;
using LightShadow.Systems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LightShadow.Tests.Editor
{
    // ObjectPool: reuse, park/unpark state, double-release safety (an instance
    // handed to two callers is the bug the audit guarded against), capacity
    // growth past the initial ring, and null tolerance. The pool root calls
    // DontDestroyOnLoad, which Unity complains about in EditMode, so failing
    // log messages are ignored for this fixture only.
    public class ObjectPoolTests
    {
        readonly List<GameObject> spawned = new List<GameObject>();
        bool ignoreBefore;
        Light prefab;

        [SetUp]
        public void SetUp()
        {
            ignoreBefore = LogAssert.ignoreFailingMessages;
            LogAssert.ignoreFailingMessages = true;
            GameObject go = new GameObject("PoolPrefab" + spawned.Count);
            spawned.Add(go);
            prefab = go.AddComponent<Light>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in spawned) if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
            LogAssert.ignoreFailingMessages = ignoreBefore;
        }

        Light Get() { Light l = ObjectPool.Get(prefab); spawned.Add(l.gameObject); return l; }

        [Test]
        public void Get_ReturnsAnActiveCloneNotThePrefab()
        {
            Light a = Get();
            Assert.IsNotNull(a);
            Assert.AreNotSame(prefab, a);
            Assert.IsTrue(a.gameObject.activeSelf);
        }

        [Test]
        public void Get_AppliesPositionRotationAndParent()
        {
            GameObject parent = new GameObject("PoolParent");
            spawned.Add(parent);
            Light l = ObjectPool.Get(prefab, new Vector3(1f, 2f, 3f), Quaternion.Euler(0f, 90f, 0f), parent.transform);
            spawned.Add(l.gameObject);
            Assert.AreSame(parent.transform, l.transform.parent);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), l.transform.position);
            Assert.AreEqual(90f, l.transform.rotation.eulerAngles.y, 0.01f);
        }

        [Test]
        public void Release_DeactivatesAndParksUnderThePoolRoot()
        {
            Light a = Get();
            ObjectPool.Release(a);
            Assert.IsFalse(a.gameObject.activeSelf);
            Assert.IsTrue(a.transform.IsChildOf(ObjectPool.Root));
        }

        [Test]
        public void ReleasedInstance_IsReusedByTheNextGet()
        {
            Light a = Get();
            ObjectPool.Release(a);
            Light b = ObjectPool.Get(prefab);
            Assert.AreSame(a, b);
            Assert.IsTrue(b.gameObject.activeSelf);
        }

        [Test]
        public void DoubleRelease_NeverHandsTheSameInstanceToTwoCallers()
        {
            Light a = Get();
            ObjectPool.Release(a);
            ObjectPool.Release(a);
            Light first = ObjectPool.Get(prefab);
            Light second = ObjectPool.Get(prefab);
            spawned.Add(second.gameObject);
            Assert.AreSame(a, first);
            Assert.AreNotSame(first, second, "a second Get must make a fresh instance");
        }

        [Test]
        public void Preload_WarmsTheRingWithDormantInstances()
        {
            ObjectPool.Preload(prefab, 3);
            Light a = ObjectPool.Get(prefab);
            Light b = ObjectPool.Get(prefab);
            Light c = ObjectPool.Get(prefab);
            spawned.Add(a.gameObject); spawned.Add(b.gameObject); spawned.Add(c.gameObject);
            Assert.AreNotSame(a, b);
            Assert.AreNotSame(b, c);
            Assert.AreNotSame(a, c);
        }

        [Test]
        public void PoolGrowsPastItsInitialCapacity()
        {
            const int count = 40;
            var lights = new List<Light>();
            for (int i = 0; i < count; i++) lights.Add(Get());
            foreach (Light l in lights) ObjectPool.Release(l);
            var again = new HashSet<Light>();
            for (int i = 0; i < count; i++) again.Add(ObjectPool.Get(prefab));
            Assert.AreEqual(count, again.Count, "every parked instance comes back exactly once");
            CollectionAssert.IsSubsetOf(again, lights);
        }

        [Test]
        public void NullAndUnpooledObjects_AreIgnored()
        {
            Assert.IsNull(ObjectPool.Get<Light>(null));
            Assert.DoesNotThrow(() => ObjectPool.Release(null));
            Assert.DoesNotThrow(() => ObjectPool.Preload(null, 5));
            Assert.DoesNotThrow(() => ObjectPool.Preload(prefab, 0));
            GameObject stray = new GameObject("Stray");
            spawned.Add(stray);
            Light l = stray.AddComponent<Light>();
            ObjectPool.Release(l);
            Assert.IsTrue(stray.activeSelf, "a stray object is not parked or deactivated");
        }

        [Test]
        public void DestroyedParkedInstance_IsReplacedNotReturned()
        {
            Light a = Get();
            ObjectPool.Release(a);
            Object.DestroyImmediate(a.gameObject);
            Light b = ObjectPool.Get(prefab);
            spawned.Add(b.gameObject);
            Assert.IsNotNull(b);
            Assert.IsTrue(b.gameObject.activeSelf);
        }
    }
}
