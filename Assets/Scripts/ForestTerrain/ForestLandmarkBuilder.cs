using UnityEngine;

namespace CairoTerrain
{
    public static class ForestLandmarkBuilder
    {
        public static GameObject BuildCampfireSite(
            Transform parent,
            Vector3 worldPos,
            Terrain terrain,
            ForestMaterialPalette materials)
        {
            worldPos.y = SampleTerrainY(terrain, worldPos);

            GameObject root = new GameObject("CozyCampfire");
            root.transform.SetParent(parent, false);
            root.transform.position = worldPos;

            CampfireController controller = root.AddComponent<CampfireController>();

            // River stone ring (10 stones)
            for (int i = 0; i < 10; i++)
            {
                float a = (i / 10f) * Mathf.PI * 2f;
                Vector3 stonePos = new Vector3(Mathf.Cos(a) * 0.92f, 0.10f, Mathf.Sin(a) * 0.92f);
                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                stone.name = "FireStone_" + i;
                stone.transform.SetParent(root.transform, false);
                stone.transform.localPosition = stonePos;
                stone.transform.localScale = new Vector3(0.38f, 0.24f, 0.34f);
                stone.transform.localRotation = Quaternion.Euler(0f, i * 36f, 0f);
                stone.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? materials.RockGrey : materials.RockMossy;
            }

            // Crossed logs
            for (int i = 0; i < 4; i++)
            {
                GameObject log = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                log.name = "FireLog_" + i;
                log.transform.SetParent(root.transform, false);
                log.transform.localPosition = new Vector3(0f, 0.18f, 0f);
                log.transform.localRotation = Quaternion.Euler(72f, i * 45f, 0f);
                log.transform.localScale = new Vector3(0.14f, 0.56f, 0.14f);
                log.GetComponent<Renderer>().sharedMaterial = materials.TimberDark;
            }

            // Glowing ember core
            GameObject emberCore = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            emberCore.name = "EmberCore";
            emberCore.transform.SetParent(root.transform, false);
            emberCore.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            emberCore.transform.localScale = new Vector3(0.65f, 0.24f, 0.65f);
            RemoveCollider(emberCore);
            controller.emberCoreRenderer = emberCore.GetComponent<Renderer>();
            controller.emberCoreRenderer.sharedMaterial = materials.FireEmber;

            // Flickering warm campfire light
            GameObject lightObj = new GameObject("CampfireLight");
            lightObj.transform.SetParent(root.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            Light fireLight = lightObj.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1.0f, 0.58f, 0.20f);
            fireLight.intensity = 2.8f;
            fireLight.range = 14f;
            fireLight.shadows = LightShadows.None;
            controller.fireLight = fireLight;
            controller.baseIntensity = 2.8f;

            // Animated flames particle system
            controller.flameParticles = CreateFireParticles(root.transform, "CampfireFlames", materials.SmokeParticle, false);
            controller.emberParticles = CreateFireParticles(root.transform, "CampfireEmbers", materials.SmokeParticle, true);

            // 3 rustic log seating benches around the campfire
            float[] benchAngles = { 35f, 150f, 265f };
            for (int i = 0; i < benchAngles.Length; i++)
            {
                float rad = benchAngles[i] * Mathf.Deg2Rad;
                Vector3 benchWorld = worldPos + new Vector3(Mathf.Cos(rad) * 2.45f, 0f, Mathf.Sin(rad) * 2.45f);
                benchWorld.y = SampleTerrainY(terrain, benchWorld) + 0.24f;

                GameObject bench = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bench.name = "LogBench_" + i;
                bench.transform.SetParent(root.transform, true);
                bench.transform.position = benchWorld;
                bench.transform.rotation = Quaternion.LookRotation((worldPos - benchWorld).normalized, Vector3.up) * Quaternion.Euler(0f, 0f, 90f);
                bench.transform.localScale = new Vector3(0.46f, 0.95f, 0.46f);
                bench.GetComponent<Renderer>().sharedMaterial = materials.TreeBark;
            }

            return root;
        }

