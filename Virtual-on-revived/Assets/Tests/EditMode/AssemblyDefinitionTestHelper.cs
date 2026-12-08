using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace VirtualOnRevived.Tests.EditMode
{
    [Serializable]
    internal sealed class AssemblyDefinitionData
    {
        public string name;
        public string rootNamespace;
        public string[] references;
        public string[] includePlatforms;
        public bool overrideReferences;
        public string[] precompiledReferences;
        public bool autoReferenced;
        public string[] defineConstraints;
    }

    internal static class AssemblyDefinitionTestHelper
    {
        public static AssemblyDefinitionData LoadFromAssets(string relativePathFromAssets)
        {
            string fullPath = Path.Combine(Application.dataPath, relativePathFromAssets);
            Assert.IsTrue(
                File.Exists(fullPath),
                $"Expected assembly definition file at '{fullPath}' to exist.");

            string json = File.ReadAllText(fullPath);
            AssemblyDefinitionData data = JsonUtility.FromJson<AssemblyDefinitionData>(json);
            Assert.IsNotNull(data, $"Failed to deserialize assembly definition JSON at '{fullPath}'.");
            return data;
        }
    }
}
