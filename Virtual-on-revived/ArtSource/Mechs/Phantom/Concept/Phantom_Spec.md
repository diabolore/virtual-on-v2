# The Phantom (Stealth / Infiltrator) — Low-Poly 3D Modeling & Visual Breakdown (v3 Tau Stealth Suit / Recon Walker Architecture)

**Source Concept Art:** [Phantom_Concept.jpg](Phantom_Concept.jpg)  
**Reference Architecture:** [Phantom_Reference_Walker.jpg](Phantom_Reference_Walker.jpg)

## 1. Polygon Budget Distribution (Target: ~1,800 – 2,200 Triangles, Arcade / Tactical Recon Walker Low-Poly Style)

| Mesh Group | Triangle Allocation | % of Budget | Modeling & Topology Notes |
| :--- | :---: | :---: | :--- |
| **Top-Heavy Stealth Carapace Hull** | 380 – 460 tris | ~21% | Headless, hunched Tau XV25-style rounded-faceted monocoque upper shell arching over the chassis; includes rear dorsal reactor hump and diagonal splinter-camo UV/geometry bands (no aircraft nosecone, cockpit glass, wings, or tail). |
| **Recessed Multi-Lens Optic Bay & Chin Sensor Dome** | 220 – 260 tris | ~12% | Deeply inset vertical front sensor aperture housing a cluster of 5+ asymmetrical circular/rectangular cyan lenses, twin lower chin barrel sensors, and a suspended ventral hemispherical FLIR/radar dome beneath the chest. |
| **Flanking ECM / Cooling Cheek Pods & Dorsal Vanes** | 220 – 260 tris | ~12% | Bulky left-flank modular ECM/intake housing with vertical radiator louvers and circular maintenance hatch, plus twin compact swept-back dorsal comms/ECM blade antennae on the upper carapace. |
| **Reverse-Jointed Recon Walker Legs & Feet** | 620 – 740 tris | ~34% | Compact central pelvis core; asymmetrical armored upper thighs (featuring a stand-off knee-guard deflector bracket on the right leg); backward-angled lower shin struts; dual cylindrical ankle damper canisters per foot; low-profile 2-prong mechanical skid/cleat feet. |
| **Left Weapon Pylon (Burst-Flechette Pod + Plasma Blink-Blade)** | 260 – 340 tris | ~15% | Articulated left shoulder/side actuator arm carrying a 6-barrel rotary burst-flechette cannon with a rear cylindrical drum magazine, plus an under-barrel retractable single-edged neon-violet plasma blink-blade (~50 tris). |
| **Right Weapon Pylon (3-Port Linear Flechette / Marker Array)** | 100 – 140 tris | ~6% | Starboard side-mounted rectangular 3-bore sub-munitions / target-marker emitter pod projecting forward beside the lower jaw. |

---

## 2. Mechanical Architecture & Silhouette Profile

- **Headless Top-Heavy Recon Walker Silhouette:** Completely eliminates both humanoid ninja proportions (v1) and fighter-jet fuselage/wings/tail (v2) in favor of a compact, hunched **Tau Stealth Suit / tactical bipedal recon walker** silhouette. The entire upper mass forms an armored, forward-leaning oval carapace with an integrated vertical optic cavity at the nose.
- **Sensor-Dense Underbelly & Flanks:** A prominent cylindrical/hemispherical **chin sensor turret** hangs directly between the upper hip joints, flanked by a heavy boxy side-pod with vertical cooling slots and twin short dorsal ECM vanes—giving the upper hull an unmistakable Unmanned/Armored Recon unit profile.
- **Asymmetrical Reverse-Jointed (Digitigrade) Legs:** Lean, functional mechanical walker legs with a standout stand-off armor plate shielding the right knee actuator, exposed hydraulic linkages, twin cylindrical shock absorbers mounted vertically atop the ankles, and flat two-toed mechanical feet.

---

## 3. Color Palette & Material Hex Codes

| Role | Color Name | Hex Code | Material / Shader Treatment |
| :--- | :--- | :---: | :--- |
| **Primary Carapace (Dark)** | Matte Stealth Charcoal | `#262830` | Flat-shaded radar-absorbent base armor with dark cel/ink edge outlines |
| **Camo Stripe Overlay** | Tactical Ash / Slate Grey | `#3B3E46` | Diagonal splinter/tiger-stripe camo bands across the upper carapace dome |
| **Underframe & Joint Metal** | Deep Gunmetal Obsidian | `#1A1C22` | Leg struts, rotary barrels, drum magazine, and hydraulic housings |
| **Primary Emissive (Optics)** | Recon Sensor Cyan / Teal | `#3FF2D8` | Unlit emissive on recessed multi-lens eye cluster (`#B5FFF4` lens cores) and micro status strips |
| **Secondary Emissive (Blade)** | Blink-Blade Neon Violet | `#C44DFF` | Unlit emissive on under-barrel retractable plasma blade (`#F5D6FF` white-violet core) and cheek seam accents |

---

## 4. Weapon Hardpoint Geometry & VFX Notes

1. **Left Side-Mount — 6-Barrel Burst-Flechette Cannon + Under-Slung Plasma Blink-Blade:**
   - **Burst-Flechette Pod:** Compact 6-barrel rotary cluster fed by a heavy rear-mounted cylindrical drum magazine (`#1A1C22` / `#262830`), suspended on a short articulated side-arm pylon beneath the left ECM cheek pod.
   - **Retractable Violet Plasma Blink-Blade:** Mounted directly beneath the rotary barrel assembly as a close-quarters ambush bayonet/blink-blade. Features a compact dark emitter housing and a short, broad tanto-tipped violet energy blade (`#C44DFF` edge glow, `#F5D6FF` core).
2. **Right Side-Mount — 3-Port Sub-Sonic Flechette / Marker Pod:**
   - **Geometry:** Rectangular slab-sided emitter block extending from the right lower carapace cheek, featuring three vertically stacked muzzle bores for silent flechette darts or laser-designator bursts.