        public static GameObject BuildWishingWell(
            Transform parent,
            Vector3 worldPos,
            Terrain terrain,
            ForestMaterialPalette materials)
        {
            worldPos.y = SampleTerrainY(terrain, worldPos);

            GameObject well = new GameObject("StoneWishingWell");
            well.transform.SetParent(parent, false);
            well.transform.position = worldPos;

            // Stone cylindrical well wall
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wall.name = "WellBase";
            wall.transform.SetParent(well.transform, false);
            wall.transform.localPosition = new Vector3(0f, 0.42f, 0f);
            wall.transform.localScale = new Vector3(1.55f, 0.56f, 1.55f);
            wall.GetComponent<Renderer>().sharedMaterial = materials.Stone;

            // Dark water disc inside the well
            GameObject waterInside = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            waterInside.name = "WellWater";
            waterInside.transform.SetParent(well.transform, false);
            waterInside.transform.localPosition = new Vector3(0f, 0.88f, 0f);
            waterInside.transform.localScale = new Vector3(1.18f, 0.04f, 1.18f);
            RemoveCollider(waterInside);
            waterInside.GetComponent<Renderer>().sharedMaterial = materials.WaterMaterial;

            // Twin timber roof posts
            CreateBox("WellPost_L", well.transform, new Vector3(-0.68f, 1.38f, 0f), new Vector3(0.13f, 1.55f, 0.13f), materials.TimberDark);
            CreateBox("WellPost_R", well.transform, new Vector3(0.68f, 1.38f, 0f), new Vector3(0.13f, 1.55f, 0.13f), materials.TimberDark);

            // Crank axle & hanging bucket
            GameObject axle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            axle.name = "CrankAxle";
            axle.transform.SetParent(well.transform, false);
            axle.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            axle.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            axle.transform.localScale = new Vector3(0.08f, 0.78f, 0.08f);
            axle.GetComponent<Renderer>().sharedMaterial = materials.TimberWarm;

            CreateBox("WellRope", well.transform, new Vector3(0f, 1.32f, 0f), new Vector3(0.03f, 0.56f, 0.03f), materials.TimberWarm);

            GameObject bucket = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bucket.name = "WellBucket";
            bucket.transform.SetParent(well.transform, false);
            bucket.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            bucket.transform.localScale = new Vector3(0.32f, 0.18f, 0.32f);
            bucket.GetComponent<Renderer>().sharedMaterial = materials.TimberWarm;

            // Mini pitched shingled roof (two sloped eaves)
            GameObject roofL = CreateBox("WellRoof_L", well.transform, new Vector3(-0.52f, 2.38f, 0f), new Vector3(1.20f, 0.10f, 1.65f), materials.RoofShingle);
            roofL.transform.localRotation = Quaternion.Euler(0f, 0f, 34f);
            GameObject roofR = CreateBox("WellRoof_R", well.transform, new Vector3(0.52f, 2.38f, 0f), new Vector3(1.20f, 0.10f, 1.65f), materials.RoofShingle);
            roofR.transform.localRotation = Quaternion.Euler(0f, 0f, -34f);

            return well;
        }

