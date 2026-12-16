"""
Blender 4.x / 5.x Helper — Load any aiboom Stylized Anime 2K Equirectangular Skybox
directly into the active World Environment Shader with Rotation & Strength controls.

Usage inside Blender Scripting tab:
  1. Edit SKYBOX_PATH below to point to any downloaded 2048x1024 PNG or WebP skybox.
  2. Click Run Script — your World shader switches immediately to Equirectangular 360 mode!

Made with aiboom.ai — https://aiboom.ai/?utm_source=pack08_anime_skyboxes
"""

import bpy
from pathlib import Path

# Change this path to any 2K skybox PNG/WebP from the pack:
SKYBOX_PATH = str(Path.home() / "Downloads/aiboom-anime-skyboxes-2k/01_Golden_Hour_Cumulus/shinkai_golden_cumulus_towers.png")
ROTATION_Z_DEGREES = 0.0
STRENGTH = 1.0


def apply_equirectangular_skybox(image_path: str, rotation_deg: float = 0.0, strength: float = 1.0):
    scene = bpy.context.scene
    if scene.world is None:
        scene.world = bpy.data.worlds.new("AiboomAnimeWorld")
    world = scene.world
    world.use_nodes = True

    nt = world.node_tree
    nt.nodes.clear()

    n_texcoord = nt.nodes.new("ShaderNodeTexCoord")
    n_texcoord.location = (-800, 0)

    n_mapping = nt.nodes.new("ShaderNodeMapping")
    n_mapping.location = (-580, 0)
    n_mapping.inputs["Rotation"].default_value[2] = rotation_deg * 3.14159265 / 180.0

    n_env = nt.nodes.new("ShaderNodeTexEnvironment")
    n_env.location = (-320, 0)
    n_env.projection = "EQUIRECTANGULAR"
    img = bpy.data.images.load(image_path, check_existing=True)
    img.colorspace_settings.name = "sRGB"
    n_env.image = img

    n_bg = nt.nodes.new("ShaderNodeBackground")
    n_bg.location = (0, 0)
    n_bg.inputs["Strength"].default_value = strength

    n_out = nt.nodes.new("ShaderNodeOutputWorld")
    n_out.location = (240, 0)

    nt.links.new(n_texcoord.outputs["Generated"], n_mapping.inputs["Vector"])
    nt.links.new(n_mapping.outputs["Vector"], n_env.inputs["Vector"])
    nt.links.new(n_env.outputs["Color"], n_bg.inputs["Color"])
    nt.links.new(n_bg.outputs["Background"], n_out.inputs["Surface"])
    print(f"[aiboom Anime Skyboxes] Loaded {image_path} into World '{world.name}'.")


if __name__ == "__main__":
    apply_equirectangular_skybox(SKYBOX_PATH, ROTATION_Z_DEGREES, STRENGTH)
