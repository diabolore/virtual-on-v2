---
id: "TL-0001"
title: "Unity Architecture and Testability Foundation"
status: completed # not-started | in-progress | completed | blocked
date: 2026-11-24
keywords: [unity-6, asmdef, namespaces, idamageable, test-framework, unity-cli, tdd]
scope: "Virtual-on-revived/Assets/Scripts, Virtual-on-revived/Assets/Editor, Virtual-on-revived/Assets/Tests"
related: [TCS-0001, R-0001, ADR-0001, P-0001]
summary: "Granular, single-test-validatable TDD task list implementing P-0001: 4 Unity 6 .asmdef assemblies, full VirtualOnRevived.* namespace unification, ArenaBootstrapper/ArenaTests migration, IDamageable contract, and hardened MechHealth/Destructible components."
---

# TASK LIST: TL-0001

## Tasks

```yaml
tasks:
  - id: "T001"
    task: "Create Runtime and Editor .asmdef assembly definitions"
    goal: "Establish VirtualOnRevived.Runtime and VirtualOnRevived.Editor assembly definitions with explicit UPM references (Unity.InputSystem, Unity.TextMeshPro) and Editor-only isolation without altering any C# scripts."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/VirtualOnRevived.Runtime.asmdef"
    export_contract: "JSON .asmdef files: VirtualOnRevived.Runtime.asmdef (rootNamespace: VirtualOnRevived, references: [Unity.InputSystem, Unity.TextMeshPro], autoReferenced: true) and Virtual-on-revived/Assets/Editor/VirtualOnRevived.Editor.asmdef (rootNamespace: VirtualOnRevived.Editor, includePlatforms: [Editor], references: [VirtualOnRevived.Runtime])"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/AssemblyTopologyTests.cs"
    behavioral_assertions:
      - "VirtualOnRevived.Runtime.asmdef exists at Assets/Scripts/VirtualOnRevived.Runtime.asmdef with rootNamespace 'VirtualOnRevived', autoReferenced true, and references containing 'Unity.InputSystem' and 'Unity.TextMeshPro'"
      - "VirtualOnRevived.Editor.asmdef exists at Assets/Editor/VirtualOnRevived.Editor.asmdef with includePlatforms ['Editor'] and references containing 'VirtualOnRevived.Runtime'"
      - "AppDomain.CurrentDomain.GetAssemblies() contains loaded assemblies named 'VirtualOnRevived.Runtime' and 'VirtualOnRevived.Editor'"
    mocking_boundary: "In Phase 3a (RED), rpic-test-writer bootstraps a minimal Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef referencing only UnityEngine.TestRunner, UnityEditor.TestRunner, and nunit.framework.dll so AssemblyTopologyTests.cs compiles cleanly and fails semantically before Runtime/Editor .asmdef files exist; read Runtime/Editor .asmdef JSON files from Application.dataPath and inspect AppDomain.CurrentDomain.GetAssemblies() with no mocks."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "7/7 EditMode tests passed via unity command run_tests"

  - id: "T001b"
    task: "Wire VirtualOnRevived.Runtime and VirtualOnRevived.Editor references into EditMode test .asmdef"
    goal: "Update VirtualOnRevived.Tests.EditMode.asmdef to reference VirtualOnRevived.Runtime and VirtualOnRevived.Editor alongside the Unity Test Runner and NUnit settings so downstream EditMode tests can compile against project runtime and editor types."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef"
    export_contract: "JSON .asmdef Virtual-on-revived/Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef (rootNamespace: VirtualOnRevived.Tests.EditMode, includePlatforms: [Editor], references: [VirtualOnRevived.Runtime, VirtualOnRevived.Editor, UnityEngine.TestRunner, UnityEditor.TestRunner], overrideReferences: true, precompiledReferences: [nunit.framework.dll], autoReferenced: false, defineConstraints: [UNITY_INCLUDE_TESTS])"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/EditModeAsmdefReferenceTests.cs"
    behavioral_assertions:
      - "VirtualOnRevived.Tests.EditMode.asmdef references 'VirtualOnRevived.Runtime', 'VirtualOnRevived.Editor', 'UnityEngine.TestRunner', and 'UnityEditor.TestRunner'"
      - "VirtualOnRevived.Tests.EditMode.asmdef sets overrideReferences true, precompiledReferences ['nunit.framework.dll'], autoReferenced false, and defineConstraints ['UNITY_INCLUDE_TESTS']"
    mocking_boundary: "Pure EditMode test reading Assets/Tests/EditMode/VirtualOnRevived.Tests.EditMode.asmdef JSON from Application.dataPath with no mocks and no compile-time dependency on VirtualOnRevived.Runtime or VirtualOnRevived.Editor types."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "9/9 EditMode tests passed via unity command run_tests; unity recompile 0 errors"

  - id: "T002"
    task: "Enable VirtualOnRevived.Tests.PlayMode.asmdef and add PlayMode smoke test"
    goal: "Replace the disabled PlayModeTests.asmdef (which blocks compilation via EXCLUDE_FROM_COMPILATION) with VirtualOnRevived.Tests.PlayMode.asmdef so Unity Test Framework discovers and compiles PlayMode tests."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Tests/PlayMode/VirtualOnRevived.Tests.PlayMode.asmdef"
    export_contract: "JSON .asmdef VirtualOnRevived.Tests.PlayMode.asmdef (rootNamespace: VirtualOnRevived.Tests.PlayMode, includePlatforms: [], references: [VirtualOnRevived.Runtime, UnityEngine.TestRunner], overrideReferences: true, precompiledReferences: [nunit.framework.dll], autoReferenced: false, defineConstraints: [UNITY_INCLUDE_TESTS]); delete legacy Virtual-on-revived/Assets/Tests/PlayMode/PlayModeTests.asmdef and its .meta"
    test_file: "Virtual-on-revived/Assets/Tests/PlayMode/PlayModeSmokeTests.cs"
    behavioral_assertions:
      - "unity command list_tests discovers VirtualOnRevived.Tests.PlayMode.PlayModeSmokeTests in the VirtualOnRevived.Tests.PlayMode assembly"
      - "PlayModeSmokeTests verifies its declaring assembly is named 'VirtualOnRevived.Tests.PlayMode' and references 'VirtualOnRevived.Runtime'"
      - "Legacy Assets/Tests/PlayMode/PlayModeTests.asmdef no longer exists on disk and EXCLUDE_FROM_COMPILATION is absent from VirtualOnRevived.Tests.PlayMode.asmdef"
    mocking_boundary: "Pure PlayMode smoke test using NUnit assertions and System.Reflection.Assembly inspection; no mocks. In Phase 3a (RED), PlayModeTests.asmdef still excludes compilation so unity command list_tests discovers 0 PlayMode tests."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "EditMode 9/9 + PlayMode 2/2 passed via unity command run_tests"

  - id: "T003"
    task: "Unify global-namespace runtime scripts into VirtualOnRevived.{Core,Health,Mech}"
    goal: "Eliminate all 6 global-namespace runtime classes (ObjectPoolManager, MechHealth, DetachableArmor, MechFuel, MechMotor, ModularArmorDetacher) by wrapping them in VirtualOnRevived.<Domain> namespaces in place while preserving all .cs.meta GUIDs."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Core/ObjectPoolManager.cs"
    export_contract: "Namespaces declared in place (preserving .cs.meta): VirtualOnRevived.Core.ObjectPoolManager, VirtualOnRevived.Health.MechHealth, VirtualOnRevived.Mech.DetachableArmor, VirtualOnRevived.Mech.MechFuel, VirtualOnRevived.Mech.MechMotor, VirtualOnRevived.Mech.ModularArmorDetacher; referencing scripts updated with required using directives"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/NamespaceConventionTests.cs"
    behavioral_assertions:
      - "Zero public or non-compiler-generated types in assembly VirtualOnRevived.Runtime reside in the global namespace (string.IsNullOrEmpty(type.Namespace))"
      - "ObjectPoolManager resides in namespace 'VirtualOnRevived.Core'"
      - "MechHealth resides in namespace 'VirtualOnRevived.Health'"
      - "DetachableArmor, MechFuel, MechMotor, and ModularArmorDetacher reside in namespace 'VirtualOnRevived.Mech'"
    mocking_boundary: "Pure reflection inspection over Assembly.Load(\"VirtualOnRevived.Runtime\").GetTypes() filtering out compiler-generated types; no Unity scene objects or mocks."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "16/16 EditMode tests passed via unity command run_tests"

  - id: "T004"
    task: "Unify Camera and Combat scripts into VirtualOnRevived.Camera and VirtualOnRevived.Combat"
    goal: "Eliminate the colliding 'namespace Camera' in MechCameraController.cs and bare 'namespace Combat' across all 6 combat scripts, bringing all 33 project scripts under VirtualOnRevived.<Domain> in place while preserving all .cs.meta GUIDs."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Camera/MechCameraController.cs"
    export_contract: "Namespaces declared in place (preserving .cs.meta): VirtualOnRevived.Camera.MechCameraController and VirtualOnRevived.Combat.{LaserSword,MachineGun,Projectile,TargetingSystem,WeaponBase,WeaponController}; referencing scripts (including MechPlayerController.cs, EnergyBarrier.cs, DestructibleCrystal.cs) updated to use VirtualOnRevived.Camera and VirtualOnRevived.Combat"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/NamespaceConventionTests.cs"
    behavioral_assertions:
      - "Zero non-compiler-generated types in VirtualOnRevived.Runtime or VirtualOnRevived.Editor reside in namespace 'Camera' or bare namespace 'Combat'"
      - "Every non-compiler-generated type in VirtualOnRevived.Runtime has a namespace starting with 'VirtualOnRevived.'"
      - "MechCameraController resides in namespace 'VirtualOnRevived.Camera'"
      - "LaserSword, MachineGun, Projectile, TargetingSystem, WeaponBase, and WeaponController reside in namespace 'VirtualOnRevived.Combat'"
    mocking_boundary: "Pure reflection inspection over VirtualOnRevived.Runtime and VirtualOnRevived.Editor assemblies filtering out compiler-generated types; no Unity scene objects or mocks."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived --format json"

  - id: "T005"
    task: "Expose ArenaBootstrapper gravity methods and migrate ArenaTests to EditMode assembly"
    goal: "Expose explicit ApplyGravityOverride() and RestoreGravity() methods on ArenaBootstrapper so EditMode tests execute without reflection hacks, migrate ArenaTests.cs from Assets/Editor/ to Assets/Tests/EditMode/ with deterministic [SetUp]/[TearDown] cleanup, and delete the legacy Assets/Editor/ArenaTests.cs."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Core/ArenaBootstrapper.cs"
    export_contract: "namespace VirtualOnRevived.Core { public class ArenaBootstrapper : MonoBehaviour { public void ApplyGravityOverride(); public void RestoreGravity(); } }; delete legacy Virtual-on-revived/Assets/Editor/ArenaTests.cs and its .meta"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/ArenaTests.cs"
    behavioral_assertions:
      - "ApplyGravityOverride() applies customGravity to Physics.gravity when overrideGravity is true, and RestoreGravity() restores the original Physics.gravity without invoking private Unity lifecycle methods via reflection"
      - "CityGridGenerator.GenerateCityBlocks() spawns 9 child buildings for a 3x3 grid inside parentContainer"
      - "DestructibleCrystal.TakeDamage(100f) marks crystal.IsDestroyed true without calling private Start() via reflection"
      - "HazardVent initializes with CurrentState == HazardVent.VentState.Idle"
      - "Legacy Assets/Editor/ArenaTests.cs does not exist and [TearDown] destroys all spawned test GameObjects and restores Physics.gravity unconditionally"
    mocking_boundary: "EditMode Unity test fixture using real MonoBehaviour components on tracked temporary GameObjects; [SetUp] captures Physics.gravity and initializes a List<GameObject>, and [TearDown] destroys all tracked objects via Object.DestroyImmediate and restores Physics.gravity. Use UnityEditor.SerializedObject only for serialized private config fields; zero System.Reflection calls."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "26/26 EditMode tests passed via unity command run_tests"

  - id: "T006"
    task: "Define shared IDamageable interface in VirtualOnRevived.Core"
    goal: "Introduce the minimal, zero-allocation IDamageable contract in VirtualOnRevived.Core to unify damage handling across mechs and destructible environment objects."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Core/IDamageable.cs"
    export_contract: "namespace VirtualOnRevived.Core { public interface IDamageable { float CurrentHealth { get; } bool IsDestroyed { get; } void TakeDamage(float amount); } }"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/IDamageableContractTests.cs"
    behavioral_assertions:
      - "VirtualOnRevived.Core.IDamageable is a public interface exposing read-only float CurrentHealth, read-only bool IsDestroyed, and void TakeDamage(float amount)"
      - "A test double implementing IDamageable can be invoked polymorphically through an IDamageable reference to observe CurrentHealth reduction and IsDestroyed transition"
    mocking_boundary: "Pure C# contract test using a private nested fake implementing IDamageable; no Unity scene objects or external dependencies."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "28/28 EditMode tests passed via unity command run_tests"

  - id: "T007"
    task: "Implement IDamageable, defensive guards, and single-fire OnDeath on MechHealth"
    goal: "Harden MechHealth to implement IDamageable, guard against non-positive damage and non-positive maxHealth (eliminating negative-damage healing and NaN/Infinity ratios), clamp health at zero, and fire OnDeath exactly once upon destruction."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Health/MechHealth.cs"
    export_contract: "namespace VirtualOnRevived.Health { public class MechHealth : MonoBehaviour, IDamageable { public float CurrentHealth { get; } public bool IsDestroyed { get; } public event Action OnDeath; public void TakeDamage(float damage); } }"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/MechHealthTests.cs"
    behavioral_assertions:
      - "MechHealth implements IDamageable and Awake() initializes CurrentHealth to Mathf.Max(0f, maxHealth)"
      - "TakeDamage(0f) and TakeDamage(-25f) are no-ops: CurrentHealth is unchanged and OnHealthChanged, OnDamageTakenRatio, and OnDeath are not invoked"
      - "When maxHealth <= 0f, CurrentHealth initializes to 0f, IsDestroyed is true, and TakeDamage never emits NaN or Infinity ratios"
      - "Partial positive damage reduces CurrentHealth, leaves IsDestroyed false, and invokes OnHealthChanged and OnDamageTakenRatio with CurrentHealth / maxHealth"
      - "Fatal or overkill damage clamps CurrentHealth to 0f, sets IsDestroyed true, and invokes OnDeath exactly once; subsequent TakeDamage calls are ignored and do not re-fire OnDeath"
    mocking_boundary: "EditMode Unity test fixture with real MechHealth components on tracked temporary GameObjects destroyed in [TearDown] via Object.DestroyImmediate. To test custom maxHealth values without reflection, create the GameObject inactive (SetActive(false)), AddComponent<MechHealth>(), set maxHealth, then call SetActive(true) to trigger Awake()."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "35/35 EditMode tests passed via unity command run_tests"

  - id: "T008"
    task: "Implement IDamageable, Awake() init, guards, and polymorphic AoE on DestructibleCrystal"
    goal: "Implement IDamageable on DestructibleCrystal, move health and collider initialization from Start() to Awake(), add non-positive damage guards and zero-clamping, and update TriggerAoEExplosion() to damage any IDamageable target rather than only MechHealth."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Environment/DestructibleCrystal.cs"
    export_contract: "namespace VirtualOnRevived.Environment { public class DestructibleCrystal : MonoBehaviour, IDamageable { public float CurrentHealth { get; } public bool IsDestroyed { get; } public void TakeDamage(float amount); public void ExplodeAndDestroy(); } }"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/DestructibleTests.cs"
    behavioral_assertions:
      - "DestructibleCrystal implements IDamageable and initializes CurrentHealth to Mathf.Max(0f, maxHealth) in Awake() without calling Start() via reflection"
      - "TakeDamage(0f) and TakeDamage(-10f) are no-ops leaving CurrentHealth unchanged and IsDestroyed false"
      - "Partial positive damage reduces CurrentHealth without destroying; fatal or overkill damage clamps CurrentHealth to 0f and sets IsDestroyed true"
      - "When DestructibleCrystal explodes, TriggerAoEExplosion() deals explosionDamage to a nearby non-MechHealth MonoBehaviour implementing IDamageable within explosionRadius"
    mocking_boundary: "EditMode Unity test fixture with tracked temporary GameObjects destroyed in [TearDown] via Object.DestroyImmediate. Use a private nested MonoBehaviour stub implementing IDamageable with a SphereCollider, configure serialized fields on inactive GameObjects before SetActive(true), and call Physics.SyncTransforms() before triggering explosion so EditMode Physics.OverlapSphere detects test colliders."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "40/40 EditMode tests passed via unity command run_tests"

  - id: "T009"
    task: "Implement IDamageable, Awake() init, and defensive guards on DestructibleBuilding"
    goal: "Implement IDamageable on DestructibleBuilding, expose CurrentHealth and IsDestroyed, move initialization from Start() to Awake(), guard against non-positive damage, and clamp health at zero upon destruction."
    assigned_engineer: "rpic-backend-engineer"
    target_file: "Virtual-on-revived/Assets/Scripts/Environment/DestructibleBuilding.cs"
    export_contract: "namespace VirtualOnRevived.Environment { public class DestructibleBuilding : MonoBehaviour, IDamageable { public float CurrentHealth { get; } public bool IsDestroyed { get; } public void TakeDamage(float amount); } }"
    test_file: "Virtual-on-revived/Assets/Tests/EditMode/DestructibleTests.cs"
    behavioral_assertions:
      - "DestructibleBuilding implements IDamageable and initializes CurrentHealth to Mathf.Max(0f, maxHealth) in Awake() without calling Start() via reflection"
      - "TakeDamage(0f) and TakeDamage(-15f) are no-ops leaving CurrentHealth unchanged and IsDestroyed false"
      - "Partial positive damage reduces CurrentHealth without destroying; fatal or overkill damage clamps CurrentHealth to 0f and sets IsDestroyed true"
      - "Subsequent TakeDamage calls after destruction are ignored and keep CurrentHealth at 0f"
    mocking_boundary: "EditMode Unity test fixture in DestructibleTests.cs with tracked temporary GameObjects destroyed in [TearDown] via Object.DestroyImmediate; configure serialized fields on inactive GameObjects before SetActive(true) to trigger Awake() without reflection."
    status: "completed" # not-started | in-progress | completed | blocked
    blocked_reason: ""
    tdd: "DONE" # RED | GREEN | DONE
    validation: "Pass" # Pass | Fail
    notes: "unity recompile --project-path Virtual-on-revived --format json \u0026\u0026 unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived --format json"
```

