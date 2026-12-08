---
id: "TCS-0001"
title: "Unity Architecture and Testability Foundation"
date: 2026-11-24
status: "active"
track: "full"
scope: "Virtual-on-revived/Assets/Scripts, Virtual-on-revived/Assets/Editor, Virtual-on-revived/Assets/Tests"
keywords: [unity-6, asmdef, namespaces, idamageable, test-framework, architecture, readability]
related: []
summary: "Establish clean Unity 6 assembly boundaries (.asmdef), unified VirtualOnRevived.* namespaces (eliminating Camera collision), shared IDamageable contract, and working Unity Test Framework (EditMode/PlayMode) for strict TDD."
---

# Task Context Summary: TCS-0001

## 1. Task Objective & Track
- **Primary Goal**: Establish a clean, human-maintainable Unity 6 architecture and testability foundation for `Virtual-on-revived` before remediating downstream gameplay/physics/GC bugs:
  1. Introduce runtime and editor `.asmdef` assembly definitions with acyclic dependency boundaries.
  2. Standardize all 33 project scripts under `VirtualOnRevived.*` namespaces (specifically removing the colliding `namespace Camera` in `MechCameraController.cs` and eliminating global-namespace runtime classes).
  3. Introduce a shared `IDamageable` contract across `MechHealth`, `DestructibleCrystal`, and `DestructibleBuilding` (plus `MechHealth.OnDeath` and input guards).
  4. Enable Unity Test Framework (`com.unity.test-framework` 1.8.0) with working EditMode/PlayMode test assemblies (removing `EXCLUDE_FROM_COMPILATION` from `PlayModeTests.asmdef` and fixing/migrating `Assets/Editor/ArenaTests.cs`).
- **Selected RPIC Track**: `full` (`TCS -> R -> P/ADR -> TL -> TDD -> Review -> Control`)
- **Referenced Upstream Artifacts (`related`)**: None (first RPIC cycle in repository).

## 2. Relevant Architecture & Stack
- **Affected Layers / Modules**:
  - Unity project root: `Virtual-on-revived/` (nested inside workspace root `c:\Users\frogm\LocalDocuments\Virtual-on-Revived`).
  - Runtime scripts (31 files) under `Virtual-on-revived/Assets/Scripts/{Core,Mech,Health,Combat,Camera,AI,Environment,UI}`.
  - Editor scripts (2 files) under `Virtual-on-revived/Assets/Editor/` (`ArenaTests.cs`, `LevelSceneGenerator.cs`).
  - Tests under `Virtual-on-revived/Assets/Tests/PlayMode/PlayModeTests.asmdef`.
- **Tech Stack & Runtime Constraints**:
  - Unity `6000.6.4f1` (Unity 6), URP `17.6.0`, Input System `1.20.0`, uGUI `2.6.0` + TextMeshPro, AI Navigation `2.0.14`, Test Framework `1.8.0`.
  - **Unity Serialization Constraint**: Moving scripts into `.asmdef` assemblies or renaming namespaces/classes can break serialized `m_Script` references in `.unity` scenes and `.prefab` assets if GUIDs or assembly/namespace bindings are mishandled. Must research safe migration strategy for existing scenes/prefabs (note: `LevelSceneGenerator.cs` also generates scenes programmatically).

## 3. Conventions & Testing Standards
- **Coding Conventions (`conventions.md`)**:
  - Unity C# standards: `[SerializeField] private` fields with `_camelCase` or consistent private naming (to be locked in ADR/conventions), `PascalCase` public API/properties/events, `VirtualOnRevived.<Domain>` namespaces matching folder hierarchy.
- **Testing & Mocking Strategy (`testing.md`)**:
  - Unity Test Framework (`NUnit`) EditMode and/or PlayMode tests executed via Unity CLI (`-runTests -batchmode -nographics`) or `unity-cli` skill.
  - Note: Check Unity Editor CLI availability and scene/prefab GUID impact during Research.

## 4. Known Friction, Risks, or Areas of Concern
- **Relevant Concerns / OFIs**:
  - `namespace Camera` collides with `UnityEngine.Camera`.
  - Global namespace classes: `ObjectPoolManager`, `MechMotor`, `MechFuel`, `MechHealth`, `DetachableArmor`, `ModularArmorDetacher`.
  - `PlayModeTests.asmdef` has `"defineConstraints": ["EXCLUDE_FROM_COMPILATION"]`.
  - `ArenaTests.cs` sits in `Assets/Editor/`, leaks GameObjects/gravity state, and uses reflection for private Unity callbacks.
  - Existing `.unity` scenes and `.prefab` files reference current script GUIDs and namespaces (changing a `MonoBehaviour` namespace in Unity preserves `m_Script` GUID reference, *except* `SerializeReference` or reflection/string lookups — verify in Research).
- **Security / Performance Boundaries**:
  - Zero-GC-friendly design for 3D action game; acyclic `.asmdef` graph to keep domain reload and compile times fast.
