using System.Collections.Generic;
using UnityEngine;

namespace CairoTerrain
{
    public class ForestMaterialPalette
    {
        public Material WallPlaster;
        public Material TimberDark;
        public Material TimberWarm;
        public Material FloorWood;
        public Material RoofShingle;
        public Material Stone;
        public Material DoorWood;
        public Material WindowFrame;
        public Material WindowGlow;
        public Material LanternGlow;
        public Material MetalDark;
        public Material RugRed;
        public Material FireEmber;
        public Material SmokeParticle;
        public Material WaterMaterial;
        public Material SkyboxMaterial;

        public Material TreeBark;
        public Material BirchBark;
        public Material PineNeedleDark;
        public Material PineNeedleMid;
        public Material PineNeedleLight;
        public Material BroadleafGreen;
        public Material BroadleafWarm;
        public Material BushGreen;
        public Material RockMossy;
        public Material RockGrey;
        public Material GrassBlade;
        public Material FlowerYellow;
        public Material FlowerWhite;
        public Material FlowerPink;
        public Material MushroomRed;
        public Material LilyPadGreen;
        public Material BirdDark;
        public Material FireflyGlow;

        public readonly List<Texture2D> GeneratedAlbedoTextures = new List<Texture2D>();
        public readonly List<Texture2D> GeneratedNormalTextures = new List<Texture2D>();