        public static GameObject BuildForestPondAndDock(
            Transform parent,
            Vector3 pondCenterWorld,
            float waterLevelY,
            float pondRadius,
            Terrain terrain,
            ForestMaterialPalette materials,
            Mesh waterDiscMesh,
            Mesh rowboatMesh,
            int seed)
        {
            GameObject pondRoot = new GameObject("ForestPond");
            pondRoot.transform.SetParent(parent, false);
            pondRoot.transform.position = new Vector3(pondCenterWorld.x, waterLevelY, pondCenterWorld.z);

            // Animated water surface mesh
            GameObject waterObj = new GameObject("PondWaterSurface");
            waterObj.transform.SetParent(pondRoot.transform, false);
            waterObj.AddComponent<MeshFilter>().sharedMesh = waterDiscMesh;
            MeshRenderer waterMR = waterObj.AddComponent<MeshRenderer>();
            waterMR.sharedMaterial = materials.WaterMaterial;
            waterMR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Wooden fishing pier on the eastern edge facing the clearing (+X side of pond)
            Vector3 dockStart = new Vector3(pondRadius * 0.92f, 0.35f, 0.5f);
            GameObject dock = new GameObject("WoodenFishingDock");
            dock.transform.SetParent(pondRoot.transform, false);
            dock.transform.localPosition = dockStart;
            dock.transform.localRotation = Quaternion.Euler(0f, -12f, 0f);

            const int plankCount = 11;
            const float plankSpacing = 0.42f;
            float dockLength = plankCount * plankSpacing;
            for (int i = 0; i < plankCount; i++)
            {
                float x = -i * plankSpacing;
                CreateBox("DockPlank_" + i, dock.transform, new Vector3(x, 0f, 0f), new Vector3(0.36f, 0.09f, 2.15f), materials.TimberWarm);
            }
            // Side stringer beams
            CreateBox("DockBeam_L", dock.transform, new Vector3(-dockLength * 0.46f, -0.09f, -0.82f), new Vector3(dockLength, 0.12f, 0.14f), materials.TimberDark);
            CreateBox("DockBeam_R", dock.transform, new Vector3(-dockLength * 0.46f, -0.09f, 0.82f), new Vector3(dockLength, 0.12f, 0.14f), materials.TimberDark);

            // Mooring pilings
            float[] pilingX = { -0.4f, -dockLength * 0.5f, -dockLength + 0.3f };
            for (int i = 0; i < pilingX.Length; i++)
            {
                float postH = i == pilingX.Length - 1 ? 2.4f : 1.9f;
                float yOff = i == pilingX.Length - 1 ? -0.35f : -0.60f;
                GameObject pL = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pL.name = "DockPiling_L_" + i;
                pL.transform.SetParent(dock.transform, false);
                pL.transform.localPosition = new Vector3(pilingX[i], yOff, -1.08f);
                pL.transform.localScale = new Vector3(0.20f, postH * 0.5f, 0.20f);
                pL.GetComponent<Renderer>().sharedMaterial = materials.TimberDark;

                GameObject pR = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pR.name = "DockPiling_R_" + i;
                pR.transform.SetParent(dock.transform, false);
                pR.transform.localPosition = new Vector3(pilingX[i], yOff, 1.08f);
                pR.transform.localScale = new Vector3(0.20f, postH * 0.5f, 0.20f);
                pR.GetComponent<Renderer>().sharedMaterial = materials.TimberDark;
            }

            // Warm lantern perched at the end of the dock
            Vector3 dockLanternLocal = new Vector3(-dockLength + 0.3f, 0.96f, 1.08f);
            CreateBox("DockLanternGlass", dock.transform, dockLanternLocal, new Vector3(0.18f, 0.24f, 0.18f), materials.LanternGlow);
            CreateBox("DockLanternCap", dock.transform, dockLanternLocal + Vector3.up * 0.15f, new Vector3(0.24f, 0.06f, 0.24f), materials.MetalDark);
            GameObject dockLightObj = new GameObject("DockLanternLight");
            dockLightObj.transform.SetParent(dock.transform, false);
            dockLightObj.transform.localPosition = dockLanternLocal + Vector3.up * 0.05f;
            Light dockLight = dockLightObj.AddComponent<Light>();
            dockLight.type = LightType.Point;
            dockLight.color = new Color(1.0f, 0.80f, 0.45f);
            dockLight.intensity = 1.6f;
            dockLight.range = 9.5f;
            dockLight.shadows = LightShadows.None;
            dockLightObj.AddComponent<WarmLightFlicker>();

            // Bobbing moored wooden rowboat beside the dock
            GameObject boat = new GameObject("MooredRowboat");
            boat.transform.SetParent(pondRoot.transform, false);
            boat.transform.localPosition = new Vector3(pondRadius * 0.24f, -0.05f, -1.95f);
            boat.transform.localRotation = Quaternion.Euler(0f, 34f, 0f);
            boat.AddComponent<MeshFilter>().sharedMesh = rowboatMesh;
            boat.AddComponent<MeshRenderer>().sharedMaterial = materials.TimberWarm;
            boat.AddComponent<MeshCollider>().sharedMesh = rowboatMesh;

            // Boat wooden bench seats + resting oar
            CreateBox("BoatSeat_Mid", boat.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.24f, 0.06f, 0.30f), materials.TimberDark);
            CreateBox("BoatSeat_Back", boat.transform, new Vector3(0f, 0.36f, -0.82f), new Vector3(0.95f, 0.06f, 0.26f), materials.TimberDark);
            GameObject oar = CreateBox("BoatOar", boat.transform, new Vector3(0.18f, 0.44f, 0.1f), new Vector3(0.06f, 0.06f, 2.2f), materials.TimberWarm);
            oar.transform.localRotation = Quaternion.Euler(2f, 14f, 0f);
            FloatingBob boatBob = boat.AddComponent<FloatingBob>();
            boatBob.bobAmplitude = 0.05f;
            boatBob.bobSpeed = 1.35f;
            boatBob.tiltAngle = 2.8f;

