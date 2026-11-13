# Virtual-On Revived — Futuristic Cityscape Concept Art & Design Spec

## 1. Hero Environment Keyframe

![Virtual-On Revived Cityscape Arena Concept](futuristic_city_keyframe.jpg)

### Visual Direction & Atmosphere
- **Setting**: High-density neo-metropolitan commercial district converted into an orbital combat testing zone.
- **Time & Lighting**: Twilight / dusk (5000K key light with deep indigo atmospheric fog and high-contrast ambient fill).
- **Color Palette**: Dark carbon alloy (`#1F242E`), titanium ceramic plating (`#C8D2DE`), high-intensity cyan emission (`#00D9FF`, 2.2x boost), warning hazard orange (`#FF730D`).
- **Gameplay Sightlines**: Multi-lane wide ground plaza designed for high-speed lateral dashing, elevated transit overpasses creating verticality, and tiered architectural setbacks breaking long-range missile lock-ons.

---

## 2. Modular Architecture & Prop Production Sheet

![Modular Architecture Callout Sheet](modular_architecture_callout_sheet.jpg)

### Asset Breakdown & Tactical Functions

| Asset Name | Target Dimensions (W x D x H) | Cover Class | Tactical Combat Function |
| :--- | :--- | :--- | :--- |
| **Spire Skyscraper A** | 14m x 14m x 28m | Full High Cover | Breaks targeting lock-on; tiered setbacks allow vertical jump-landing and sniper vantage points. |
| **Monolith B (Data Server)** | 16m x 16m x 18m | Heavy Solid Cover | Indestructible central arena anchor; chamfered corners enable circle-strafing gunfights. |
| **Energy Pylon C** | 8m x 8m x 15m | Partial / Penetrated Cover | Open truss structure; laser beams and splash damage can partially pass through frame. |
| **Fortified Bunker D** | 12m x 10m x 5.5m | Low-to-Mid Cover | Angled roof ramp enables mechs to slide, dash, or jump over without losing momentum. |
| **Cyber Barricade** | 6m x 1.5m x 2.2m | Low Dash Cover | Destructible low barricade for quick dash-cancel protection against projectile bursts. |

---

## 3. Production Material Specifications (Unity URP Lit)

Configured in `Assets/Art/City/Materials/`:

- **`Mat_City_DarkAlloy.mat`**: Smoothness `0.75`, Metallic `0.85`, Albedo `(0.12, 0.14, 0.18)`.
- **`Mat_City_LightPlating.mat`**: Smoothness `0.50`, Metallic `0.30`, Albedo `(0.78, 0.82, 0.88)`.
- **`Mat_City_NeonCyan.mat`**: Emissive HDR `(0, 1.5, 2.2)`, Keyword `_EMISSION`.
- **`Mat_City_NeonOrange.mat`**: Emissive HDR `(2.2, 0.9, 0.1)`, Keyword `_EMISSION`.
- **`Mat_City_GlassDark.mat`**: Smoothness `0.95`, Metallic `0.90`, Albedo `(0.05, 0.10, 0.16)`.
- **`Mat_City_RoadGrid.mat`**: Smoothness `0.40`, Metallic `0.50`, Albedo `(0.08, 0.09, 0.12)`.
