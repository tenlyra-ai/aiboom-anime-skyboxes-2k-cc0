#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Aiboom.AnimeSkyboxes
{
    /// <summary>
    /// One-click generator for all 20 Stylized Anime 2K Equirectangular Skybox Materials
    /// using Unity's built-in Skybox/Panoramic shader (works in Built-In, URP, and HDRP).
    /// Menu: Tools -> aiboom -> Anime Skyboxes -> Generate All 20 Skybox Materials
    /// Made with aiboom.ai (https://aiboom.ai/?utm_source=pack08_anime_skyboxes)
    /// </summary>
    public static class AiboomAnimeSkyboxBuilder
    {
        private const string BaseFolder = "Assets/AiboomAnimeSkyboxes";
        private const string TexturesFolder = BaseFolder + "/Textures";
        private const string MaterialsFolder = BaseFolder + "/Materials";

        [Serializable]
        private class ManifestRoot
        {
            public SkyboxEntry[] skyboxes;
        }

        [Serializable]
        private class SkyboxEntry
        {
            public int id;
            public string category;
            public string slug;
            public string name;
        }

        [MenuItem("Tools/aiboom/Anime Skyboxes/Generate All 20 Skybox Materials")]
        public static void GenerateAllSkyboxes()
        {
            string manifestPath = Path.Combine(BaseFolder, "manifest.json");
            if (!File.Exists(manifestPath))
            {
                EditorUtility.DisplayDialog(
                    "aiboom Anime Skyboxes",
                    "Could not find " + manifestPath + ".\nExtract the skyboxes ZIP into Assets/AiboomAnimeSkyboxes/ (or install via Package Manager).",
                    "OK"
                );
                return;
            }

            Shader panoramicShader = Shader.Find("Skybox/Panoramic");
            if (panoramicShader == null)
            {
                Debug.LogError("[aiboom Anime Skyboxes] Could not find Skybox/Panoramic shader.");
                return;
            }

            ManifestRoot manifest = JsonUtility.FromJson<ManifestRoot>(File.ReadAllText(manifestPath));
            if (manifest == null || manifest.skyboxes == null || manifest.skyboxes.Length == 0)
            {
                Debug.LogError("[aiboom Anime Skyboxes] manifest.json contains no skyboxes.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
            {
                AssetDatabase.CreateFolder(BaseFolder, "Materials");
            }

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var entry in manifest.skyboxes)
                {
                    string texPath = $"{TexturesFolder}/{entry.category}/{entry.slug}.png";
                    ConfigureSkyboxTexture(texPath);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.Refresh();
            }

            int created = 0;
            foreach (var entry in manifest.skyboxes)
            {
                string texPath = $"{TexturesFolder}/{entry.category}/{entry.slug}.png";
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
                if (tex == null)
                {
                    Debug.LogWarning($"[aiboom Anime Skyboxes] Missing texture: {texPath}");
                    continue;
                }

                string matPath = $"{MaterialsFolder}/{entry.id:D2}_{entry.slug}.mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(panoramicShader);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else
                {
                    mat.shader = panoramicShader;
                }

                mat.SetTexture("_MainTex", tex);
                mat.SetFloat("_Exposure", 1.0f);
                mat.SetFloat("_Rotation", 0.0f);
                mat.SetFloat("_Mapping", 1.0f);     // 1 = Latitude Longitude Layout (Equirectangular 2:1)
                mat.SetFloat("_ImageType", 0.0f);   // 0 = 360 Degrees
                mat.SetColor("_Tint", new Color(0.5f, 0.5f, 0.5f, 1.0f));
                EditorUtility.SetDirty(mat);
                created++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "aiboom Anime Skyboxes",
                $"Generated {created} Skybox/Panoramic materials in {MaterialsFolder}.\nDrag any material onto Window -> Rendering -> Lighting -> Environment -> Skybox Material!",
                "Awesome"
            );
        }

        private static void ConfigureSkyboxTexture(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Default;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.sRGBTexture = true;
            importer.maxTextureSize = 2048;
            importer.wrapModeU = TextureWrapMode.Repeat;
            importer.wrapModeV = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }
    }
}
#endif
