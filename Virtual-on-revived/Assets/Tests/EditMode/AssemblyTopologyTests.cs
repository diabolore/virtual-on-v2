using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace VirtualOnRevived.Tests.EditMode
{
    public class AssemblyTopologyTests
    {
        private const string PlayModeAsmdefRelativePath = "Tests/PlayMode/VirtualOnRevived.Tests.PlayMode.asmdef";
        private const string LegacyPlayModeAsmdefRelativePath = "Tests/PlayMode/PlayModeTests.asmdef";

        [Test]
        public void RuntimeAsmdef_HasExpectedRootNamespaceAutoReferencedAndUpmReferences()
        {
            AssemblyDefinitionData runtime = AssemblyDefinitionTestHelper.LoadFromAssets("Scripts/VirtualOnRevived.Runtime.asmdef");

            Assert.AreEqual("VirtualOnRevived.Runtime", runtime.name);
            Assert.AreEqual("VirtualOnRevived", runtime.rootNamespace);
            Assert.IsTrue(runtime.autoReferenced, "Runtime assembly must be autoReferenced.");
            Assert.IsNotNull(runtime.references, "Runtime assembly references must not be null.");
            CollectionAssert.Contains(runtime.references, "Unity.InputSystem");
            CollectionAssert.Contains(runtime.references, "Unity.TextMeshPro");
        }

        [Test]
        public void EditorAsmdef_IsEditorOnlyAndReferencesRuntime()
        {
            AssemblyDefinitionData editor = AssemblyDefinitionTestHelper.LoadFromAssets("Editor/VirtualOnRevived.Editor.asmdef");

            Assert.AreEqual("VirtualOnRevived.Editor", editor.name);
            Assert.AreEqual("VirtualOnRevived.Editor", editor.rootNamespace);
            Assert.IsNotNull(editor.includePlatforms, "Editor assembly includePlatforms must not be null.");
            CollectionAssert.AreEquivalent(new[] { "Editor" }, editor.includePlatforms);
            Assert.IsNotNull(editor.references, "Editor assembly references must not be null.");
            CollectionAssert.Contains(editor.references, "VirtualOnRevived.Runtime");
        }

        [Test]
        public void PlayModeAsmdef_ReplacesLegacyAsmdefWithoutExcludeFromCompilation()
        {
            string legacyPath = Path.Combine(Application.dataPath, LegacyPlayModeAsmdefRelativePath);
            Assert.IsFalse(
                File.Exists(legacyPath),
                $"Legacy PlayMode assembly definition at '{legacyPath}' must not exist.");

            AssemblyDefinitionData data = AssemblyDefinitionTestHelper.LoadFromAssets(PlayModeAsmdefRelativePath);

            Assert.AreEqual("VirtualOnRevived.Tests.PlayMode", data.name);
            Assert.AreEqual("VirtualOnRevived.Tests.PlayMode", data.rootNamespace);
            Assert.IsTrue(
                data.includePlatforms == null || data.includePlatforms.Length == 0,
                "PlayMode assembly must target all platforms (empty includePlatforms).");
            Assert.IsNotNull(data.references, "PlayMode assembly references must not be null.");
            CollectionAssert.Contains(data.references, "VirtualOnRevived.Runtime");
            CollectionAssert.Contains(data.references, "UnityEngine.TestRunner");
            Assert.IsTrue(data.overrideReferences, "PlayMode assembly must set overrideReferences to true.");
            Assert.IsNotNull(data.precompiledReferences, "PlayMode assembly precompiledReferences must not be null.");
            CollectionAssert.AreEquivalent(new[] { "nunit.framework.dll" }, data.precompiledReferences);
            Assert.IsFalse(data.autoReferenced, "PlayMode assembly must set autoReferenced to false.");
            Assert.IsNotNull(data.defineConstraints, "PlayMode assembly defineConstraints must not be null.");
            CollectionAssert.DoesNotContain(
                data.defineConstraints,
                "EXCLUDE_FROM_COMPILATION",
                "PlayMode assembly must not define EXCLUDE_FROM_COMPILATION.");
            CollectionAssert.Contains(data.defineConstraints, "UNITY_INCLUDE_TESTS");
        }

        [Test]
        public void LoadedAppDomain_ContainsRuntimeAndEditorAssemblies()
        {
            string[] loadedNames = AppDomain.CurrentDomain
                .GetAssemblies()
                .Select(a => a.GetName().Name)
                .ToArray();

            CollectionAssert.Contains(
                loadedNames,
                "VirtualOnRevived.Runtime",
                "Expected 'VirtualOnRevived.Runtime' assembly to be loaded in AppDomain.");
            CollectionAssert.Contains(
                loadedNames,
                "VirtualOnRevived.Editor",
                "Expected 'VirtualOnRevived.Editor' assembly to be loaded in AppDomain.");
        }
    }
}
