# The Striker (v2) — Low-Poly 3D Modeling & Visual Breakdown

**Source Concept Image:** [Striker_Concept.jpg](Striker_Concept.jpg)
**Archetype:** Rushdown / Melee Specialist (Industrial Armored Core / MechWarrior-Style Brawler)

---

## 1. Polygon Budget Distribution (Target: ~2,000–2,600 Tris)

| Component Group | Tri Budget | Share | Geometry & Shading Notes |
| :--- | :--- | :--- | :--- |
| **Industrial Cockpit Block & Sensor Pod** | 340–420 tris | ~16% | Forward-jutting angular chassis core with twin recessed louver vents, lower tubular crash bar, amber marker lights, and a low-profile cowled sensor turret housing a 3-lens triangular cyan optical array (zero humanoid head/neck anatomy). |
| **Shoulders & Hydraulic Pile-Bunker Arms** | 640–820 tris | ~32% | Boxy bevelled shoulder blocks with hazard-stripe trim; exposed twin hydraulic piston upper arms and recoil-rail forearms terminating directly in heavy rectangular gunmetal/crimson pile-bunker ram housings (no humanoid hands or fingers). |
| **Twin Plasma-Ram Spikes (x2 Arms)** | 120–160 tris | ~6% | Dual conical/faceted superheated plasma-ram spikes protruding from each forearm housing muzzle (`4 spikes total`), 6–8 radial segments per spike. |
| **Dorsal & Leg Thruster Nacelles** | 380–480 tris | ~19% | Twin high-mounted angled dorsal booster pods with cylindrical nozzles, under-chassis auxiliary thruster bell, and heavy rear-facing cylindrical booster nacelles mounted behind both calves. |
| **Pelvis, Hydraulic Legs & Split Feet** | 520–720 tris | ~27% | Industrial central pelvis block with cylindrical hip joints, slab-armored thighs and floating knee guards, exposed twin hydraulic shin actuators, and split front/rear cleated stabilizer feet. |

---

## 2. Silhouette Profile & Non-Humanoid Architecture

- **Primary Shape Language:** Heavy industrial demolition / rushdown war machine (Armored Core / MechWarrior aesthetic)—completely non-humanoid, replacing human anatomy with an angular forward-projecting cockpit hull, exposed hydraulic actuators, and handless weaponized ram pods.
- **Key Silhouette Anchors:**
  - **Cockpit & Dorsal Profile:** Flat-topped armored sensor hood recessed into a wedged forward-thrusting torso block, flanked by high-cantilevered twin dorsal rocket pods.
  - **Arm & Weapon Profile:** Exposed dual-cylinder hydraulic struts linking boxy shoulder blocks to massive rectangular pile-bunker/plasma-ram blocks tipped with twin glowing orange energy spikes.
  - **Lower Chassis Profile:** Digitigrade-inspired industrial piston legs with protruding rectangular knee shields, rear-jutting cylindrical calf thruster nacelles, and wide two-part cleated ground-anchor feet.
- **Roster Distinction:** Immediately distinct from *Vanguard* (humanoid rifle/sword), *Bastion* (shoulder-cannon artillery fortress), *Zephyr* (winged reverse-joint flyer), and *Phantom* (Tau-style stealth recon walker) via its exposed hydraulic ram arms, forward bulldozer-like cockpit block, and twin-spike plasma pile-bunkers.

---

## 3. Color Palette & Material Hex Codes

| Role | Color Name | Hex Code | Material / Shader Treatment |
| :--- | :--- | :--- | :--- |
| **Primary Chassis Armor** | Weathered Industrial Crimson | `#8F2D2A` | Matte painted heavy steel (`roughness: 0.7`), crisp bevelled panel seams and edge wear. |
| **Armor Highlight** | Oxide Red-Orange | `#B3423C` | Top-facing angled cockpit, shoulder, and thigh planes catching overhead studio light. |
| **Mechanical Frame & Rams** | Heavy Gunmetal Steel | `#4A4D52` | Pile-bunker muzzle blocks, intake louvers, thruster bells, hip/knee drums, and foot cleats. |
| **Hydraulic Pistons & Pipes** | Machined Chrome / Iron | `#7A7F87` / `#26282C` | Exposed twin upper-arm/forearm recoil rods, shin hydraulic cylinders, and lower torso crash bar. |
| **Hazard Markings** | Industrial Caution Yellow | `#D9A726` | Diagonal black/yellow (`#1C1D20` / `#D9A726`) hazard stripes on shoulder rims, lower thighs, and calf pods. |
| **Plasma-Ram Emissives** | Superheated Plasma Amber | `#FFF3B8` -> `#FF7B1A` | High-intensity bloom shader on the 4 conical plasma-ram spikes and recessed torso marker lights. |
| **Optical Sensor Array** | Telemetry Cyan | `#7CEEFF` | Emissive circular lenses in the 3-optic nose cluster under the cockpit hood. |

---

## 4. Weapon & Actuator Geometry Notes (Hydraulic Pile-Bunker / Plasma-Ram Arms)

- **Handless Weapon Integration:** Instead of manipulators or fists, each forearm is a dedicated dual-rail hydraulic ram assembly (`2 parallel cylindrical guide rods + armored outer sleeve`) driving a heavy rectangular strike block.
- **Twin Plasma-Ram Spikes:** Each strike block houses two parallel tapered conical emitters projecting superheated amber-orange plasma spikes (`#FFF3B8` core, `#FF7B1A` outer glow) designed for high-velocity thruster-assisted ramming and armor-piercing melee strikes.
- **Propulsion Coupling:** The oversized dorsal thruster pods and rear calf thruster nacelles align along the forward lunge vector of the pile-bunker arms, visually reinforcing its burst-dash rushdown combat role.
