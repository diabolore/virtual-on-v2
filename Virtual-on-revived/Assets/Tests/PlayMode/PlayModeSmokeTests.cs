using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using VirtualOnRevived.Core;
using VirtualOnRevived.Health;

namespace VirtualOnRevived.Tests.PlayMode
{
    public class PlayModeSmokeTests
    {
        private List<GameObject> _spawnedObjects;

        [SetUp]
        public void SetUp()
        {
            _spawnedObjects = new List<GameObject>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_spawnedObjects == null)
            {
                return;
            }

            for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
            {
                if (_spawnedObjects[i] != null)
                {
                    Object.DestroyImmediate(_spawnedObjects[i]);
                }
            }

            _spawnedObjects.Clear();
        }

        [Test]
        public void DeclaringAssembly_IsNamedPlayModeAndReferencesRuntime()
        {
            Assembly testAssembly = typeof(PlayModeSmokeTests).Assembly;
            Assembly runtimeAssembly = typeof(ArenaBootstrapper).Assembly;

            Assert.AreEqual("VirtualOnRevived.Tests.PlayMode", testAssembly.GetName().Name);
            Assert.AreEqual("VirtualOnRevived.Runtime", runtimeAssembly.GetName().Name);

            string[] referencedAssemblyNames = testAssembly
                .GetReferencedAssemblies()
                .Select(a => a.Name)
                .ToArray();

            CollectionAssert.Contains(
                referencedAssemblyNames,
                "VirtualOnRevived.Runtime",
                "PlayMode test assembly must reference VirtualOnRevived.Runtime.");
        }

        [UnityTest]
        public IEnumerator RuntimeDamageable_AcrossPlayModeFrame_InitializesAndTransitionsToDestroyed()
        {
            GameObject mechObject = new GameObject("PlayModeSmokeMech");
            _spawnedObjects.Add(mechObject);
            mechObject.SetActive(false);

            MechHealth health = mechObject.AddComponent<MechHealth>();
            health.maxHealth = 120f;

            int deathCount = 0;
            health.OnDeath += () => deathCount++;

            mechObject.SetActive(true);
            yield return null;

            IDamageable damageable = health;
            Assert.AreEqual(120f, damageable.CurrentHealth, 0.0001f);
            Assert.IsFalse(damageable.IsDestroyed);

            damageable.TakeDamage(45f);
            yield return null;

            Assert.AreEqual(75f, damageable.CurrentHealth, 0.0001f);
            Assert.IsFalse(damageable.IsDestroyed);
            Assert.AreEqual(0, deathCount);

            damageable.TakeDamage(100f);
            Assert.AreEqual(0f, damageable.CurrentHealth, 0.0001f);
            Assert.IsTrue(damageable.IsDestroyed);
            Assert.AreEqual(1, deathCount, "OnDeath must fire once during PlayMode destruction.");
        }
    }
}
