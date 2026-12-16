# 20 2K Stylized Anime Skyboxes & Cloud Domes (Equirectangular 2:1 — CC0-1.0)

![20 2K Stylized Anime Skyboxes Cover](cover_1920x1080.png)

> **Made with [aiboom.ai](https://aiboom.ai/?utm_source=pack08_anime_skyboxes) — 59 AI models at Wholesale Club pricing (`$9/mo`, 60–80% off retail, 100% auto-refund on failed generations).**

**[Live Pure White Interactive 360° Drag-to-Pan Gallery →](https://tenlyra-ai.github.io/aiboom-anime-skyboxes-2k-cc0/)**

A cohesive, **100% CC0 Public Domain** collection of **20 Makoto Shinkai-style 2K (`2048x1024`, `2:1`) 360° equirectangular anime skyboxes & cloud domes** (`40` 2K files: 20 lossless PNG + 20 compressed WebP) engineered for **Blender World Environment, Unity Skybox/Panoramic (Built-In / URP / HDRP), Unreal Engine 5, Godot 4, and Three.js**.

- **License:** `CC0-1.0` Public Domain — free for personal, indie, studio, game jam, and commercial games/films with zero attribution required.
- **Verified Seamless 360° Horizontal Wrapping:** Every skybox is multi-band Laplacian-pyramid seam-blended across the `0° / 360°` boundary (`x=0 ↔ x=2047`) with subtle zenith/nadir pole stabilization so spherical sky domes wrap cleanly with zero vertical cut lines.
- **Unity UPM Ready (`com.aiboom.assets.anime-skyboxes`):** Includes valid `package.json` (`CC0-1.0`) + 1-click [`unity/Editor/AiboomAnimeSkyboxBuilder.cs`](unity/Editor/AiboomAnimeSkyboxBuilder.cs) generating all 20 `Skybox/Panoramic` materials automatically.
- **5 Distinct Anime Sky Moods (4 Domes Each):** Golden Hour Cumulus · Summer Midday Skies · Sakura Dawn & Pastel · Starry Night & Aurora · Cyberpunk Storm & Twilight.

---

## Visual Contact Sheet (All 20 Equirectangular 2:1 Skyboxes)

![All 20 Stylized Anime Skyboxes Contact Sheet](contact_sheet_2560x1440.jpg)

Test seamless 360° horizontal panning right inside your browser (with a 1-click **Jump to 0°/360° Seam** inspector!) in the **[Live GitHub Pages Gallery](https://tenlyra-ai.github.io/aiboom-anime-skyboxes-2k-cc0/)**.

---

## Download (`v1.0.0` GitHub Release)

Download the pre-packaged bundles directly from **[GitHub Release `v1.0.0`](https://github.com/tenlyra-ai/aiboom-anime-skyboxes-2k-cc0/releases/tag/v1.0.0)**:

| Package | Archive | Size | Contents |
|---------|---------|-----:|----------|
| **Complete 2K PNG + WebP + Engine Bundle (Recommended)** | [`aiboom-anime-skyboxes-2k-complete-png-webp-v1.0.0.zip`](https://github.com/tenlyra-ai/aiboom-anime-skyboxes-2k-cc0/releases/download/v1.0.0/aiboom-anime-skyboxes-2k-complete-png-webp-v1.0.0.zip) | `50.99 MB` | All 20 `2048x1024` lossless PNGs + 20 `2048x1024` WebPs, Unity `package.json` + 1-click Material Builder, Blender World script, Unreal guide, manifest & CC0 license |
| **3D Engine Bundle (2K Lossless PNG — Unity / Blender / UE5)** | [`aiboom-anime-skyboxes-2k-png-unity-blender-v1.0.0.zip`](https://github.com/tenlyra-ai/aiboom-anime-skyboxes-2k-cc0/releases/download/v1.0.0/aiboom-anime-skyboxes-2k-png-unity-blender-v1.0.0.zip) | `47.78 MB` | All 20 lossless `2048x1024` PNG skyboxes + Unity Editor builder, Blender World loader & Unreal Engine guide |
| **Web & Three.js Bundle (2K WebP)** | [`aiboom-anime-skyboxes-2k-webp-web-v1.0.0.zip`](https://github.com/tenlyra-ai/aiboom-anime-skyboxes-2k-cc0/releases/download/v1.0.0/aiboom-anime-skyboxes-2k-webp-web-v1.0.0.zip) | `5.34 MB` | All 20 lightweight `2048x1024` WebP skyboxes for Three.js, Babylon.js, PlayCanvas & WebGL games |

---

## Quick Start by Engine

### 1. Blender 4.x / 5.x (World Environment)
- **Option A (1-Click Script):** Open [`blender/load_anime_skybox_world.py`](blender/load_anime_skybox_world.py) in Blender's **Scripting** workspace, point `SKYBOX_PATH` to any `2048x1024` PNG/WebP, and click **Run Script**.
- **Option B (Shader Editor):** Switch Shader Editor to **World** → add **Environment Texture** (`Equirectangular`) → plug into **Background** → **World Output**. Add `Texture Coordinate (Generated) → Mapping` to rotate the sky azimuth along Z.
- Want to generate custom skyboxes & 2K textures right inside Blender? Install the free **[aiboom Blender Addon](https://github.com/tenlyra-ai/blender-aiboom-addon)**.

### 2. Unity 6 / Unity 2021.3+ (Built-In, URP & HDRP)
1. Install via Unity Package Manager (`Add package from git URL`: `https://github.com/tenlyra-ai/aiboom-anime-skyboxes-2k-cc0.git`) OR extract the `2K PNG` ZIP into `Assets/AiboomAnimeSkyboxes/`.
2. Copy `unity/Editor/AiboomAnimeSkyboxBuilder.cs` into your project's `Editor/` folder and run **`Tools → aiboom → Anime Skyboxes → Generate All 20 Skybox Materials`**.
3. Drag any generated `.mat` onto **Window → Rendering → Lighting → Environment → Skybox Material**!
4. Need custom skyboxes or textures directly inside Unity? Install the free **[aiboom Unity SDK](https://github.com/tenlyra-ai/unity-aiboom-sdk)**.

### 3. Unreal Engine 5 / Fab
See [`unreal/UNREAL_SKYBOX_GUIDE.md`](unreal/UNREAL_SKYBOX_GUIDE.md) for 2-minute Unlit Sky Sphere & HDRIBackdrop setup (X-axis `Wrap`, Y-axis `Clamp`, `NoMipmaps`, `Skybox` texture group).

### 4. Three.js / Godot 4
```js
import * as THREE from 'three';

const texture = new THREE.TextureLoader().load('/skyboxes/01_Golden_Hour_Cumulus/shinkai_golden_cumulus_towers.webp');
texture.mapping = THREE.EquirectangularReflectionMapping;
texture.colorSpace = THREE.SRGBColorSpace;
scene.background = texture;
scene.environment = texture;
```
- **Godot 4:** Create a `WorldEnvironment` → `Sky` → `PanoramaSkyMaterial` → assign any `2048x1024` PNG/WebP to `Panorama`.

---

## Complete Skybox Catalog (20 Equirectangular 2:1 Domes · 40 2K Files)

### 01 · Golden Hour Cumulus (`01_Golden_Hour_Cumulus`)

_Towering sunset cumulonimbus clouds, crimson cirrus domes, peach anvil clouds, and golden crepuscular rays._

| # | Skybox Name | Slug | Resolution | Seam MAE | WebP 2K | PNG 2K |
|--:|-------------|------|-----------:|---------:|--------:|-------:|
| 01 | **Shinkai Golden Cumulus Towers** | `shinkai_golden_cumulus_towers` | `2048x1024` | `1.08` | `213.4 KB` | `2.31 MB` |
| 02 | **Crimson Afterglow Cirrus Dome** | `crimson_afterglow_cirrus` | `2048x1024` | `1.06` | `156.4 KB` | `2.34 MB` |
| 03 | **Peach & Violet Anvil Clouds** | `peach_violet_anvil_clouds` | `2048x1024` | `0.98` | `119.2 KB` | `2.16 MB` |
| 04 | **Sunbeam Cloud Sea Sunset** | `sunbeam_cloud_sea_sunset` | `2048x1024` | `1.3` | `220.9 KB` | `2.51 MB` |

### 02 · Summer Midday Skies (`02_Summer_Midday_Skies`)

_Crisp azure Makoto Shinkai summer clouds, cobalt high-altitude cirrus, turquoise afternoon skies, and radiant zenith halos._

| # | Skybox Name | Slug | Resolution | Seam MAE | WebP 2K | PNG 2K |
|--:|-------------|------|-----------:|---------:|--------:|-------:|
| 05 | **Azure Summer Cumulonimbus** | `azure_summer_cumulonimbus` | `2048x1024` | `1.09` | `190.5 KB` | `2.25 MB` |
| 06 | **Cobalt High-Altitude Wisps** | `cobalt_high_altitude_wisps` | `2048x1024` | `1.19` | `144.2 KB` | `2.16 MB` |
| 07 | **Breezy Turquoise Cloud Ring** | `breezy_turquoise_cloud_ring` | `2048x1024` | `1.04` | `153.5 KB` | `2.15 MB` |
| 08 | **Radiant Zenith Halo Clouds** | `radiant_zenith_halo_clouds` | `2048x1024` | `0.97` | `155.8 KB` | `2.1 MB` |

### 03 · Sakura Dawn & Pastel (`03_Sakura_Dawn_And_Pastel`)

_Pastel sakura morning skies, rose-gold sunrise mist, apricot-mint twilight, and opalescent dawn domes._

| # | Skybox Name | Slug | Resolution | Seam MAE | WebP 2K | PNG 2K |
|--:|-------------|------|-----------:|---------:|--------:|-------:|
| 09 | **Pastel Sakura Morning Dawn** | `pastel_sakura_morning_dawn` | `2048x1024` | `0.9` | `140.3 KB` | `2.09 MB` |
| 10 | **Rose-Gold Sunrise Mist** | `rose_gold_sunrise_mist` | `2048x1024` | `0.96` | `101.9 KB` | `2.13 MB` |
| 11 | **Apricot & Mint Early Dawn** | `apricot_mint_twilight_dawn` | `2048x1024` | `0.89` | `120.8 KB` | `2.06 MB` |
| 12 | **Iridescent Pearl Cloud Dawn** | `iridescent_pearl_cloud_dawn` | `2048x1024` | `1.0` | `119.2 KB` | `2.2 MB` |

### 04 · Starry Night & Aurora (`04_Starry_Night_And_Aurora`)

_Vivid starry Tokyo Milky Way domes, emerald-violet aurora borealis mountain twilight, silver full moon, and meteor showers._

| # | Skybox Name | Slug | Resolution | Seam MAE | WebP 2K | PNG 2K |
|--:|-------------|------|-----------:|---------:|--------:|-------:|
| 13 | **Starry Tokyo Milky Way Night** | `tokyo_starry_milkyway_night` | `2048x1024` | `1.72` | `241.1 KB` | `2.63 MB` |
| 14 | **Aurora Mountain Twilight** | `aurora_mountain_twilight` | `2048x1024` | `1.29` | `201.5 KB` | `2.53 MB` |
| 15 | **Silver Moon Midnight Clouds** | `silver_moon_midnight_clouds` | `2048x1024` | `1.4` | `220.6 KB` | `2.63 MB` |
| 16 | **Meteor Shower Sapphire Dome** | `meteor_shower_sapphire_dome` | `2048x1024` | `1.46` | `177.8 KB` | `2.49 MB` |

### 05 · Cyberpunk Storm & Twilight (`05_Cyberpunk_Storm_And_Twilight`)

_Neon magenta-cyan cyberpunk thunderheads, electric violet rainstorms, cobalt-amber twilight oceans, and post-rain teal clearings._

| # | Skybox Name | Slug | Resolution | Seam MAE | WebP 2K | PNG 2K |
|--:|-------------|------|-----------:|---------:|--------:|-------:|
| 17 | **Neon Cyberpunk Storm Clouds** | `neon_cyberpunk_storm_clouds` | `2048x1024` | `0.88` | `123.8 KB` | `2.12 MB` |
| 18 | **Electric Violet Storm Supercell** | `electric_violet_supercell` | `2048x1024` | `0.83` | `113.8 KB` | `2.04 MB` |
| 19 | **Twilight Ocean Cobalt & Amber** | `twilight_ocean_cobalt_amber` | `2048x1024` | `1.21` | `187.8 KB` | `2.45 MB` |
| 20 | **Rain-Clearing Teal & Coral Dusk** | `rain_clearing_teal_coral` | `2048x1024` | `1.03` | `183.5 KB` | `2.26 MB` |


---

## Generate Unlimited Custom Skyboxes & Game Environments

Need alien purple gas giants, winter snow-falling twilight, floating fantasy islands, or bespoke matching PBR terrain textures?

Made with **[aiboom.ai](https://aiboom.ai/?utm_source=pack08_anime_skyboxes)** — 59 AI models at Wholesale Club pricing (`$9/mo`, 60–80% off retail, 100% auto-refund on failed generations).

### License

Dedicated to the Public Domain under **[CC0 1.0 Universal](LICENSE)**. Use freely in personal, indie, studio, and commercial 3D/game projects with zero attribution required.
