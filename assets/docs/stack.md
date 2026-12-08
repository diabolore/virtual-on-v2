---
id: "STACK"
title: "Tech Stack"
status: active
date: 2026-11-24
keywords: [stack, runtime, frameworks, dependencies]
scope: "cross-cutting"
components: [VirtualOnRevived.Runtime, VirtualOnRevived.Editor, VirtualOnRevived.Tests.EditMode, VirtualOnRevived.Tests.PlayMode]
related: [R-0001, ADR-0001, C-0001]
---

# Tech Stack

## Core Runtime

| Component | Choice | Version / Details |
| :--- | :--- | :--- |
| Engine | Unity 6 | `6000.6.4f1` |
| Language | C# | Unity 6 C# / .NET Standard 2.1 scripting backend |
| Render Pipeline | Universal Render Pipeline (URP) | `com.unity.render-pipelines.universal` `17.6.0` |
| Platform | Windows (Development) | Desktop 3D Arena Action Game |
| Package Mgr | Unity Package Manager (UPM) | `Virtual-on-revived/Packages/manifest.json` |

## Frameworks & Libraries

| Domain | Choice | Version / Details |
| :--- | :--- | :--- |
| Input | Unity Input System | `com.unity.inputsystem` `1.20.0` (`Unity.InputSystem`) |
| UI | Unity uGUI + TextMeshPro | `com.unity.ugui` `2.6.0` (`Unity.TextMeshPro`) |
| Navigation / AI | Unity AI Navigation | `com.unity.ai.navigation` `2.0.14` |
| Testing | Unity Test Framework (NUnit) | `com.unity.test-framework` `1.8.0` (`nunit.framework.dll`) |
| CLI / Automation | Unity CLI + Pipeline | `unity` CLI `1.0.0-beta.13` + `com.unity.pipeline` `0.8.0-exp.1` |

## Build & Deployment

| Aspect | Choice | Details |
| :--- | :--- | :--- |
| Build Tool | Unity Editor / `unity-cli` | 4-assembly `.asmdef` compilation (`VirtualOnRevived.Runtime`, `Editor`, `Tests.EditMode`, `Tests.PlayMode`) |
| Compile Check | `unity recompile` | `unity recompile --project-path Virtual-on-revived --format json` |
| Local Test Runner | `unity command run_tests` | Live execution against running Unity Editor (`com.unity.pipeline`) |
| Headless CI | `unity test` | `unity test --project-path Virtual-on-revived --mode EditMode` / `PlayMode` (when Editor is closed) |

## Key Dependencies

| Name | Type | Purpose |
| :--- | :--- | :--- |
| `com.unity.render-pipelines.universal` (`17.6.0`) | Core | URP rendering and Lit shaders |
| `com.unity.inputsystem` (`1.20.0`) | Core | Player mech and camera input (`Unity.InputSystem` `.asmdef` reference) |
| `com.unity.ugui` (`2.6.0`) | Core | Canvas UI and TextMeshPro (`Unity.TextMeshPro` `.asmdef` reference) |
| `com.unity.ai.navigation` (`2.0.14`) | Core | NavMesh / AI pathfinding support |
| `com.unity.test-framework` (`1.8.0`) | Dev | EditMode and PlayMode NUnit test runner |
| `com.unity.pipeline` (`0.8.0-exp.1`) | Dev | Live Editor RPC bridge for `unity-cli` compile and test commands |
| `com.unity.timeline` (`6.6.0`) | Core | Cutscene / timeline sequencing |
