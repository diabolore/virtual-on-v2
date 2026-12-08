using NUnit.Framework;

namespace VirtualOnRevived.Tests.EditMode
{
    public class EditModeAsmdefReferenceTests
    {
        private const string EditModeAsmdefRelativePath = "Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef";

        [Test]
        public void EditModeAsmdef_ReferencesRuntimeEditorAndUnityTestRunners()
        {
            AssemblyDefinitionData editMode = AssemblyDefinitionTestHelper.LoadFromAssets(EditModeAsmdefRelativePath);

            Assert.AreEqual("VirtualOnRevived.Tests.EditMode", editMode.name);
            Assert.AreEqual("VirtualOnRevived.Tests.EditMode", editMode.rootNamespace);
            Assert.IsNotNull(editMode.includePlatforms, "EditMode assembly includePlatforms must not be null.");
            CollectionAssert.AreEquivalent(new[] { "Editor" }, editMode.includePlatforms);

            Assert.IsNotNull(editMode.references, "EditMode assembly references must not be null.");
            CollectionAssert.Contains(
                editMode.references,
                "VirtualOnRevived.Runtime",
                "EditMode test assembly must reference VirtualOnRevived.Runtime.");
            CollectionAssert.Contains(
                editMode.references,
                "VirtualOnRevived.Editor",
                "EditMode test assembly must reference VirtualOnRevived.Editor.");
            CollectionAssert.Contains(
                editMode.references,
                "UnityEngine.TestRunner",
                "EditMode test assembly must reference UnityEngine.TestRunner.");
            CollectionAssert.Contains(
                editMode.references,
                "UnityEditor.TestRunner",
                "EditMode test assembly must reference UnityEditor.TestRunner.");
        }

        [Test]
        public void EditModeAsmdef_ConfiguresNUnitOverrideReferencesAndTestDefineConstraint()
        {
            AssemblyDefinitionData editMode = AssemblyDefinitionTestHelper.LoadFromAssets(EditModeAsmdefRelativePath);

            Assert.IsTrue(editMode.overrideReferences, "EditMode test assembly must set overrideReferences to true.");
            Assert.IsNotNull(editMode.precompiledReferences, "EditMode test assembly precompiledReferences must not be null.");
            CollectionAssert.AreEquivalent(new[] { "nunit.framework.dll" }, editMode.precompiledReferences);
            Assert.IsFalse(editMode.autoReferenced, "EditMode test assembly must set autoReferenced to false.");
            Assert.IsNotNull(editMode.defineConstraints, "EditMode test assembly defineConstraints must not be null.");
            CollectionAssert.AreEquivalent(new[] { "UNITY_INCLUDE_TESTS" }, editMode.defineConstraints);
        }
    }
}
