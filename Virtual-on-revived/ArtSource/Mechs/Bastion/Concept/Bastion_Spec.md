# The Bastion — Low-Poly 3D Modeling & Visual Breakdown

- **Concept Art Source**: [Bastion_Concept.jpg](Bastion_Concept.jpg)
- **Archetype**: Heavy Artillery / Tank ("Walking Fortress")

## 1. Polygon Budget Distribution (Target: ~2,200–2,800 Tris)

| Component Group | Tri Budget | % Share | Modeling & Topology Notes |
| :--- | :--- | :--- | :--- |
| **Torso & Armored Cowl** | 450–550 | ~20% | Thick chamfered chest block with an overhanging hexagonal bunker hood housing a deeply recessed visor head (80–100 tris for the head). Flat-shaded bevels, zero smooth groups. |
| **Pauldrons & Arms** | 400–500 | ~18% | Boxy tiered shoulder blocks with raised louver vents (3 extruded wedges per shoulder); thick rectangular upper/lower arm segments and chunky 4-segment articulated fingers on the left fist. |
| **Lower Body & Legs** | 650–800 | ~28% | Wide-stanced pelvis block, heavy trapezoidal thigh plates, exposed 8-sided cylindrical knee joints, flared greaves with ankle guard blocks, and wide flat-planted split-toe Sabaton feet. |
| **Twin Shoulder Cannons** | 450–550 | ~20% | Dual dorsal/shoulder-mounted orbital laser cannons: rectangular breech housing, rear counterweight blocks, and stepped 8-sided octagonal barrels with recessed muzzle bores. |
| **Flak Bazooka & Forearm Shields** | 300–400 | ~14% | Angular slab-sided flak bazooka (right hand) with octagonal muzzle brake, under-barrel magazine box, and front sling loop; twin thick beveled kite/slab blast shields mounted to both outer forearms. |

## 2. Silhouette Profile
- **Primary Read**: Hulking, top-heavy trapezoid/fortress silhouette with an unmistakable wide A-stance and elevated twin dorsal cannon barrels extending the upper profile forward and upward.
- **Head/Neck**: No exposed neck silhouette; the compact visor head sits inside a thick armored roll-cage/cowl integrated directly into the upper torso.
- **Limb Proportions**: Stocky, high-volume limbs with flared lower legs and dual forearm blast shields that dramatically widen the horizontal profile from all camera angles.

## 3. Color Palette & Surface Materials (Flat/Faceted Shading)

| Role | Color Name | Hex Code | Usage |
| :--- | :--- | :--- | :--- |
| **Primary Armor** | Olive Drab | `#586338` | Main chest cowl, thigh plates, greaves, forearm shields, cannon housings, shoulder armor. |
| **Secondary Armor (Highlight/Light Facet)** | Sage Olive | `#717D4B` | Upward-facing chamfered planes, shield edges, foot armor tops. |
| **Armor Shadow / Recess** | Deep Moss / Dark Olive | `#363E22` | Under-bevels, cowl interior, recessed armor vents. |
| **Mechanical Frame & Barrels** | Gunmetal Grey | `#5A5E63` | Cannon barrels, flak bazooka receiver/barrel, knee joints, ankle actuators, fist segments. |
| **Dark Structural Inner Frame** | Charcoal Iron | `#2F3237` | Joint sockets, cannon muzzles, waist linkages, shield inner brackets. |
| **Hazard & Trim Accents** | Industrial Orange | `#D97A24` | Shoulder louver vents, chest/thigh hazard stripes, knee warning triangles, shin/skirt trim. |
| **Emissive Visor / Sensors** | Crimson Laser Glow | `#FF221A` | Recessed T-visor slit and chest sensor slot (unlit emissive material). |

## 4. Weapon & Equipment Geometry Notes
- **Twin Shoulder Orbital Laser Cannons**: Mounted on vertical gunmetal trunnion brackets behind the pauldrons (`15°` upward pitch capability). Barrels use 8-sided cylinders (`octagonal` cross-section) with 3 stepped diameter rings and an inset dark bore face to preserve the crisp Virtual-On arcade faceted look without high-poly curves.
- **Heavy Flak Bazooka (Right Hand)**: Rigid rectangular receiver body transitioning into an 8-sided heavy barrel with a squared sight block on top, an angled box magazine underneath, and a low-poly rectangular sling bail beneath the muzzle.
- **Dual Forearm Blast Shields (Left & Right)**: Thick, multi-faceted hexagonal armor slabs attached via dark gunmetal standoffs to the outer forearms; angled outward at `~25°` to deflect incoming fire and reinforce the heavy tank silhouette even while firing the bazooka.
