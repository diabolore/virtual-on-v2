---
id: "STRUCT"
title: "Project Structure"
status: active
date: 2026-12-07
keywords: [structure, layout, directories]
scope: "cross-cutting"
components: [VirtualOnRevived.Runtime, VirtualOnRevived.Editor, VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode]
related: [ADR-0001, P-0001, C-0001]
---

# Project Structure

## Layout

```text
Virtual-on-Revived/
├── assets/docs/                         # RPIC living documentation & artifact registry
│   ├── INDEX.md                         # Auto-generated RPIC frontmatter registry
│   ├── context/                         # Task Context Summaries (TCS####)
│   ├── research/                        # Research reports (R####)
│   ├── adr/                             # Architecture Decision Records (ADR####)
│   ├── plan/                            # Plans (P####) & Task Lists (TL####)
│   ├── control/                         # Control audits (C####)
│   └── ofi/                             # Process Opportunities for Improvement (OFI####)
└── Virtual-on-revived/                  # Nested Unity 6000.6.4f1 project root
    ├── Packages/manifest.json           # UPM dependencies
    ├── ProjectSettings/                 # Unity engine & build settings
    └── Assets/
        ├── Editor/
        │   ├── VirtualOnRevived.Editor.asmdef
        │   └── LevelSceneGenerator.cs
        ├── Scripts/
        │   ├── VirtualOnRevived.Runtime.asmdef
        │   ├── Core/                    # IDamageable, ArenaBootstrapper, ObjectPoolManager, etc.
        │   ├── Health/                  # MechHealth
        │   ├── Mech/                    # MechPlayerController, MechMotor, MechFuel, Armor
        │   ├── Combat/                  # WeaponBase, WeaponController, TargetingSystem, etc.
        │   ├── Camera/                  # MechCameraController
        │   ├── AI/                      # Bot controllers
        │   ├── Environment/             # DestructibleCrystal, DestructibleBuilding, HazardVent, etc.
        │   └── UI/                      # MainMenuController, SelectionController, GameEndController
        ├── Tests/
        │   ├── EditMode/
        │   │   ├── VirtualOnRevived.Tests.EditMode.asmdef
        │   │   ├── AssemblyDefinitionTestHelper.cs
        │   │   ├── AssemblyTopologyTests.cs
        │   │   ├── EditModeAsmdefReferenceTests.cs
        │   │   ├── NamespaceConventionTests.cs
        │   │   ├── ArenaTests.cs
        │   │   ├── IDamageableContractTests.cs
        │   │   ├── MechHealthTests.cs
        │   │   └── DestructibleTests.cs
        │   └── PlayMode/
        │       ├── VirtualOnRevived.Tests.PlayMode.asmdef
        │       └── PlayModeSmokeTests.cs
        ├── Scenes/                      # Unity .unity scenes
        ├── Prefabs/                     # Unity .prefab assets
        └── TutorialInfo/                # Default URP template sample (outside project assemblies)
```

## Directory Responsibilities

| Directory | Responsibility |
| :--- | :--- |
| `Virtual-on-revived/Assets/Scripts/` | All gameplay runtime C# scripts compiled into `VirtualOnRevived.Runtime.asmdef` under `VirtualOnRevived.<Domain>`. |
| `Virtual-on-revived/Assets/Editor/` | Editor-only C# tooling compiled into `VirtualOnRevived.Editor.asmdef` (`Editor` platform only). |
| `Virtual-on-revived/Assets/Tests/EditMode/` | Fast NUnit EditMode tests (`VirtualOnRevived.Tests.EditMode.asmdef`). |
| `Virtual-on-revived/Assets/Tests/PlayMode/` | Runtime PlayMode tests (`VirtualOnRevived.Tests.PlayMode.asmdef`). |
| `Virtual-on-revived/Assets/TutorialInfo/` | Untouched URP sample scripts isolated outside project `.asmdef` assemblies. |
| `assets/docs/` | Living architecture/stack/conventions/testing/concerns docs and RPIC governance artifacts. |

## Entry Points & Key Files

| Type | Path | Purpose |
| :--- | :--- | :--- |
| **Runtime Assembly** | `Virtual-on-revived/Assets/Scripts/VirtualOnRevived.Runtime.asmdef` | Primary runtime assembly (`rootNamespace: VirtualOnRevived`) |
| **Editor Assembly** | `Virtual-on-revived/Assets/Editor/VirtualOnRevived.Editor.asmdef` | Editor-only assembly (`LevelSceneGenerator.cs`) |
| **Damage Contract** | `Virtual-on-revived/Assets/Scripts/Core/IDamageable.cs` | Shared polymorphic damage interface |
| **UPM Manifest** | `Virtual-on-revived/Packages/manifest.json` | Unity package dependency versions |
| **Artifact Index** | `assets/docs/INDEX.md` | Frontmatter registry of all RPIC artifacts |
