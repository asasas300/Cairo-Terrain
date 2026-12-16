using UnityEngine;

namespace CairoTerrain
{
    public class ForestMaterialPalette
    {
        public Material WallPlaster;
        public Material TimberDark;
        public Material TimberWarm;
        public Material RoofShingle;
        public Material Stone;
        public Material DoorWood;
        public Material WindowFrame;
        public Material WindowGlow;
        public Material LanternGlow;
        public Material MetalDark;
        public Material SmokeParticle;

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

        public static ForestMaterialPalette CreateRuntimePalette()
        {
            ForestMaterialPalette p = new ForestMaterialPalette();
            p.WallPlaster = MakeStandard("Mat_HousePlaster", new Color(0.92f, 0.88f, 0.79f), 0.12f, 0f);
            p.TimberDark = MakeStandard("Mat_TimberDark", new Color(0.28f, 0.19f, 0.12f), 0.18f, 0f);
            p.TimberWarm = MakeStandard("Mat_TimberWarm", new Color(0.49f, 0.33f, 0.19f), 0.22f, 0f);
            p.RoofShingle = MakeStandard("Mat_RoofShingle", new Color(0.56f, 0.25f, 0.18f), 0.2f, 0f);
            p.Stone = MakeStandard("Mat_HouseStone", new Color(0.47f, 0.46f, 0.43f), 0.15f, 0f);
            p.DoorWood = MakeStandard("Mat_DoorWood", new Color(0.36f, 0.21f, 0.11f), 0.25f, 0f);
            p.WindowFrame = MakeStandard("Mat_WindowFrame", new Color(0.25f, 0.17f, 0.11f), 0.2f, 0f);
            p.WindowGlow = MakeEmissive("Mat_WindowGlow", new Color(0.98f, 0.85f, 0.52f), new Color(1.0f, 0.76f, 0.34f) * 0.9f, 0.65f);
            p.LanternGlow = MakeEmissive("Mat_LanternGlow", new Color(1.0f, 0.90f, 0.60f), new Color(1.0f, 0.78f, 0.32f) * 1.6f, 0.4f);
            p.MetalDark = MakeStandard("Mat_MetalDark", new Color(0.18f, 0.18f, 0.20f), 0.55f, 0.75f);
            p.SmokeParticle = MakeSmokeMaterial("Mat_ChimneySmoke");

            p.TreeBark = MakeStandard("Mat_TreeBark", new Color(0.30f, 0.21f, 0.14f), 0.08f, 0f);
            p.BirchBark = MakeStandard("Mat_BirchBark", new Color(0.76f, 0.73f, 0.67f), 0.12f, 0f);
            p.PineNeedleDark = MakeStandard("Mat_PineDark", new Color(0.11f, 0.26f, 0.14f), 0.10f, 0f);
            p.PineNeedleMid = MakeStandard("Mat_PineMid", new Color(0.15f, 0.34f, 0.17f), 0.12f, 0f);
            p.PineNeedleLight = MakeStandard("Mat_PineLight", new Color(0.21f, 0.41f, 0.19f), 0.12f, 0f);
            p.BroadleafGreen = MakeStandard("Mat_BroadleafGreen", new Color(0.29f, 0.48f, 0.20f), 0.14f, 0f);
            p.BroadleafWarm = MakeStandard("Mat_BroadleafWarm", new Color(0.55f, 0.50f, 0.18f), 0.14f, 0f);
            p.BushGreen = MakeStandard("Mat_BushGreen", new Color(0.19f, 0.38f, 0.16f), 0.10f, 0f);
            p.RockMossy = MakeStandard("Mat_RockMossy", new Color(0.38f, 0.41f, 0.34f), 0.12f, 0f);
            p.RockGrey = MakeStandard("Mat_RockGrey", new Color(0.46f, 0.46f, 0.45f), 0.15f, 0f);
            p.GrassBlade = MakeStandard("Mat_GrassBlade", new Color(0.27f, 0.47f, 0.19f), 0.08f, 0f);
            p.FlowerYellow = MakeStandard("Mat_FlowerYellow", new Color(0.95f, 0.80f, 0.22f), 0.15f, 0f);
            p.FlowerWhite = MakeStandard("Mat_FlowerWhite", new Color(0.96f, 0.95f, 0.90f), 0.15f, 0f);
            return p;
        }

        public Material[] GetAllMaterials()
        {
            return new Material[]
            {
                WallPlaster, TimberDark, TimberWarm, RoofShingle, Stone, DoorWood,
                WindowFrame, WindowGlow, LanternGlow, MetalDark, SmokeParticle,
                TreeBark, BirchBark, PineNeedleDark, PineNeedleMid, PineNeedleLight,
                BroadleafGreen, BroadleafWarm, BushGreen, RockMossy, RockGrey,
                GrassBlade, FlowerYellow, FlowerWhite
            };
        }

        private static Material MakeStandard(string matName, Color color, float smoothness, float metallic)
        {
            Shader shader = Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.name = matName;
            mat.color = color;
            mat.SetFloat("_Glossiness", smoothness);
            mat.SetFloat("_Metallic", metallic);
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

            // Configure Fade / Alpha Blend for Particles/Standard Unlit
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 2f);
            }
            if (mat.HasProperty("_SrcBlend"))
            {
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            }
            if (mat.HasProperty("_DstBlend"))
            {
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            }
            if (mat.HasProperty("_ZWrite"))
            {
                mat.SetInt("_ZWrite", 0);
            }
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;
            return mat;
        }
    }
}