## Deterministic TDD & Code Review Workflow (Phase 3a, 3b & 3c)

> [!IMPORTANT]
> Once populated, direct edits to this file via `write_file` or `edit_file` are blocked by `PreToolUse`. All task status and TDD transitions MUST be executed via `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:USERPROFILE\.gemini\config\plugins\rpic\scripts\update_task_status.ps1"`.

1. **Phase 3a — RED (`rpic-test-writer`)**:
   - Inspects the active task's Behavioral Contract (`goal`, `target_file`, `export_contract`, `test_file`, `behavioral_assertions`, `mocking_boundary`).
   - Writes an isolated behavioral test in `test_file` (never editing production files) and runs the test runner to verify a semantic RED failure.
   - Updates the task via:
     `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:USERPROFILE\.gemini\config\plugins\rpic\scripts\update_task_status.ps1" "<path_to_TL0001>" "<task_id>" --status=in-progress --tdd=RED --notes="<exact test command>"`
   - Returns structured JSON to the Orchestrator.
2. **Phase 3b — GREEN & REFACTOR (`assigned_engineer`)**:
   - Invoked by the Orchestrator after Phase 3a reaches `tdd: "RED"`.
   - Writes minimal production code in `target_file` (never editing test files) to satisfy `export_contract` and pass the failing test.
   - Runs the test command and linter (`powershell -NoProfile -ExecutionPolicy Bypass -File "$env:USERPROFILE\.gemini\config\plugins\rpic\scripts\lint_runner.ps1"`), refactors while staying green, and updates the task via:
     `powershell -NoProfile -ExecutionPolicy Bypass -File "$env:USERPROFILE\.gemini\config\plugins\rpic\scripts\update_task_status.ps1" "<path_to_TL0001>" "<task_id>" --status=completed --tdd=DONE --validation=Pass`
   - Returns structured JSON to the Orchestrator.
