using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CairoTerrain
{
    public class ForestFieldGenerator : MonoBehaviour
    {
        public ForestTerrainSettings settings = new ForestTerrainSettings();

        [Header("Optional Persistent Assets (Populated by Editor Tool)")]
        public TerrainData persistentTerrainData;
        public TerrainLayer[] persistentTerrainLayers;

        public GameObject GeneratedRoot { get; private set; }
        public Terrain GeneratedTerrain { get; private set; }

        private void Start()
        {
            // If someone hits Play in an empty scene with this script attached, auto-generate
            Transform existing = transform.Find("ForestField_Generated");
            if (existing == null)
            {
                Generate(null, null);
            }

            // Ensure a playable character exists in Play Mode so walk/run/jump/crouch work immediately
            if (FindObjectOfType<ForestCharacterController>() == null)
            {
                SpawnPlayerOnPath();
            }
        }

        public ForestCharacterController SpawnPlayerOnPath()
        {
            Terrain terrain = GeneratedTerrain != null ? GeneratedTerrain : GetComponentInChildren<Terrain>();
            if (terrain == null)
            {
                terrain = Terrain.activeTerrain;
            }

            float rotRad = settings.houseRotationY * Mathf.Deg2Rad;
            Vector3 houseFront = new Vector3(-Mathf.Sin(rotRad), 0f, -Mathf.Cos(rotRad));
            Vector3 spawnPos = transform.position + houseFront * 12.0f;

            if (terrain != null)
            {
                spawnPos.y = terrain.SampleHeight(spawnPos) + terrain.transform.position.y + 0.08f;
            }
            else
            {
                spawnPos.y = transform.position.y + 0.1f;
            }

            Camera cam = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
            return ForestPlayerBuilder.CreatePlayer(spawnPos, settings.houseRotationY, cam);
        }

        public GameObject Generate(
            ForestMaterialPalette customPalette,
            System.Action<TerrainData, TerrainLayer[], Mesh[], ForestMaterialPalette> onAssetsCreated)
        {
            ClearGenerated();

            GameObject root = new GameObject("ForestField_Generated");
            root.transform.SetParent(transform, false);
            GeneratedRoot = root;

            ForestMaterialPalette palette = customPalette ?? ForestMaterialPalette.CreateRuntimePalette();

            // Shared procedural meshes (reused across instances for clean memory & batching)
            Mesh gableRoofMesh = ProceduralMeshFactory.CreateGableRoofMesh(6.50f, 5.75f, 2.588f, 0.16f);
            Mesh gableWallMesh = ProceduralMeshFactory.CreateGableWallMesh(5.40f, 2.15f, 4.60f);
            Mesh pineConeMesh = ProceduralMeshFactory.CreateConeMesh(1f, 0f, 1f, 7);
            Mesh grassTuftMesh = ProceduralMeshFactory.CreateGrassTuftMesh(5, 0.55f, 0.24f);
            Mesh[] rockMeshes =
            {
                ProceduralMeshFactory.CreateLowPolyRockMesh(settings.seed + 11, 1f),
                ProceduralMeshFactory.CreateLowPolyRockMesh(settings.seed + 23, 1f),
                ProceduralMeshFactory.CreateLowPolyRockMesh(settings.seed + 37, 1f)
            };
            for (int i = 0; i < rockMeshes.Length; i++)
            {
                rockMeshes[i].name = "ProceduralRock_" + i;
            }

            List<Mesh> allMeshes = new List<Mesh> { gableRoofMesh, gableWallMesh, pineConeMesh, grassTuftMesh };
            allMeshes.AddRange(rockMeshes);

            // 1. Build TerrainData + TerrainLayers
            TerrainData terrainData = persistentTerrainData != null ? persistentTerrainData : new TerrainData();
            terrainData.name = "ForestTerrainData";

            int hmRes = Mathf.ClosestPowerOfTwo(Mathf.Clamp(settings.heightmapResolution - 1, 64, 512)) + 1;
            int alphaRes = Mathf.ClosestPowerOfTwo(Mathf.Clamp(settings.alphamapResolution, 64, 512));

            terrainData.heightmapResolution = hmRes;
            terrainData.alphamapResolution = alphaRes;
            terrainData.size = new Vector3(settings.terrainSize, settings.maxTerrainHeight, settings.terrainSize);

            TerrainLayer[] layers = (persistentTerrainLayers != null && persistentTerrainLayers.Length == 4)
                ? persistentTerrainLayers
                : CreateTerrainLayers(settings.seed);
            terrainData.terrainLayers = layers;

            // Let Editor save assets before painting if desired
            if (onAssetsCreated != null)
            {
                onAssetsCreated(terrainData, layers, allMeshes.ToArray(), palette);
            }

            // 2. Sculpt heightmap (rolling forest hills + softly flattened central clearing + gentle trail)
            float[,] heights = GenerateHeightmap(hmRes);
            terrainData.SetHeights(0, 0, heights);

            // 3. Paint splatmap (meadow grass, deep forest moss, dirt path, rocky slopes)
            float[,,] splatmap = GenerateSplatmap(terrainData, alphaRes);
            terrainData.SetAlphamaps(0, 0, splatmap);

            // 4. Create Terrain GameObject centered around this transform
            GameObject terrainObj = Terrain.CreateTerrainGameObject(terrainData);
            terrainObj.name = "ForestTerrain";
            terrainObj.transform.SetParent(root.transform, false);
            float half = settings.terrainSize * 0.5f;
            terrainObj.transform.localPosition = new Vector3(-half, 0f, -half);

            Terrain terrain = terrainObj.GetComponent<Terrain>();
            terrain.heightmapPixelError = 4f;
            terrain.basemapDistance = 300f;
            terrain.drawTreesAndFoliage = true;
            if (terrain.materialTemplate == null)
            {
                Shader terrainShader = Shader.Find("Nature/Terrain/Standard");
                if (terrainShader != null)
                {
                    terrain.materialTemplate = new Material(terrainShader);
                }
            }
            GeneratedTerrain = terrain;

            // 5. Place the little forest house at the center of the clearing
            Vector3 houseWorldPos = transform.position;
            houseWorldPos.y = terrain.SampleHeight(houseWorldPos) + terrain.transform.position.y;
            ForestHouseBuilder.BuildLittleHouse(
                root.transform,
                houseWorldPos,
                settings,
                palette,
                terrain,
                gableRoofMesh,
                gableWallMesh);

            // 6. Populate surrounding pine/broadleaf forest, boulders, bushes, and meadow tufts
            ForestPropBuilder.PopulateForest(
                root.transform,
                terrain,
                settings,
                palette,
                GetDistanceToDirtPath,
                pineConeMesh,
                rockMeshes,
                grassTuftMesh);

            // 7. Configure atmospheric golden afternoon sunlight, sky ambient, and forest mist
            if (settings.configureLightingAndFog)
            {
                ConfigureAtmosphere();
            }

            return root;
        }

        public void ClearGenerated()
        {
            List<GameObject> toDestroy = new List<GameObject>();
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child.name == "ForestField_Generated")
                {
                    toDestroy.Add(child.gameObject);
                }
            }

            for (int i = 0; i < toDestroy.Count; i++)
            {
                if (Application.isPlaying)
                {
                    Destroy(toDestroy[i]);
                }
                else
                {
                    DestroyImmediate(toDestroy[i]);
                }
            }
            GeneratedRoot = null;
            GeneratedTerrain = null;
        }

        public void FrameMainCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                cam = FindObjectOfType<Camera>();
            }
            if (cam == null || GeneratedTerrain == null)
            {
                return;
            }

            // Place camera looking gently down the winding dirt path toward the little forest house
            float rotRad = settings.houseRotationY * Mathf.Deg2Rad;
            Vector3 houseFront = new Vector3(-Mathf.Sin(rotRad), 0f, -Mathf.Cos(rotRad));
            Vector3 houseRight = new Vector3(Mathf.Cos(rotRad), 0f, -Mathf.Sin(rotRad));

            Vector3 houseCenter = transform.position;
            houseCenter.y = GeneratedTerrain.SampleHeight(houseCenter) + GeneratedTerrain.transform.position.y;

            Vector3 camPos = houseCenter + houseFront * 20.5f + houseRight * 7.5f;
            float groundY = GeneratedTerrain.SampleHeight(camPos) + GeneratedTerrain.transform.position.y;
            camPos.y = Mathf.Max(groundY + 5.2f, houseCenter.y + 4.8f);

            cam.transform.position = camPos;
            cam.transform.LookAt(houseCenter + Vector3.up * 2.2f);
            cam.farClipPlane = 500f;

            if (cam.GetComponent<ForestCameraController>() == null)
            {
                cam.gameObject.AddComponent<ForestCameraController>();
            }
        }

        private float[,] GenerateHeightmap(int res)
        {
            float[,] heights = new float[res, res];
            float size = settings.terrainSize;
            float half = size * 0.5f;

            System.Random rng = new System.Random(settings.seed);
            float ox1 = (float)rng.NextDouble() * 500f;
            float oy1 = (float)rng.NextDouble() * 500f;
            float ox2 = (float)rng.NextDouble() * 500f;
            float oy2 = (float)rng.NextDouble() * 500f;

            for (int z = 0; z < res; z++)
            {
                float lz = (z / (float)(res - 1)) * size - half;
                for (int x = 0; x < res; x++)
                {
                    float lx = (x / (float)(res - 1)) * size - half;

                    // Multi-octave rolling forest hills
                    float macro = Mathf.PerlinNoise(lx * settings.hillScale + ox1, lz * settings.hillScale + oy1);
                    float medium = Mathf.PerlinNoise(lx * settings.detailScale + ox2, lz * settings.detailScale + oy2);
                    float fine = Mathf.PerlinNoise(lx * 0.14f + ox1 * 0.5f, lz * 0.14f + oy2 * 0.5f);

                    float distFromCenter = Mathf.Sqrt(lx * lx + lz * lz);
                    float edgeFactor = Mathf.Clamp01((distFromCenter - half * 0.42f) / (half * 0.58f));
                    float bowlRim = edgeFactor * edgeFactor * 0.36f;

                    float rawHeight = 0.14f + macro * 0.44f + medium * 0.16f + fine * 0.04f + bowlRim;

                    // Smoothly flatten the central meadow clearing for the house
                    float clearingT = SmoothStep(
                        settings.clearingRadius * 0.62f,
                        settings.clearingRadius + settings.clearingBlendWidth,
                        distFromCenter);

                    float finalHeight = Mathf.Lerp(settings.clearingHeightNormalized, rawHeight, clearingT);

                    // Gently soften terrain along the winding dirt path so it feels walkable
                    float pathDist = GetDistanceToDirtPath(lx, lz);
                    if (pathDist < 4.5f)
                    {
                        float pathT = SmoothStep(1.4f, 4.5f, pathDist);
                        float gentlePathHeight = Mathf.Lerp(settings.clearingHeightNormalized, finalHeight, 0.55f);
                        finalHeight = Mathf.Lerp(gentlePathHeight, finalHeight, pathT);
                    }

                    heights[z, x] = Mathf.Clamp01(finalHeight);
                }
            }

            return heights;
        }

        private float[,,] GenerateSplatmap(TerrainData terrainData, int alphaRes)
        {
            float[,,] map = new float[alphaRes, alphaRes, 4];
            float size = settings.terrainSize;
            float half = size * 0.5f;

            for (int z = 0; z < alphaRes; z++)
            {
                float nz = z / (float)(alphaRes - 1);
                float lz = nz * size - half;
                for (int x = 0; x < alphaRes; x++)
                {
                    float nx = x / (float)(alphaRes - 1);
                    float lx = nx * size - half;

                    float steepness = terrainData.GetSteepness(nx, nz);
                    float heightNorm = terrainData.GetInterpolatedHeight(nx, nz) / Mathf.Max(0.01f, settings.maxTerrainHeight);
                    float distCenter = Mathf.Sqrt(lx * lx + lz * lz);
                    float patchNoise = Mathf.PerlinNoise(lx * 0.08f + settings.seed, lz * 0.08f + settings.seed * 0.5f);

                    // Layer 0: Meadow Grass
                    // Layer 1: Deep Forest Moss
                    // Layer 2: Warm Dirt Path
                    // Layer 3: Rocky Hillside
                    float forestMask = SmoothStep(settings.clearingRadius - 2f, settings.clearingRadius + 10f, distCenter);
                    float mossWeight = forestMask * (0.45f + 0.55f * patchNoise);
                    float grassWeight = Mathf.Clamp01(1f - mossWeight * 0.85f);

                    // Dirt path + cozy earth apron right under the house porch
                    float pathDist = GetDistanceToDirtPath(lx, lz);
                    float pathWeight = 1f - SmoothStep(1.35f, 2.85f, pathDist);
                    float houseApron = 1f - SmoothStep(3.8f, 6.2f, distCenter);
                    float dirtWeight = Mathf.Clamp01(Mathf.Max(pathWeight, houseApron * 0.55f));

                    // Rock appears on steeper slopes or high ridges
                    float slopeRock = SmoothStep(16f, 30f, steepness);
                    float ridgeRock = SmoothStep(0.62f, 0.85f, heightNorm) * 0.65f;
                    float rockWeight = Mathf.Clamp01(Mathf.Max(slopeRock, ridgeRock));

                    // Priority blend: dirt & rock override base grass/moss naturally
                    float remaining = Mathf.Clamp01(1f - Mathf.Max(dirtWeight, rockWeight));
                    float baseSum = Mathf.Max(0.001f, grassWeight + mossWeight);
                    float w0 = (grassWeight / baseSum) * remaining;
                    float w1 = (mossWeight / baseSum) * remaining;
                    float w2 = dirtWeight * (1f - rockWeight * 0.5f);
                    float w3 = rockWeight;

                    float total = w0 + w1 + w2 + w3;
                    if (total < 0.0001f)
                    {
                        w0 = 1f;
                        total = 1f;
                    }

                    map[z, x, 0] = w0 / total;
                    map[z, x, 1] = w1 / total;
                    map[z, x, 2] = w2 / total;
                    map[z, x, 3] = w3 / total;
                }
            }

            return map;
        }

        private float GetDistanceToDirtPath(float lx, float lz)
        {
            // Inverse Unity Y-rotation: world terrain-local (lx, lz) -> house-local (hx, hz) where front door faces -Z
            float rad = settings.houseRotationY * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            float hx = lx * cos - lz * sin;
            float hz = lx * sin + lz * cos;

            // Path starts at the porch steps (hz = -3.6) and meanders outward to the forest edge
            if (hz > -3.2f)
            {
                return Vector2.Distance(new Vector2(hx, hz), new Vector2(0f, -3.2f));
            }

            float along = -hz - 3.2f;
            float pathCenterX = Mathf.Sin(along * 0.13f) * 3.8f + Mathf.Sin(along * 0.055f) * 2.2f;
            return Mathf.Abs(hx - pathCenterX);
        }

        private TerrainLayer[] CreateTerrainLayers(int seed)
        {
            TerrainLayer grass = new TerrainLayer
            {
                name = "Layer_MeadowGrass",
                diffuseTexture = ProceduralMeshFactory.CreateProceduralGroundTexture(
                    "Tex_MeadowGrass",
                    new Color(0.24f, 0.44f, 0.18f),
                    new Color(0.34f, 0.54f, 0.22f),
                    new Color(0.47f, 0.59f, 0.25f),
                    256, 8f, seed + 1),
                tileSize = new Vector2(10f, 10f),
                smoothness = 0.05f,
                metallic = 0f
            };

            TerrainLayer moss = new TerrainLayer
            {
                name = "Layer_ForestMoss",
                diffuseTexture = ProceduralMeshFactory.CreateProceduralGroundTexture(
                    "Tex_ForestMoss",
                    new Color(0.15f, 0.28f, 0.13f),
                    new Color(0.22f, 0.34f, 0.15f),
                    new Color(0.29f, 0.24f, 0.14f),
                    256, 10f, seed + 2),
                tileSize = new Vector2(12f, 12f),
                smoothness = 0.04f,
                metallic = 0f
            };

            TerrainLayer dirt = new TerrainLayer
            {
                name = "Layer_DirtPath",
                diffuseTexture = ProceduralMeshFactory.CreateProceduralGroundTexture(
                    "Tex_DirtPath",
                    new Color(0.45f, 0.34f, 0.22f),
                    new Color(0.55f, 0.43f, 0.29f),
                    new Color(0.36f, 0.27f, 0.18f),
                    256, 12f, seed + 3),
                tileSize = new Vector2(8f, 8f),
                smoothness = 0.06f,
                metallic = 0f
            };

            TerrainLayer rock = new TerrainLayer
            {
                name = "Layer_HillRock",
                diffuseTexture = ProceduralMeshFactory.CreateProceduralGroundTexture(
                    "Tex_HillRock",
                    new Color(0.39f, 0.39f, 0.37f),
                    new Color(0.49f, 0.48f, 0.45f),
                    new Color(0.30f, 0.34f, 0.28f),
                    256, 9f, seed + 4),
                tileSize = new Vector2(14f, 14f),
                smoothness = 0.12f,
                metallic = 0f
            };

            return new[] { grass, moss, dirt, rock };
        }

        private void ConfigureAtmosphere()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = settings.fogColor;
            RenderSettings.fogDensity = settings.fogDensity;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.72f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.46f, 0.54f, 0.44f);
            RenderSettings.ambientGroundColor = new Color(0.24f, 0.26f, 0.19f);

            Light sun = RenderSettings.sun;
            if (sun == null)
            {
                Light[] lights = FindObjectsOfType<Light>();
                for (int i = 0; i < lights.Length; i++)
                {
                    if (lights[i].type == LightType.Directional)
                    {
                        sun = lights[i];
                        break;
                    }
                }
            }

            if (sun == null)
            {
                GameObject sunObj = new GameObject("Directional Light");
                sun = sunObj.AddComponent<Light>();
                sun.type = LightType.Directional;
            }

            sun.color = settings.sunColor;
            sun.intensity = settings.sunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.78f;
            sun.transform.rotation = Quaternion.Euler(34f, -38f, 0f);
            RenderSettings.sun = sun;
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / Mathf.Max(0.0001f, edge1 - edge0));
            return t * t * (3f - 2f * t);
        }
    }
}
