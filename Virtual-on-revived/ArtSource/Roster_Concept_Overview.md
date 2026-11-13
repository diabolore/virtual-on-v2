# Robot Roster — Concept Overview & Modeling Reference

This directory (`Virtual-on-revived/ArtSource/`) sits outside `Assets/` so Unity's `AssetDatabase` does not import raw concept images, markdown specs, or `.blend` work-in-progress files. Export game-ready `.fbx` meshes and packed URP textures into `Virtual-on-revived/Assets/_Project/Art/Mechs/[MechName]/`.

---

## Roster Summary & Comparison

| Mech | Archetype | Posture & Silhouette Key | Primary Palette | Target Tri Budget | Concept Render | Spec Sheet |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **The Vanguard** | Balanced All-Rounder | Upright, symmetrical pauldrons, V-crest | Blue / White / Yellow | ~1,200–1,500 tris | [Vanguard_Concept.jpg](Mechs/Vanguard/Concept/Vanguard_Concept.jpg) | [Vanguard_Spec.md](Mechs/Vanguard/Concept/Vanguard_Spec.md) |
| **The Bastion** | Heavy Artillery / Tank | Wide A-stance, bunker cowl, twin dorsal cannons | Olive / Gunmetal / Orange | ~2,200–2,800 tris | [Bastion_Concept.jpg](Mechs/Bastion/Concept/Bastion_Concept.jpg) | [Bastion_Spec.md](Mechs/Bastion/Concept/Bastion_Spec.md) |
| **The Zephyr** | Airborne Speedster | Reverse-joint legs, jet-intake core, X-wings & missile pods | White / Cyan / Magenta | ~2,200–2,600 tris | [Zephyr_Concept.jpg](Mechs/Zephyr/Concept/Zephyr_Concept.jpg) | [Zephyr_Spec.md](Mechs/Zephyr/Concept/Zephyr_Spec.md) |
| **The Striker** | Rushdown / Melee | Protruding cockpit core, hydraulic pile-bunker plasma rams | Crimson / Gunmetal / Hazard Yellow | ~2,000–2,600 tris | [Striker_Concept.jpg](Mechs/Striker/Concept/Striker_Concept.jpg) | [Striker_Spec.md](Mechs/Striker/Concept/Striker_Spec.md) |
| **The Phantom** | Stealth / Infiltrator | Tau-style top-heavy sensor carapace, chin turret, digitigrade walker | Charcoal / Urban Camo / Violet / Cyan | ~1,800–2,200 tris | [Phantom_Concept.jpg](Mechs/Phantom/Concept/Phantom_Concept.jpg) | [Phantom_Spec.md](Mechs/Phantom/Concept/Phantom_Spec.md) |

---

## Combat Movesets & Gameplay Profiles

### 1. The Vanguard (Balanced All-Rounder)
- **Right Weapon (Primary):** **Burst Rifle** – Fires 3-round bursts of plasma. Reliable damage and tracking at mid-range.
- **Left Weapon (Support):** **Arc Grenade** – Throws an explosive energy grenade in a high arc to flush enemies from cover.
- **Center Weapon (Special):** **Crescent Wave** – Swings its sword to emit a wide horizontal energy projectile that pierces destructible obstacles.
- **Melee:** Standard, quick horizontal slash with an energy sword.

### 2. The Bastion (Heavy Artillery / Tank)
- **Right Weapon (Primary):** **Flak Bazooka** – Fires heavy explosive rounds with splash damage.
- **Left Weapon (Support):** **Crawler Mines** – Deploys 3 ground-hugging mines that slowly track the enemy.
- **Center Weapon (Special):** **Twin Orbital Lasers** – Roots in place and fires a high-damage twin laser blast from its shoulders.
- **Melee:** Slow, high-damage overhead crush that breaks guard.

### 3. The Zephyr (Airborne Speedster)
- **Right Weapon (Primary):** **Homing Darts** – Rapidly fires low-damage energy darts that aggressively track the opponent.
- **Left Weapon (Support):** **Spread Laser** – Fires a horizontal fan of lasers while dashing sideways.
- **Center Weapon (Special):** **Dive Bomb Barrage** – Leaps high into the air and unleashes a barrage of micro-missiles downward.
- **Melee:** Fast, multi-hitting flurry of dual plasma lance/blade strikes with instant recovery.

### 4. The Striker (Rushdown / Melee Specialist)
- **Right Weapon (Primary):** **Scatter Gun** – Shotgun-like burst of shrapnel with massive point-blank damage.
- **Left Weapon (Support):** **EMP Disk** – Fast disk that temporarily disables enemy dash thrusters or lock-on.
- **Center Weapon (Special):** **Thruster Charge** – Armored gap-closing tackle that transitions into a pile-bunker impact.
- **Melee:** High-impact combos using hydraulic twin-spike plasma pile-bunkers.

### 5. The Phantom (Stealth / Infiltrator)
- **Right Weapon (Primary):** **Flechette Burst** – Tight fan of 3 silent, high-velocity energy flechettes with no muzzle flash.
- **Left Weapon (Support):** **Holo-Decoy** – Spawns a stationary holographic clone that draws enemy auto-lock for 3 seconds.
- **Center Weapon (Special):** **Mirage Cloak** – Activates active camo for 4 seconds (or until attacking), breaking enemy lock-on and granting bonus critical damage on exit.
- **Melee:** **Blink Strike** – Rapid short-range teleport slash with the under-slung violet plasma blink-blade that strikes from behind.