        public static ForestMaterialPalette CreateRuntimePalette(int seed = 42)
        {
            ForestMaterialPalette p = new ForestMaterialPalette();

            // Procedural PBR texture pairs (albedo + normal map)
            ProceduralTextureFactory.CreateWoodTextures(
                "Tex_TimberWarm", new Color(0.54f, 0.37f, 0.21f), new Color(0.38f, 0.24f, 0.13f),
                256, 6, seed + 10, out Texture2D warmWoodAlb, out Texture2D warmWoodNorm);
            ProceduralTextureFactory.CreateWoodTextures(
                "Tex_TimberDark", new Color(0.30f, 0.20f, 0.13f), new Color(0.20f, 0.13f, 0.08f),
                256, 5, seed + 20, out Texture2D darkWoodAlb, out Texture2D darkWoodNorm);
            ProceduralTextureFactory.CreateStoneTextures(
                "Tex_CabinStone", new Color(0.52f, 0.50f, 0.46f), new Color(0.38f, 0.39f, 0.36f),
                new Color(0.26f, 0.25f, 0.23f), 256, 6, 5, seed + 30, out Texture2D stoneAlb, out Texture2D stoneNorm);
            ProceduralTextureFactory.CreateShingleTextures(
                "Tex_RoofShingle", new Color(0.60f, 0.27f, 0.19f), new Color(0.45f, 0.19f, 0.13f),
                256, seed + 40, out Texture2D shingleAlb, out Texture2D shingleNorm);
            ProceduralTextureFactory.CreateWoodTextures(
                "Tex_TreeBark", new Color(0.32f, 0.22f, 0.14f), new Color(0.19f, 0.13f, 0.08f),
                256, 12, seed + 50, out Texture2D barkAlb, out Texture2D barkNorm);

            p.GeneratedAlbedoTextures.AddRange(new[] { warmWoodAlb, darkWoodAlb, stoneAlb, shingleAlb, barkAlb });
            p.GeneratedNormalTextures.AddRange(new[] { warmWoodNorm, darkWoodNorm, stoneNorm, shingleNorm, barkNorm });

            p.WallPlaster = MakeStandard("Mat_HousePlaster", new Color(0.93f, 0.89f, 0.80f), 0.12f, 0f);
            p.TimberDark = MakeTexturedStandard("Mat_TimberDark", Color.white, darkWoodAlb, darkWoodNorm, 0.18f, 0f, 1.0f);
            p.TimberWarm = MakeTexturedStandard("Mat_TimberWarm", Color.white, warmWoodAlb, warmWoodNorm, 0.24f, 0f, 1.0f);
            p.FloorWood = MakeTexturedStandard("Mat_FloorWood", new Color(0.92f, 0.84f, 0.74f), warmWoodAlb, warmWoodNorm, 0.28f, 0f, 0.85f);
            p.RoofShingle = MakeTexturedStandard("Mat_RoofShingle", Color.white, shingleAlb, shingleNorm, 0.20f, 0f, 1.15f);
            p.Stone = MakeTexturedStandard("Mat_HouseStone", Color.white, stoneAlb, stoneNorm, 0.16f, 0f, 1.25f);
            p.DoorWood = MakeTexturedStandard("Mat_DoorWood", new Color(0.84f, 0.66f, 0.50f), darkWoodAlb, darkWoodNorm, 0.26f, 0f, 1.0f);
            p.WindowFrame = MakeStandard("Mat_WindowFrame", new Color(0.24f, 0.16f, 0.10f), 0.22f, 0f);
            p.WindowGlow = MakeEmissive("Mat_WindowGlow", new Color(0.98f, 0.85f, 0.52f), new Color(1.0f, 0.76f, 0.34f) * 1.15f, 0.65f);
            p.LanternGlow = MakeEmissive("Mat_LanternGlow", new Color(1.0f, 0.90f, 0.60f), new Color(1.0f, 0.78f, 0.32f) * 1.9f, 0.45f);
            p.MetalDark = MakeStandard("Mat_MetalDark", new Color(0.18f, 0.18f, 0.21f), 0.55f, 0.78f);
            p.RugRed = MakeStandard("Mat_CozyRug", new Color(0.62f, 0.21f, 0.18f), 0.06f, 0f);
            p.FireEmber = MakeEmissive("Mat_FireEmber", new Color(1.0f, 0.55f, 0.14f), new Color(1.0f, 0.42f, 0.08f) * 2.2f, 0.2f);
            p.SmokeParticle = MakeSmokeMaterial("Mat_ChimneySmoke");
            p.WaterMaterial = MakeWaterMaterial("Mat_ForestWater");
            p.SkyboxMaterial = MakeSkyboxMaterial("Mat_ForestSkybox");

            p.TreeBark = MakeTexturedStandard("Mat_TreeBark", Color.white, barkAlb, barkNorm, 0.08f, 0f, 1.2f);
            p.BirchBark = MakeStandard("Mat_BirchBark", new Color(0.79f, 0.76f, 0.70f), 0.12f, 0f);
            p.PineNeedleDark = MakeWindFoliage("Mat_PineDark", new Color(0.10f, 0.25f, 0.14f), new Color(0.18f, 0.38f, 0.18f), 0.06f, 1.4f);
            p.PineNeedleMid = MakeWindFoliage("Mat_PineMid", new Color(0.14f, 0.33f, 0.16f), new Color(0.24f, 0.46f, 0.21f), 0.07f, 1.5f);
            p.PineNeedleLight = MakeWindFoliage("Mat_PineLight", new Color(0.19f, 0.39f, 0.18f), new Color(0.33f, 0.55f, 0.24f), 0.08f, 1.6f);
            p.BroadleafGreen = MakeWindFoliage("Mat_BroadleafGreen", new Color(0.24f, 0.45f, 0.19f), new Color(0.42f, 0.62f, 0.25f), 0.06f, 1.3f);
            p.BroadleafWarm = MakeWindFoliage("Mat_BroadleafWarm", new Color(0.56f, 0.44f, 0.16f), new Color(0.80f, 0.64f, 0.22f), 0.06f, 1.3f);
            p.BushGreen = MakeWindFoliage("Mat_BushGreen", new Color(0.17f, 0.35f, 0.15f), new Color(0.30f, 0.50f, 0.21f), 0.05f, 1.8f);
            p.RockMossy = MakeTexturedStandard("Mat_RockMossy", new Color(0.78f, 0.84f, 0.72f), stoneAlb, stoneNorm, 0.14f, 0f, 1.0f);
            p.RockGrey = MakeTexturedStandard("Mat_RockGrey", new Color(0.92f, 0.92f, 0.90f), stoneAlb, stoneNorm, 0.16f, 0f, 1.0f);
            p.GrassBlade = MakeWindFoliage("Mat_GrassBlade", new Color(0.22f, 0.43f, 0.17f), new Color(0.42f, 0.62f, 0.24f), 0.11f, 2.2f);
            p.FlowerYellow = MakeStandard("Mat_FlowerYellow", new Color(0.97f, 0.82f, 0.22f), 0.15f, 0f);
            p.FlowerWhite = MakeStandard("Mat_FlowerWhite", new Color(0.97f, 0.96f, 0.91f), 0.15f, 0f);
            p.FlowerPink = MakeStandard("Mat_FlowerPink", new Color(0.94f, 0.55f, 0.68f), 0.18f, 0f);
            p.MushroomRed = MakeStandard("Mat_MushroomRed", new Color(0.78f, 0.18f, 0.15f), 0.28f, 0f);
            p.LilyPadGreen = MakeStandard("Mat_LilyPad", new Color(0.17f, 0.42f, 0.18f), 0.25f, 0f);
            p.BirdDark = MakeStandard("Mat_WoodlandBird", new Color(0.19f, 0.18f, 0.21f), 0.20f, 0f);
            p.FireflyGlow = MakeEmissive("Mat_FireflyGlow", new Color(1.0f, 0.95f, 0.55f), new Color(1.0f, 0.88f, 0.35f) * 2.4f, 0.2f);
            return p;
        }

