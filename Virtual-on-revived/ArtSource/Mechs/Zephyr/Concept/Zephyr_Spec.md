# The Zephyr (v2) — Low-Poly 3D Modeling & Visual Breakdown

**Concept Art Reference:** [Zephyr_Concept.jpg](Zephyr_Concept.jpg)
**Archetype:** Airborne Speedster / Reverse-Joint High-Mobility Interceptor (Armored Core / MechWarrior Aesthetic)

---

## 1. Polygon Budget Distribution (Target: ~2,600 Triangles — Arcade Low-Poly Mecha Tier)

| Component Group | Triangle Budget | % of Total | Geometry & Topology Notes |
| :--- | :---: | :---: | :--- |
| **Sensor-Pod Head Turret** | 180 tris | 7% | Low-profile octagonal recon pod with recessed central circular camera lens, side sensor vents, and dual angled whip antennae (zero humanoid facial features). |
| **Fighter-Fuselage Core & Intakes** | 460 tris | 18% | Forward-jutting aircraft nosecone torso with faceted armored canopy glass, lower air-scoop, and twin flanking cylindrical turbofan intake cowlings with 8-blade fan disks. |
| **X-Wing Airfoils & Dorsal Missile Pods** | 680 tris | 26% | Swept variable-geometry upper/lower X-wings + twin shoulder-mounted 6-tube box missile pods (`2x3` recessed warhead caps per pod). |
| **Manipulator Arms & Hardpoint Pylons** | 500 tris | 19% | Exposed gunmetal elbow actuators, boxy white/cyan upper/forearm housings, exterior forearm weapon pylons, cylindrical emitter barrels, and left-arm 6-barrel micro-gatling cluster. |
| **Reverse-Joint (Digitigrade) Legs & Talons** | 780 tris | 30% | Angular armored thigh blocks, reverse-articulated gunmetal hydraulic shin struts + piston rods, ankle-mounted rear vernier thruster cones, and split two-toe claw feet with rear stabilizer heels. |
| **Total** | **2,600 tris** | **100%** | Hard-edged flat/faceted shading with crisp mechanical panel seams; zero smooth-skinned organic proportions. |

---

## 2. Non-Humanoid Mechanical Architecture & Silhouette Profile

- **Aircraft-Fuselage Torso & Sensor-Pod Head:** Replaces humanoid chest/head proportions with an interceptor nosecone core featuring framed dark cockpit glazing and twin forward turbine intakes. A compact, turret-like sensor pod sits recessed between the dorsal pylons.
- **Macro Silhouette (Front/3-Quarter):** Unmistakable **reverse-jointed interceptor silhouette**—wide X-wing dorsal airfoils and twin boxy shoulder missile racks crown a forward-cantilevered fuselage, balanced on tall, backward-canting digitigrade mechanical legs.
- **Reverse-Joint (Digitigrade) Leg Kinematics:**
  - **Upper Thigh:** Heavy slab-sided white/cyan armor housing hanging from a narrow central pelvis block.
  - **Knee & Tibia Linkage:** Exposed dark gunmetal double-strut frame with parallel silver hydraulic pistons extending backward to an elevated hock joint.
  - **Tarsus, Ankle Thrusters & Foot:** Vertical lower-ankle armor cuff housing downward-angled rear jump-jet nozzles (emitting magenta ground-wash plumes) and terminating in two-pronged mechanical toe talons + an articulated rear heel pad.

---

## 3. Color Palette & Material Hex Codes

| Role | Color Name | Hex Code | Surface / Shader Treatment |
| :--- | :--- | :---: | :--- |
| **Primary Airframe Plating** | Interceptor White | `#EBF0F8` | Clean matte-satin faceted panels with cool lavender-grey (`#A8B4CC`) shadow facets. |
| **High-Speed Stripe Trim** | Aero Cyan | `#0CB8F0` | High-visibility chevron stripes across shoulder pauldrons, thigh armor, and ankle cuffs. |
| **Wing Edge & Nose Accent** | Cobalt Flight Blue | `#2060D8` | Deeper blue trim along wing trailing/leading bevels, nosecone side panels, and hip blocks. |
| **Mechanical Frame & Actuators** | Hydraulic Gunmetal | `#343844` | Dark metallic grey for exposed leg struts, elbow joints, turbine fans, and weapon barrels. |
| **Canopy Glass & Recessed Bays** | Cockpit Obsidian | `#1A2230` | Dark low-roughness faceted canopy glazing and missile tube interiors. |
| **Missile Warhead Caps** | Ordnance Red | `#D93829` | Distinct red warhead tips inside the twin 6-pack dorsal launcher pods. |
| **Plasma Blades & Thruster Plumes** | Hyper Magenta / Pink Core | `#FF2AE6` / `#FFD6FA` | Additive emissive plasma energy lances and ankle jump-jet exhaust flares. |

---

## 4. Hardpoint Weapon Pylons & Ordnance Geometry Notes

- **Right Forearm Twin-Barrel Plasma Lance Pylon (140 tris):**
  - Side-mounted gunmetal hardpoint bracket carrying **two parallel cylindrical emitter barrels** stacked over-under, projecting twin needle-tapered magenta plasma blades (`#FF2AE6` outer glow, `#FFD6FA` core).
- **Left Forearm Plasma Blade + Rotary Gun Cluster (160 tris):**
  - Outer forearm hardpoint pylon mounting a **single heavy cylindrical plasma blade emitter** paired with an under-slung **6-barrel micro-gatling actuator** integrated around the wrist housing.
- **Dorsal Shoulder 6-Tube Micro-Missile Pods (180 tris total):**
  - Two canted rectangular launcher boxes mounted on dorsal shoulder pylons, each housing a `3x2` grid of recessed warhead caps (`#D93829`) for mid-air salvo suppression.
- **Ankle Jump-Jet Verniers (60 tris total):**
  - Cylindrical thruster bells mounted to the rear of each lower leg cuff, firing angled magenta-white booster cones toward the deck for rapid lateral dash-cancels and aerial recovery.
