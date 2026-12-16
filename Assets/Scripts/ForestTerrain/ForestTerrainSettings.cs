using UnityEngine;

namespace CairoTerrain
{
    [System.Serializable]
    public class ForestTerrainSettings
    {
        [Header("Seed & Dimensions")]
        public int seed = 42;
        public float terrainSize = 140f;
        public float maxTerrainHeight = 18f;
        public int heightmapResolution = 257;
        public int alphamapResolution = 256;

        [Header("Terrain Shape")]
        public float hillScale = 0.022f;
        public float detailScale = 0.065f;
        public float clearingRadius = 14f;
        public float clearingBlendWidth = 12f;
        public float clearingHeightNormalized = 0.22f;

        [Header("Forest Density")]
        public int pineTreeCount = 135;
        public int broadleafTreeCount = 38;
        public int bushCount = 95;
        public int rockCount = 55;
        public int grassTuftCount = 180;
        public float minTreeSpacing = 4.2f;

        [Header("Little House")]
        public float houseScale = 1.0f;
        public float houseRotationY = 18f;
        public bool includeFenceAndPath = true;
        public bool includeChimneySmoke = true;

        [Header("Atmosphere")]
        public bool configureLightingAndFog = true;
        public Color fogColor = new Color(0.76f, 0.84f, 0.80f, 1f);
        public float fogDensity = 0.0085f;
        public Color sunColor = new Color(1.0f, 0.92f, 0.78f, 1f);
        public float sunIntensity = 1.15f;
    }
}
