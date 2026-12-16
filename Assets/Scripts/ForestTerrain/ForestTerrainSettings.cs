using UnityEngine;

namespace CairoTerrain
{
    [System.Serializable]
    public class ForestTerrainSettings
    {
        [HideInInspector] public int settingsVersion = 2;

        [Header("Seed & Dimensions")]
        public int seed = 42;
        public float terrainSize = 140f;
        public float maxTerrainHeight = 18f;
        public int heightmapResolution = 257;
        public int alphamapResolution = 256;

        [Header("Terrain Shape")]
        public float hillScale = 0.022f;
        public float detailScale = 0.065f;
        public float clearingRadius = 15.5f;
        public float clearingBlendWidth = 12f;
        public float clearingHeightNormalized = 0.24f;

        [Header("Forest Pond & Landmarks")]
        public bool includePondAndDock = true;
        public Vector2 pondOffset = new Vector2(-23f, -8f);
        public float pondRadius = 11.5f;
        public bool includeCampfireAndWell = true;
        public bool includeWildlifeAndAudio = true;

        [Header("Forest Density")]
        public int pineTreeCount = 140;
        public int broadleafTreeCount = 42;
        public int bushCount = 95;
        public int rockCount = 58;
        public int grassTuftCount = 190;
        public float minTreeSpacing = 4.2f;

        [Header("Little House")]
        public float houseScale = 1.0f;
        public float houseRotationY = 18f;
        public bool includeFenceAndPath = true;
        public bool includeChimneySmoke = true;

        [Header("Atmosphere")]
        public bool configureLightingAndFog = true;
        [Range(0f, 24f)] public float startingTimeOfDay = 16.4f;
        public Color fogColor = new Color(0.76f, 0.84f, 0.80f, 1f);
        public float fogDensity = 0.0080f;
        public Color sunColor = new Color(1.0f, 0.90f, 0.74f, 1f);
        public float sunIntensity = 1.18f;
    }
}