3. **Phase 3c — Batch Code Review (`rpic-code-reviewer`)**:
   - Invoked once after all tasks reach `completed` / `DONE` to review session `modifiedFiles` for readability, sustainability, and correctness.
   - `CRITICAL`/`HIGH` findings route back to `assigned_engineer` (max 3 rework cycles); a 4th final pass logs any remaining findings directly in `C####` alongside `MEDIUM`/`LOW` items.

---

## Issues & Blockers

| Issue ID | Task ID | Description | Status |
| :--- | :--- | :--- | :--- |
| I001 | | | Open / Resolved |

## Validation Checklist

- [ ] Every task is validatable by a single isolated behavioral test run
- [ ] All tasks (`T001`, `T001b`, `T002`–`T009`) have reached `status: "completed"` and `tdd: "DONE"`
- [ ] `unity recompile --project-path Virtual-on-revived --format json` exits `0` with `0` errors
- [ ] `unity command list_tests` discovers both `VirtualOnRevived.Tests.EditMode` and `VirtualOnRevived.Tests.PlayMode`
- [ ] `unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived` passes 100% of EditMode tests (`0` failures, `0` skipped) with zero leaked `GameObject`s or mutated `Physics.gravity`
- [ ] Zero scripts under `Assets/Scripts/` or `Assets/Editor/` remain in the global namespace, `namespace Camera`, or bare `namespace Combat`
- [ ] No `.cs.meta` GUIDs of existing runtime scripts were altered or orphaned
