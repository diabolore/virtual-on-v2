---
id: "TEST"
title: "Testing Strategy"
status: active
date: 2026-12-07
keywords: [testing, unit, integration, e2e, mocking]
scope: "cross-cutting"
components: [VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode]
related: [R-0001, ADR-0001, P-0001, C-0001]
---

# Testing Strategy

## Frameworks & Tiers

| Tier | Framework | Command | Scope / Isolation |
| :--- | :--- | :--- | :--- |
| Compile Gate | Unity 6 Roslyn (`unity-cli`) | `unity recompile --project-path Virtual-on-revived --format json` | Verifies 0 compile errors/warnings across all 4 `.asmdef` assemblies in a live Editor before running tests. |
| Discovery | Unity Test Framework `1.8.0` | `unity command list_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived` | Lists all EditMode and PlayMode tests from the running Editor. |
| EditMode (Unit / Contract) | NUnit (`com.unity.test-framework` `1.8.0`) | Live Editor: `unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived --format json` (confirm `editor_status` has `playMode == stopped`).<br>Headless CI (Editor closed): `unity test Virtual-on-revived --mode EditMode --format json` | Fast (<1s execution) isolated unit, contract, assembly-topology, and namespace-convention tests (59 tests passing). Note: `unity test` takes a positional project path and exits with code `6` if Unity Editor is already open. |
| PlayMode (Integration / Smoke) | NUnit (`com.unity.test-framework` `1.8.0`) | Live Editor: `unity command run_tests --caller plugin --skill unity-cli --project-path Virtual-on-revived --format json` (PlayMode filter).<br>Headless CI (Editor closed): `unity test Virtual-on-revived --mode PlayMode --format json` | Standalone-player-safe runtime frame and assembly smoke tests (2 tests passing; zero `Application.dataPath` reads). |

## Directory Layout & Patterns

| Path | Contents / Naming |
| :--- | :--- |
| `Virtual-on-revived/Assets/Tests/EditMode/` | `VirtualOnRevived.Tests.EditMode.asmdef` (`Editor` platform, `UNITY_INCLUDE_TESTS`), shared helper `AssemblyDefinitionTestHelper.cs`, and EditMode test fixtures: `AssemblyTopologyTests.cs`, `EditModeAsmdefReferenceTests.cs`, `NamespaceConventionTests.cs`, `ArenaTests.cs`, `IDamageableContractTests.cs`, `MechHealthTests.cs`, `DestructibleTests.cs`. |
| `Virtual-on-revived/Assets/Tests/PlayMode/` | `VirtualOnRevived.Tests.PlayMode.asmdef` (all platforms, `UNITY_INCLUDE_TESTS`) + standalone-safe PlayMode test fixtures: `PlayModeSmokeTests.cs`. |

## Mocking & Data

| Tier | Tools | Data Source / Policy |
| :--- | :--- | :--- |
| EditMode | NUnit, `UnityEditor.SerializedObject`, private nested fakes (`IDamageable`) | Real `MonoBehaviour` components on tracked temporary `GameObject`s spawned at isolated world offsets (`>= 10000` units) for physics/AoE queries. Enforce `[SetUp]`/`[TearDown]` to destroy all created objects via `Object.DestroyImmediate` and restore `Physics.gravity` and `Physics.simulationMode`. Configure serialized private fields on inactive GameObjects (`SetActive(false)` -> `AddComponent` -> configure -> `SetActive(true)`) to trigger `Awake()` without `System.Reflection`. Call `Physics.SyncTransforms()` before `Physics.OverlapSphere` assertions, and step `Physics.Simulate(Time.fixedDeltaTime)` under `SimulationMode.Script` when testing `Rigidbody` impulses. |
| PlayMode | NUnit, `UnityEngine.TestTools` (`[UnityTest]`), `System.Reflection.Assembly` | Standalone-compatible runtime frame and assembly smoke assertions against `VirtualOnRevived.Runtime`. Keep all Editor-only file checks (`Application.dataPath`, `.asmdef` JSON validation) in EditMode tests. |
