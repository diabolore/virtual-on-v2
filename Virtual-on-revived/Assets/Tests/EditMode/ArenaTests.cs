using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VirtualOnRevived.Core;
using VirtualOnRevived.Environment;

namespace VirtualOnRevived.Tests.EditMode
{
    public class ArenaTests
    {
        private static readonly Vector3 IsolatedArenaTestOrigin = new Vector3(10000f, 10000f, 10000f);

        private Vector3 _originalGravity;
        private List<GameObject> _spawnedObjects;

        [SetUp]
        public void SetUp()
        {
            _originalGravity = Physics.gravity;
            _spawnedObjects = new List<GameObject>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_spawnedObjects != null)
            {
                for (int i = _spawnedObjects.Count - 1; i >= 0; i--)
                {
                    if (_spawnedObjects[i] != null)
                    {
                        Object.DestroyImmediate(_spawnedObjects[i]);
                    }
                }

                _spawnedObjects.Clear();
            }

            Physics.gravity = _originalGravity;
        }

        private GameObject CreateTrackedObject(string objectName)
        {
            GameObject go = new GameObject(objectName);
            _spawnedObjects.Add(go);
            return go;
        }

        [Test]
        public void ArenaBootstrapper_ApplyAndRestoreGravity_UpdatesAndRestoresPhysicsGravity()
        {
            Vector3 targetGravity = new Vector3(0f, -4.905f, 0f);

            GameObject bootstrapperObj = CreateTrackedObject("TestBootstrapper");
            ArenaBootstrapper bootstrapper = bootstrapperObj.AddComponent<ArenaBootstrapper>();

            SerializedObject so = new SerializedObject(bootstrapper);
            so.FindProperty("overrideGravity").boolValue = true;
            so.FindProperty("customGravity").vector3Value = targetGravity;
            so.ApplyModifiedPropertiesWithoutUndo();

            bootstrapper.ApplyGravityOverride();
            Assert.AreEqual(targetGravity, Physics.gravity, "Physics.gravity should match customGravity after ApplyGravityOverride.");

            bootstrapper.RestoreGravity();
            Assert.AreEqual(_originalGravity, Physics.gravity, "Physics.gravity should be restored after RestoreGravity.");
        }

        [Test]
        public void CityGridGenerator_GenerateCityBlocks_SpawnsNineBuildingsForThreeByThreeGrid()
        {
            GameObject genObj = CreateTrackedObject("TestCityGen");
            CityGridGenerator generator = genObj.AddComponent<CityGridGenerator>();

            GameObject dummyBuilding = CreateTrackedObject("DummyBuilding");
            GameObject container = CreateTrackedObject("Container");

            SerializedObject so = new SerializedObject(generator);
            so.FindProperty("buildingPrefab").objectReferenceValue = dummyBuilding;
            so.FindProperty("gridSize").intValue = 3;
            so.FindProperty("spacing").floatValue = 10f;
            so.FindProperty("generateOnStart").boolValue = false;
            so.FindProperty("parentContainer").objectReferenceValue = container.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            generator.GenerateCityBlocks();

            Assert.AreEqual(9, container.transform.childCount, "3x3 grid should generate 9 child buildings.");
        }

        [Test]
        public void DestructibleCrystal_TakeFatalDamage_MarksCrystalDestroyedWithoutReflection()
        {
            GameObject crystalObj = CreateTrackedObject("TestCrystal");
            crystalObj.transform.position = IsolatedArenaTestOrigin;
            crystalObj.SetActive(false);

            DestructibleCrystal crystal = crystalObj.AddComponent<DestructibleCrystal>();

            SerializedObject so = new SerializedObject(crystal);
            so.FindProperty("maxHealth").floatValue = 50f;
            so.FindProperty("explosionRadius").floatValue = 8f;
            so.FindProperty("explosionDamage").floatValue = 35f;
            so.ApplyModifiedPropertiesWithoutUndo();

            crystalObj.SetActive(true);
            Physics.SyncTransforms();

            Assert.AreEqual(50f, crystal.CurrentHealth, 0.0001f, "Crystal should initialize CurrentHealth from configured maxHealth in Awake.");

            crystal.TakeDamage(60f);

            Assert.AreEqual(0f, crystal.CurrentHealth, 0.0001f, "Crystal CurrentHealth should clamp to zero after fatal damage.");
            Assert.IsTrue(crystal.IsDestroyed, "Crystal should be marked as destroyed after fatal damage.");
        }

        [Test]
        public void HazardVent_DefaultState_IsIdle()
        {
            GameObject ventObj = CreateTrackedObject("TestVent");
            HazardVent vent = ventObj.AddComponent<HazardVent>();

            Assert.AreEqual(HazardVent.VentState.Idle, vent.CurrentState, "HazardVent should initialize in Idle state.");
        }

        [Test]
        public void LegacyEditorArenaTests_DoesNotExistOnDisk()
        {
            string legacyPath = Path.Combine(Application.dataPath, "Editor/ArenaTests.cs");
            Assert.IsFalse(
                File.Exists(legacyPath),
                $"Legacy ArenaTests file at '{legacyPath}' must be removed after migration to Assets/Tests/EditMode.");
        }
    }
}