        public Material[] GetAllMaterials()
        {
            return new Material[]
            {
                WallPlaster, TimberDark, TimberWarm, FloorWood, RoofShingle, Stone, DoorWood,
                WindowFrame, WindowGlow, LanternGlow, MetalDark, RugRed, FireEmber,
                SmokeParticle, WaterMaterial, SkyboxMaterial,
                TreeBark, BirchBark, PineNeedleDark, PineNeedleMid, PineNeedleLight,
                BroadleafGreen, BroadleafWarm, BushGreen, RockMossy, RockGrey,
                GrassBlade, FlowerYellow, FlowerWhite, FlowerPink, MushroomRed,
                LilyPadGreen, BirdDark, FireflyGlow
            };
        }

        private static Material MakeStandard(string matName, Color color, float smoothness, float metallic)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.name = matName;
            mat.color = color;
            mat.SetFloat("_Glossiness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            return mat;
        }

        private static Material MakeTexturedStandard(
            string matName,
            Color tint,
            Texture2D albedo,
            Texture2D normalMap,
            float smoothness,
            float metallic,
            float bumpScale)
        {
            Material mat = MakeStandard(matName, tint, smoothness, metallic);
            mat.mainTexture = albedo;
            if (normalMap != null)
            {
                mat.EnableKeyword("_NORMALMAP");
                mat.SetTexture("_BumpMap", normalMap);
                mat.SetFloat("_BumpScale", bumpScale);
            }
            return mat;
        }

        private static Material MakeWindFoliage(string matName, Color baseColor, Color tipColor, float windStrength, float windSpeed)
        {
            Shader shader = Shader.Find("CairoTerrain/WindFoliage");
            if (shader == null)
            {
                return MakeStandard(matName, baseColor, 0.12f, 0f);
            }
            Material mat = new Material(shader);
            mat.name = matName;
            mat.SetColor("_Color", baseColor);
            mat.SetColor("_TipColor", tipColor);
            mat.SetFloat("_WindStrength", windStrength);
            mat.SetFloat("_WindSpeed", windSpeed);
            return mat;
        }

        private static Material MakeWaterMaterial(string matName)
        {
            Shader shader = Shader.Find("CairoTerrain/StylizedWater");
            if (shader == null)
            {
                return MakeStandard(matName, new Color(0.16f, 0.50f, 0.55f, 0.85f), 0.85f, 0.1f);
            }
            Material mat = new Material(shader);
            mat.name = matName;
            return mat;
        }

        private static Material MakeSkyboxMaterial(string matName)
        {
            Shader shader = Shader.Find("CairoTerrain/ForestSkybox");
            if (shader == null)
            {
                shader = Shader.Find("Skybox/Procedural");
            }
            Material mat = new Material(shader);
            mat.name = matName;
            return mat;
        }

        private static Material MakeEmissive(string matName, Color baseColor, Color emissionColor, float smoothness)
        {
            Material mat = MakeStandard(matName, baseColor, smoothness, 0f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionColor);
            return mat;
        }

        private static Material MakeSmokeMaterial(string matName)
        {
            Shader shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
            }
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Material mat = new Material(shader);
            mat.name = matName;
            mat.mainTexture = ProceduralMeshFactory.CreateSoftParticleTexture(64);
            mat.color = new Color(0.92f, 0.92f, 0.90f, 0.55f);

            if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 2f);
            if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;
            return mat;
        }
    }
}