            // Floating lily pads with pink & white lotus blossoms
            System.Random rng = new System.Random(seed + 777);
            for (int i = 0; i < 16; i++)
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                float r = pondRadius * (0.22f + (float)rng.NextDouble() * 0.56f);
                Vector3 padPos = new Vector3(Mathf.Cos(angle) * r, 0.03f, Mathf.Sin(angle) * r);
                if (Vector3.Distance(padPos, boat.transform.localPosition) < 2.4f) continue;

                GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pad.name = "LilyPad_" + i;
                pad.transform.SetParent(pondRoot.transform, false);
                pad.transform.localPosition = padPos;
                float padScale = 0.45f + (float)rng.NextDouble() * 0.42f;
                pad.transform.localScale = new Vector3(padScale, 0.02f, padScale);
                RemoveCollider(pad);
                pad.GetComponent<Renderer>().sharedMaterial = materials.LilyPadGreen;

                FloatingBob padBob = pad.AddComponent<FloatingBob>();
                padBob.bobAmplitude = 0.025f;
                padBob.bobSpeed = 1.6f;
                padBob.tiltAngle = 1.4f;

                if (rng.NextDouble() < 0.42)
                {
                    GameObject lotus = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    lotus.name = "Lotus";
                    lotus.transform.SetParent(pad.transform, false);
                    lotus.transform.localPosition = new Vector3(0f, 2.5f, 0f);
                    lotus.transform.localScale = new Vector3(0.32f, 3.8f, 0.32f);
                    RemoveCollider(lotus);
                    lotus.GetComponent<Renderer>().sharedMaterial = rng.NextDouble() < 0.65 ? materials.FlowerPink : materials.FlowerWhite;
                }
            }

