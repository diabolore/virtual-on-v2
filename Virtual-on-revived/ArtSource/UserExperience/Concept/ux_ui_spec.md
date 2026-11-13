# User Experience & UI Design Spec — Virtual-On Revived

## 1. Visual Direction & Color Tokens
Aligned with `ArtSource/FuturisticCityConcept/Concept/city_concept_art_spec.md` (twilight/dusk neo-metropolitan orbital combat district, 5000K key light, deep indigo fog):

| Token | Hex | Usage |
| :--- | :--- | :--- |
| `Surface.CarbonAlloy` | `#1F242E` | Primary HUD panels, menu cards (80–90% opacity) |
| `Border.TitaniumCeramic` | `#C8D2DE` | Structural trim, 9-slice chamfers, primary typography |
| `Accent.NeonCyan` | `#00D9FF` | Active lock-on, fuel/boost, ready states, selection focus |
| `Accent.HazardOrange` | `#FF730D` | Low armor (<25%), melee lunge range, EMP/jammed alerts, primary CTAs |

## 2. Concept Art Deliverables (`ArtSource/UserExperience/Concept/`)
- `hud_combat_concept.jpg` — 16:9 Combat HUD mockup (1v1 arena layout)
- `mech_select_concept.jpg` — 16:9 Mech Selection & 4-Weapon Loadout inspector
- `main_menu_concept.jpg` — 16:9 Title / Main Menu screen
- `ui_kit_callout_sheet.jpg` — Modular UI Kit (reticles, bars, weapon slots, buttons, typography)

## 3. Screen Flow & Unity Script Mapping
1. **Main Menu** (`Assets/Scripts/UI/MainMenuController.cs`)
   - Left-aligned vertical tactical stack (`VERSUS ARENA`, `TRAINING`, `MECH HANGAR`, `SETTINGS`, `QUIT`) over heroic mech silhouette.
2. **Mech Selection** (`Assets/Scripts/UI/SelectionController.cs`, `MechSelectionButton.cs`)
   - 5-mech roster strip (`Vanguard`, `Bastion`, `Zephyr`, `Striker`, `Phantom`) populated from `MechDatabase`.
   - Telemetry panel: Health, Speed, Mobility bars + 4-weapon loadout breakdown (Right/Primary, Left/Support, Center/Special, Melee).
3. **Combat HUD** (`Assets/Scripts/UI/MechHUD.cs`)
   - **Top-Left:** Armor/HP (`MechHealth.OnHealthChanged`, `maxHealth = 1000f`) + Boost/Fuel (`MechFuel.OnFuelChanged`, `maxFuel = 100f`, recharge delay `3f`).
   - **Top-Center:** Match timer & round pips (`GameManager`).
   - **Top-Right:** Locked target mini-telemetry (`TargetingSystem`, distance & enemy HP).
   - **Center:** Dynamic Lock-On Reticle (`TargetingSystem`, `targetingRadius = 50f`; shifts to Hazard Orange within `LaserSword.lungeRange = 15f`, fractures on EMP/Cloak break).
   - **Bottom-Right:** 4-Weapon cluster (`WeaponController`, `MachineGun.OnAmmoChanged` `maxAmmo = 100`, cooldown/ready states).
4. **Pause & Match End** (`Assets/Scripts/UI/GameEndController.cs`)
   - Modal overlay: `<MechName> WINS!` / `DRAW`, Rematch, Main Menu.

## 4. Unity Implementation Notes
- **9-Slice & Export Target:** Export final sliced sprites/textures to `Assets/_Project/Art/UI/` (keep raw `.psd`/`.fig`/`.png` sources in `ArtSource/UserExperience/`).
- **Safe Area & Split-Screen:** Anchor HUD clusters to corners with `48px` (1080p) safe-area margin; support `CameraRig_SplitScreen.prefab` by scaling top/bottom clusters to compact mode when viewport height < 60%.
- **Typography:** Geometric sans-serif for headers (`Orbitron` / `Rajdhani`-style) and tabular monospace for HP, ammo, fuel, and distance readouts to prevent jitter.
