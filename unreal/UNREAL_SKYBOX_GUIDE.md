# Unreal Engine 5 — Equirectangular Anime Skybox Setup

All 20 textures in this pack are true `2048x1024` (`2:1`) equirectangular panoramas with seamless horizontal `0° / 360°` wrapping.

## Method 1: Unlit Inverted Sky Sphere Material (Fastest — Anime / Stylized Look)

1. Import any `2048x1024` PNG skybox into your Content Browser (e.g., `/Game/AiboomAnimeSkyboxes/`).
2. Double-click the Texture:
   - **sRGB:** Enabled (`true`)
   - **Mip Gen Settings:** `NoMipmaps`
   - **Texture Group:** `Skybox`
   - **X-axis Tiling Method:** `Wrap`
   - **Y-axis Tiling Method:** `Clamp`
3. Create a new Material `M_AnimeSkybox_Master`:
   - **Material Domain:** `Surface`
   - **Shading Model:** `Unlit`
   - **Two Sided:** `true`
   - Add a `CameraVector` (or `WorldPosition` normalized) → `CustomReflectionVector` / `LongLatToUV` (`MaterialFunction /Engine/Functions/Engine_MaterialFunctions01/Coordinates/VectorToRadialValue` or `LongLat` projection):
     - Simplest built-in node: **`TextureSampleParameter2D`** driven by **`LongLat` UVs** on Unreal's built-in `Engine/EngineSky/SM_SkySphere` (UV0 is already equirectangular!).
   - Multiply `RGB` by a scalar parameter `Brightness` (`1.0` default) and connect to **Emissive Color**.
4. Place `SM_SkySphere` in your level (scale `5000, 5000, 5000`), assign a Material Instance of `M_AnimeSkybox_Master`, and swap any of the 20 textures in 1 click.

## Method 2: SkyLight Cubemap Illumination

1. Convert any PNG to `.hdr` (or import as Cube via `HDRIBackdrop` plugin) and drop into Unreal's **HDRIBackdrop** actor for matching anime ambient bounce light on characters and props.

---

Made with [aiboom.ai](https://aiboom.ai/?utm_source=pack08_anime_skyboxes) — 59 AI models at Wholesale Club pricing (`$9/mo`, 60–80% off retail, 100% auto-refund on failed generations).