            // Shoreline cattails & reeds circling the pond bank
            for (int i = 0; i < 36; i++)
            {
                float a = (i / 36f) * Mathf.PI * 2f + ((float)rng.NextDouble() - 0.5f) * 0.14f;
                // Leave gap around the dock entrance
                if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 5f)) < 22f) continue;

                float r = pondRadius * (0.88f + (float)rng.NextDouble() * 0.22f);
                Vector3 reedWorld = pondCenterWorld + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                reedWorld.y = SampleTerrainY(terrain, reedWorld);

                GameObject cluster = new GameObject("ReedCluster_" + i);
                cluster.transform.SetParent(pondRoot.transform, true);
                cluster.transform.position = reedWorld;

                for (int s = 0; s < 3; s++)
                {
                    float h = 0.85f + (float)rng.NextDouble() * 0.55f;
                    GameObject stalk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    stalk.name = "Reed_" + s;
                    stalk.transform.SetParent(cluster.transform, false);
                    stalk.transform.localPosition = new Vector3((s - 1) * 0.14f, h * 0.5f, (s % 2) * 0.12f);
                    stalk.transform.localRotation = Quaternion.Euler(((float)rng.NextDouble() - 0.5f) * 14f, 0f, ((float)rng.NextDouble() - 0.5f) * 14f);
                    stalk.transform.localScale = new Vector3(0.055f, h * 0.5f, 0.055f);
                    RemoveCollider(stalk);
                    stalk.GetComponent<Renderer>().sharedMaterial = materials.GrassBlade;

                    if (s == 1)
                    {
                        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        head.name = "CattailHead";
                        head.transform.SetParent(stalk.transform, false);
                        head.transform.localPosition = new Vector3(0f, 0.72f, 0f);
                        head.transform.localScale = new Vector3(2.1f, 0.22f, 2.1f);
                        RemoveCollider(head);
                        head.GetComponent<Renderer>().sharedMaterial = materials.TimberDark;
                    }
                }
            }

            return pondRoot;
        }

        public static void ScatterForestMushrooms(
            Transform parent,
            Terrain terrain,
            Vector3 clearingCenter,
            float clearingRadius,
            ForestMaterialPalette materials,
            int seed)
        {
            GameObject mushRoot = new GameObject("ForestMushrooms");
            mushRoot.transform.SetParent(parent, false);
            System.Random rng = new System.Random(seed + 404);

            for (int c = 0; c < 18; c++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float r = clearingRadius * 0.55f + (float)rng.NextDouble() * 18f;
                Vector3 baseWorld = clearingCenter + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                baseWorld.y = SampleTerrainY(terrain, baseWorld);

                int count = 2 + rng.Next(3);
                for (int m = 0; m < count; m++)
                {
                    Vector3 offset = new Vector3(((float)rng.NextDouble() - 0.5f) * 0.65f, 0f, ((float)rng.NextDouble() - 0.5f) * 0.65f);
                    Vector3 pos = baseWorld + offset;
                    pos.y = SampleTerrainY(terrain, pos);
                    float scale = 0.55f + (float)rng.NextDouble() * 0.65f;

                    GameObject mush = new GameObject("Toadstool_" + c + "_" + m);
                    mush.transform.SetParent(mushRoot.transform, false);
                    mush.transform.position = pos;
                    mush.transform.localScale = Vector3.one * scale;

                    GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    stem.name = "Stem";
                    stem.transform.SetParent(mush.transform, false);
                    stem.transform.localPosition = new Vector3(0f, 0.14f, 0f);
                    stem.transform.localScale = new Vector3(0.11f, 0.15f, 0.11f);
                    RemoveCollider(stem);
                    stem.GetComponent<Renderer>().sharedMaterial = materials.WallPlaster;

                    GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    cap.name = "Cap";
                    cap.transform.SetParent(mush.transform, false);
                    cap.transform.localPosition = new Vector3(0f, 0.28f, 0f);
                    cap.transform.localScale = new Vector3(0.34f, 0.19f, 0.34f);
                    RemoveCollider(cap);
                    cap.GetComponent<Renderer>().sharedMaterial = materials.MushroomRed;
                }
            }
        }

        private static ParticleSystem CreateFireParticles(Transform parent, string name, Material mat, bool isEmbers)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            obj.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = ps.emission;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;

            if (!isEmbers)
            {
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(1.1f, 1.8f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.32f, 0.55f);
                main.maxParticles = 32;
                emission.rateOverTime = 22f;
                shape.angle = 12f;
                shape.radius = 0.26f;

                ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
                col.enabled = true;
                Gradient g = new Gradient();
                g.SetKeys(
                    new[]
                    {
                        new GradientColorKey(new Color(1.0f, 0.92f, 0.35f), 0f),
                        new GradientColorKey(new Color(1.0f, 0.42f, 0.08f), 0.55f),
                        new GradientColorKey(new Color(0.35f, 0.12f, 0.06f), 1f)
                    },
                    new[]
                    {
                        new GradientAlphaKey(0f, 0f),
                        new GradientAlphaKey(0.85f, 0.18f),
                        new GradientAlphaKey(0f, 1f)
                    });
                col.color = g;
            }
            else
            {
                main.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 3.2f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.09f);
                main.startColor = new Color(1.0f, 0.72f, 0.22f, 0.95f);
                main.maxParticles = 28;
                emission.rateOverTime = 8f;
                shape.angle = 26f;
                shape.radius = 0.34f;
            }

            ParticleSystemRenderer renderer = obj.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = mat;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        private static GameObject CreateBox(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = localPos;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = mat;
            return box;
        }

        private static float SampleTerrainY(Terrain terrain, Vector3 worldPos)
        {
            return terrain != null ? terrain.SampleHeight(worldPos) + terrain.transform.position.y : worldPos.y;
        }

        private static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col == null) return;
            if (Application.isPlaying) Object.Destroy(col);
            else Object.DestroyImmediate(col);
        }
    }
}
