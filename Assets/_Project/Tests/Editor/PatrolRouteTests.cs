using LightShadow.Enemy;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace LightShadow.Tests.Editor
{
    // PatrolRoute: wrap-around indexing (the Shadow loops its route forever),
    // nearest-waypoint lookup (used when the Shadow resumes after a chase) and
    // tolerance for waypoints that were deleted from the scene.
    public class PatrolRouteTests
    {
        readonly List<GameObject> spawned = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in spawned) if (go != null) Object.DestroyImmediate(go);
            spawned.Clear();
        }

        PatrolRoute MakeRoute(params Vector3[] points)
        {
            GameObject host = new GameObject("RouteTest");
            spawned.Add(host);
            PatrolRoute route = host.AddComponent<PatrolRoute>();
            foreach (Vector3 p in points)
            {
                GameObject wp = new GameObject("WP");
                wp.transform.position = p;
                spawned.Add(wp);
                route.waypoints.Add(wp.transform);
            }
            return route;
        }

        [Test]
        public void EmptyRoute_GetReturnsNull_ClosestIsZero()
        {
            PatrolRoute route = MakeRoute();
            Assert.AreEqual(0, route.Count);
            Assert.IsNull(route.Get(0));
            Assert.IsNull(route.Get(-3));
            Assert.AreEqual(0, route.ClosestIndex(Vector3.one));
        }

        [Test]
        public void Get_WrapsForwardAndBackward()
        {
            PatrolRoute route = MakeRoute(Vector3.zero, Vector3.right, Vector3.up);
            Assert.AreSame(route.waypoints[0], route.Get(3));
            Assert.AreSame(route.waypoints[1], route.Get(4));
            Assert.AreSame(route.waypoints[2], route.Get(-1));
            Assert.AreSame(route.waypoints[0], route.Get(-3));
            Assert.AreSame(route.waypoints[2], route.Get(-4));
        }

        [Test]
        public void ClosestIndex_PicksTheNearestWaypoint()
        {
            PatrolRoute route = MakeRoute(new Vector3(0, 0, 0), new Vector3(10, 0, 0), new Vector3(20, 0, 0));
            Assert.AreEqual(0, route.ClosestIndex(new Vector3(-4, 0, 0)));
            Assert.AreEqual(1, route.ClosestIndex(new Vector3(8, 0, 3)));
            Assert.AreEqual(2, route.ClosestIndex(new Vector3(100, 0, 0)));
        }

        [Test]
        public void ClosestIndex_SkipsDestroyedWaypoints()
        {
            PatrolRoute route = MakeRoute(new Vector3(0, 0, 0), new Vector3(10, 0, 0));
            Object.DestroyImmediate(route.waypoints[0].gameObject);
            Assert.AreEqual(1, route.ClosestIndex(new Vector3(0.5f, 0, 0)));
        }

        [Test]
        public void ClosestIndex_TieKeepsTheEarlierWaypoint()
        {
            PatrolRoute route = MakeRoute(new Vector3(-5, 0, 0), new Vector3(5, 0, 0));
            Assert.AreEqual(0, route.ClosestIndex(Vector3.zero));
        }
    }
}
