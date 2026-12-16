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
            EnsureUpgradedSettings();

            Transform existing = transform.Find("ForestField_Generated");
            bool needsUpgrade = existing == null
                || existing.Find("ForestAtmosphereController") == null
                || (settings.includePondAndDock && existing.Find("ForestPond") == null);

            if (needsUpgrade)
            {
                Generate(null, null);
            }

            if (FindObjectOfType<ForestCharacterController>() == null)
            {
                SpawnPlayerOnPath();
            }
        }

        public void EnsureUpgradedSettings()
        {
            if (settings == null)
            {
                settings = new ForestTerrainSettings();
                return;
            }

            if (settings.settingsVersion < 2 || settings.pondRadius < 1f)
            {
                settings.clearingRadius = 15.5f;
                settings.clearingHeightNormalized = 0.24f;
                settings.includePondAndDock = true;
                settings.pondOffset = new Vector2(-23f, -8f);
                settings.pondRadius = 11.5f;
                settings.includeCampfireAndWell = true;
                settings.includeWildlifeAndAudio = true;
                settings.startingTimeOfDay = 16.4f;
                settings.settingsVersion = 2;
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
            Vector3 spawnPos = transform.position + houseFront * 12.2f;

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
            EnsureUpgradedSettings();
            ClearGenerated();

            GameObject root = new GameObject("ForestField_Generated");
            root.transform.SetParent(transform, false);
            GeneratedRoot = root;

            ForestMaterialPalette palette = customPalette ?? ForestMaterialPalette.CreateRuntimePalette(settings.seed);

            // Shared procedural meshes matching upgraded walk-in cabin & pond dock
            Mesh gableRoofMesh = ProceduralMeshFactory.CreateGableRoofMesh(6.70f, 6.00f, 2.632f, 0.16f);
            Mesh gableWallMesh = ProceduralMeshFactory.CreateGableWallMesh(5.60f, 2.20f, 4.80f);
            Mesh pineConeMesh = ProceduralMeshFactory.CreateConeMesh(1f, 0f, 1f, 7);
            Mesh grassTuftMesh = ProceduralMeshFactory.CreateGrassTuftMesh(5, 0.55f, 0.24f);
            Mesh waterDiscMesh = ProceduralMeshFactory.CreateWaterDiscMesh(settings.pondRadius * 1.06f, 14, 36);
            Mesh rowboatMesh = ProceduralMeshFactory.CreateRowboatMesh();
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

            List<Mesh> allMeshes = new List<Mesh>
            {
                gableRoofMesh, gableWallMesh, pineConeMesh, grassTuftMesh, waterDiscMesh, rowboatMesh
            };
            allMeshes.AddRange(rockMeshes);

            // 1. TerrainData + PBR TerrainLayers (with normal maps)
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

            if (onAssetsCreated != null)
            {
                onAssetsCreated(terrainData, layers, allMeshes.ToArray(), palette);
            }

            // 2. Sculpt heightmap (hills + flat clearing + carved forest pond basin + gentle footpaths)
            float[,] heights = GenerateHeightmap(hmRes);
            terrainData.SetHeights(0, 0, heights);

            // 3. Paint splatmap (meadow grass, deep forest moss, dirt/sand paths & shore, rocky slopes)
            float[,,] splatmap = GenerateSplatmap(terrainData, alphaRes);
            terrainData.SetAlphamaps(0, 0, splatmap);

            // 4. Create Terrain GameObject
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

            // 5. Build the walk-in little forest house at the center of the clearing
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

            // 6. Build Cozy Landmarks: Campfire, Wishing Well, Forest Pond + Dock + Rowboat, Mushrooms
            Vector3 campfireWorldPos = houseWorldPos + new Vector3(9.4f, 0f, -4.8f);
            CampfireController campfireCtrl = null;
            if (settings.includeCampfireAndWell)
            {
                GameObject campfireObj = ForestLandmarkBuilder.BuildCampfireSite(root.transform, campfireWorldPos, terrain, palette);
                campfireCtrl = campfireObj.GetComponent<CampfireController>();

                Vector3 wellPos = houseWorldPos + new Vector3(-8.4f, 0f, -2.5f);
                ForestLandmarkBuilder.BuildWishingWell(root.transform, wellPos, terrain, palette);
            }

            Vector3 pondWorldPos = transform.position + new Vector3(settings.pondOffset.x, 0f, settings.pondOffset.y);
            if (settings.includePondAndDock)
            {
                float waterLevelY = terrain.transform.position.y + (settings.clearingHeightNormalized - 0.055f) * settings.maxTerrainHeight;
                ForestLandmarkBuilder.BuildForestPondAndDock(
                    root.transform,
                    pondWorldPos,
                    waterLevelY,
                    settings.pondRadius,
                    terrain,
                    palette,
                    waterDiscMesh,
                    rowboatMesh,
                    settings.seed);
            }

            ForestLandmarkBuilder.ScatterForestMushrooms(root.transform, terrain, houseWorldPos, settings.clearingRadius, palette, settings.seed);

            // 7. Populate surrounding pine/broadleaf forest, boulders, bushes, and meadow tufts
            ForestPropBuilder.PopulateForest(
                root.transform,
                terrain,
                settings,
                palette,
                GetExclusionDistanceToWalkableAreas,
                pineConeMesh,
                rockMeshes,
                grassTuftMesh);

            // 8. Wildlife (birds, butterflies, fireflies, falling leaves) + Spatial Forest Audio
            ParticleSystem fireflies = null;
            if (settings.includeWildlifeAndAudio)
            {
                fireflies = ForestWildlifeBuilder.BuildWildlifeAndAtmosphereParticles(
                    root.transform, houseWorldPos, terrain, palette, settings.seed);

                GameObject audioObj = new GameObject("ForestAudioAmbience");
                audioObj.transform.SetParent(root.transform, false);
                ForestAudioAmbience audio = audioObj.AddComponent<ForestAudioAmbience>();
                audio.campfireWorldPos = campfireWorldPos;
                audio.pondWorldPos = pondWorldPos;
                audio.campfire = campfireCtrl;
            }

            // 9. Atmospheric custom Skybox, Golden Hour Sunlight & Interactive Day/Night Cycle (Press T)
            if (settings.configureLightingAndFog)
            {
                Light sun = ConfigureSunLight();
                GameObject atmoObj = new GameObject("ForestAtmosphereController");
                atmoObj.transform.SetParent(root.transform, false);
                ForestAtmosphereController atmo = atmoObj.AddComponent<ForestAtmosphereController>();
                atmo.timeOfDay = settings.startingTimeOfDay;
                atmo.sunLight = sun;
                atmo.skyboxMaterial = palette.SkyboxMaterial;
                atmo.firefliesParticles = fireflies;
                atmo.ApplyAtmosphere(settings.startingTimeOfDay);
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
                if (Application.isPlaying) Destroy(toDestroy[i]);
                else DestroyImmediate(toDestroy[i]);
            }
            GeneratedRoot = null;
            GeneratedTerrain = null;
        }

        public void FrameMainCamera()
        {
            Camera cam = Camera.main;
            if (cam == null) cam = FindObjectOfType<Camera>();
            if (cam == null || GeneratedTerrain == null) return;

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

                    float macro = Mathf.PerlinNoise(lx * settings.hillScale + ox1, lz * settings.hillScale + oy1);
                    float medium = Mathf.PerlinNoise(lx * settings.detailScale + ox2, lz * settings.detailScale + oy2);
                    float fine = Mathf.PerlinNoise(lx * 0.14f + ox1 * 0.5f, lz * 0.14f + oy2 * 0.5f);

                    float distFromCenter = Mathf.Sqrt(lx * lx + lz * lz);
                    float edgeFactor = Mathf.Clamp01((distFromCenter - half * 0.42f) / (half * 0.58f));
                    float bowlRim = edgeFactor * edgeFactor * 0.36f;

                    float rawHeight = 0.16f + macro * 0.42f + medium * 0.15f + fine * 0.04f + bowlRim;

                    // Flatten central meadow clearing for house, campfire & wishing well
                    float clearingT = SmoothStep(
                        settings.clearingRadius * 0.65f,
                        settings.clearingRadius + settings.clearingBlendWidth,
                        distFromCenter);

                    float finalHeight = Mathf.Lerp(settings.clearingHeightNormalized, rawHeight, clearingT);

                    // Gently soften terrain along the dirt paths
                    float pathDist = GetDistanceToDirtPath(lx, lz);
                    if (pathDist < 4.5f)
                    {
                        float pathT = SmoothStep(1.4f, 4.5f, pathDist);
                        float gentlePathHeight = Mathf.Lerp(settings.clearingHeightNormalized, finalHeight, 0.52f);
                        finalHeight = Mathf.Lerp(gentlePathHeight, finalHeight, pathT);
                    }

                    // Carve serene forest pond basin
                    if (settings.includePondAndDock)
                    {
                        float pondDist = Vector2.Distance(new Vector2(lx, lz), settings.pondOffset);
                        float basinOuter = settings.pondRadius + 6.5f;
                        if (pondDist < basinOuter)
                        {
                            // Smooth bank transition down into a sunken pond bed
                            float bankT = SmoothStep(settings.pondRadius * 0.85f, basinOuter, pondDist);
                            float shoreHeight = Mathf.Lerp(settings.clearingHeightNormalized - 0.015f, finalHeight, bankT);

                            float bedT = 1f - SmoothStep(settings.pondRadius * 0.30f, settings.pondRadius * 1.10f, pondDist);
                            float pondBedHeight = settings.clearingHeightNormalized - 0.165f;
                            finalHeight = Mathf.Lerp(shoreHeight, pondBedHeight, bedT);
                        }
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

                    float forestMask = SmoothStep(settings.clearingRadius - 2f, settings.clearingRadius + 10f, distCenter);
                    float mossWeight = forestMask * (0.45f + 0.55f * patchNoise);
                    float grassWeight = Mathf.Clamp01(1f - mossWeight * 0.85f);

                    float pathDist = GetDistanceToDirtPath(lx, lz);
                    float pathWeight = 1f - SmoothStep(1.35f, 2.85f, pathDist);
                    float houseApron = 1f - SmoothStep(3.8f, 6.2f, distCenter);

                    // Sandy/pebble pond shore and bed
                    float pondShoreWeight = 0f;
                    if (settings.includePondAndDock)
                    {
                        float pondDist = Vector2.Distance(new Vector2(lx, lz), settings.pondOffset);
                        pondShoreWeight = 1f - SmoothStep(settings.pondRadius * 0.92f, settings.pondRadius + 2.8f, pondDist);
                    }

                    float dirtWeight = Mathf.Clamp01(Mathf.Max(Mathf.Max(pathWeight, houseApron * 0.55f), pondShoreWeight * 0.92f));

                    float slopeRock = SmoothStep(16f, 30f, steepness);
                    float ridgeRock = SmoothStep(0.62f, 0.85f, heightNorm) * 0.65f;
                    float rockWeight = Mathf.Clamp01(Mathf.Max(slopeRock, ridgeRock));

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

        private float GetExclusionDistanceToWalkableAreas(float lx, float lz)
        {
            float d = GetDistanceToDirtPath(lx, lz);

            if (settings.includePondAndDock)
            {
                float pondDist = Vector2.Distance(new Vector2(lx, lz), settings.pondOffset);
                // Keep trees/rocks cleanly outside the pond & bank
                float pondMargin = pondDist - (settings.pondRadius + 2.4f);
                d = Mathf.Min(d, Mathf.Max(0f, pondMargin));
            }

            if (settings.includeCampfireAndWell)
            {
                float campfireDist = Vector2.Distance(new Vector2(lx, lz), new Vector2(9.4f, -4.8f)) - 3.6f;
                float wellDist = Vector2.Distance(new Vector2(lx, lz), new Vector2(-8.4f, -2.5f)) - 2.6f;
                d = Mathf.Min(d, Mathf.Max(0f, Mathf.Min(campfireDist, wellDist)));
            }

            return d;
        }

        private float GetDistanceToDirtPath(float lx, float lz)
        {
            // Main winding path from front porch (-Z in house space)
            float rad = settings.houseRotationY * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            float hx = lx * cos - lz * sin;
            float hz = lx * sin + lz * cos;

            float mainPathDist;
            if (hz > -3.2f)
            {
                mainPathDist = Vector2.Distance(new Vector2(hx, hz), new Vector2(0f, -3.2f));
            }
            else
            {
                float along = -hz - 3.2f;
                float pathCenterX = Mathf.Sin(along * 0.13f) * 3.8f + Mathf.Sin(along * 0.055f) * 2.2f;
                mainPathDist = Mathf.Abs(hx - pathCenterX);
            }

            if (!settings.includePondAndDock)
            {
                return mainPathDist;
            }

            // Side footpath from front yard (-3, -8) to the wooden pond dock entrance
            Vector2 pA = new Vector2(-2.5f, -7.8f);
            Vector2 pB = settings.pondOffset + new Vector2(settings.pondRadius * 0.96f, 0.5f);
            float sideDist = DistanceToSegment(new Vector2(lx, lz), pA, pB);

            return Mathf.Min(mainPathDist, sideDist);
        }

        private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.0001f) return Vector2.Distance(p, a);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            return Vector2.Distance(p, a + ab * t);
        }

        private TerrainLayer[] CreateTerrainLayers(int seed)
        {
            Texture2D grassTex = ProceduralMeshFactory.CreateProceduralGroundTexture(
                "Tex_MeadowGrass", new Color(0.24f, 0.45f, 0.18f), new Color(0.35f, 0.55f, 0.22f), new Color(0.49f, 0.61f, 0.26f),
                256, 8f, seed + 1);
            Texture2D mossTex = ProceduralMeshFactory.CreateProceduralGroundTexture(
                "Tex_ForestMoss", new Color(0.14f, 0.27f, 0.13f), new Color(0.22f, 0.35f, 0.15f), new Color(0.30f, 0.24f, 0.14f),
                256, 10f, seed + 2);
            Texture2D dirtTex = ProceduralMeshFactory.CreateProceduralGroundTexture(
                "Tex_DirtPath", new Color(0.46f, 0.35f, 0.22f), new Color(0.57f, 0.45f, 0.30f), new Color(0.36f, 0.27f, 0.18f),
                256, 12f, seed + 3);
            Texture2D rockTex = ProceduralMeshFactory.CreateProceduralGroundTexture(
                "Tex_HillRock", new Color(0.39f, 0.39f, 0.37f), new Color(0.50f, 0.49f, 0.46f), new Color(0.30f, 0.35f, 0.28f),
                256, 9f, seed + 4);

            TerrainLayer grass = new TerrainLayer
            {
                name = "Layer_MeadowGrass",
                diffuseTexture = grassTex,
                normalMapTexture = ProceduralTextureFactory.CreateNormalFromAlbedo("Tex_MeadowGrass_Normal", grassTex, 1.8f),
                normalScale = 0.7f,
                tileSize = new Vector2(10f, 10f),
                smoothness = 0.06f,
                metallic = 0f
            };

            TerrainLayer moss = new TerrainLayer
            {
                name = "Layer_ForestMoss",
                diffuseTexture = mossTex,
                normalMapTexture = ProceduralTextureFactory.CreateNormalFromAlbedo("Tex_ForestMoss_Normal", mossTex, 2.0f),
                normalScale = 0.8f,
                tileSize = new Vector2(12f, 12f),
                smoothness = 0.04f,
                metallic = 0f
            };

            TerrainLayer dirt = new TerrainLayer
            {
                name = "Layer_DirtPath",
                diffuseTexture = dirtTex,
                normalMapTexture = ProceduralTextureFactory.CreateNormalFromAlbedo("Tex_DirtPath_Normal", dirtTex, 2.2f),
                normalScale = 0.85f,
                tileSize = new Vector2(8f, 8f),
                smoothness = 0.06f,
                metallic = 0f
            };

            TerrainLayer rock = new TerrainLayer
            {
                name = "Layer_HillRock",
                diffuseTexture = rockTex,
                normalMapTexture = ProceduralTextureFactory.CreateNormalFromAlbedo("Tex_HillRock_Normal", rockTex, 2.8f),
                normalScale = 1.0f,
                tileSize = new Vector2(14f, 14f),
                smoothness = 0.12f,
                metallic = 0f
            };

            return new[] { grass, moss, dirt, rock };
        }

        private Light ConfigureSunLight()
        {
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
            sun.shadowBias = 0.04f;
            sun.shadowNormalBias = 0.35f;
            RenderSettings.sun = sun;
            return sun;
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / Mathf.Max(0.0001f, edge1 - edge0));
            return t * t * (3f - 2f * t);
        }
    }
}
