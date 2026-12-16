using UnityEngine;

namespace CairoTerrain
{
    public static class ForestHouseBuilder
    {
        public static GameObject BuildLittleHouse(
            Transform parent,
            Vector3 worldPosition,
            ForestTerrainSettings settings,
            ForestMaterialPalette materials,
            Terrain terrain,
            Mesh gableRoofMesh,
            Mesh gableWallMesh)
        {
            GameObject houseRoot = new GameObject("LittleForestHouse");
            houseRoot.transform.SetParent(parent, false);
            houseRoot.transform.position = worldPosition;
            houseRoot.transform.rotation = Quaternion.Euler(0f, settings.houseRotationY, 0f);
            houseRoot.transform.localScale = Vector3.one * settings.houseScale;

            // Core cottage dimensions (in meters)
            const float bodyWidth = 5.4f;
            const float bodyDepth = 4.6f;
            const float bodyHeight = 2.75f;
            const float foundationHeight = 0.70f;
            const float ridgeHeight = 2.15f;

            // 1. Stone foundation (extends slightly below terrain so it never floats on slopes)
            CreateBox("StoneFoundation", houseRoot.transform,
                new Vector3(0f, foundationHeight * 0.5f - 0.35f, 0f),
                new Vector3(bodyWidth + 0.35f, foundationHeight + 0.70f, bodyDepth + 0.35f),
                materials.Stone);

            // 2. Main plaster walls
            float wallBaseY = foundationHeight;
            CreateBox("MainWalls", houseRoot.transform,
                new Vector3(0f, wallBaseY + bodyHeight * 0.5f, 0f),
                new Vector3(bodyWidth, bodyHeight, bodyDepth),
                materials.WallPlaster);

            // 3. Corner & horizontal timber beams for cozy half-timber cottage charm
            float beamSize = 0.22f;
            float hx = bodyWidth * 0.5f;
            float hz = bodyDepth * 0.5f;
            Vector3[] cornerPositions =
            {
                new Vector3(-hx, wallBaseY + bodyHeight * 0.5f, -hz),
                new Vector3(hx, wallBaseY + bodyHeight * 0.5f, -hz),
                new Vector3(-hx, wallBaseY + bodyHeight * 0.5f, hz),
                new Vector3(hx, wallBaseY + bodyHeight * 0.5f, hz)
            };
            for (int i = 0; i < cornerPositions.Length; i++)
            {
                CreateBox("CornerBeam_" + i, houseRoot.transform,
                    cornerPositions[i],
                    new Vector3(beamSize, bodyHeight + 0.08f, beamSize),
                    materials.TimberDark);
            }

            // Horizontal fascia trim along top and base of walls
            CreateBox("BaseTrimFrontBack", houseRoot.transform,
                new Vector3(0f, wallBaseY + 0.08f, 0f),
                new Vector3(bodyWidth + 0.16f, 0.16f, bodyDepth + 0.16f),
                materials.TimberDark);
            CreateBox("TopTrimEaves", houseRoot.transform,
                new Vector3(0f, wallBaseY + bodyHeight - 0.06f, 0f),
                new Vector3(bodyWidth + 0.18f, 0.14f, bodyDepth + 0.18f),
                materials.TimberDark);

            // 4. Triangular gable walls (front and back attic fill)
            GameObject gableWall = new GameObject("GableWalls");
            gableWall.transform.SetParent(houseRoot.transform, false);
            gableWall.transform.localPosition = new Vector3(0f, wallBaseY + bodyHeight, 0f);
            MeshFilter gableFilter = gableWall.AddComponent<MeshFilter>();
            gableFilter.sharedMesh = gableWallMesh;
            MeshRenderer gableRenderer = gableWall.AddComponent<MeshRenderer>();
            gableRenderer.sharedMaterial = materials.WallPlaster;
            gableWall.AddComponent<MeshCollider>().sharedMesh = gableWallMesh;

            // 5. Pitched gable roof with cozy overhang flush with the gable slope
            GameObject roofObj = new GameObject("GableRoof");
            roofObj.transform.SetParent(houseRoot.transform, false);
            roofObj.transform.localPosition = new Vector3(0f, wallBaseY + bodyHeight - 0.438f, 0f);
            MeshFilter roofFilter = roofObj.AddComponent<MeshFilter>();
            roofFilter.sharedMesh = gableRoofMesh;
            MeshRenderer roofRenderer = roofObj.AddComponent<MeshRenderer>();
            roofRenderer.sharedMaterial = materials.RoofShingle;
            roofObj.AddComponent<MeshCollider>().sharedMesh = gableRoofMesh;

            // Wooden ridge beam capping the peak
            CreateBox("RoofRidgeCap", houseRoot.transform,
                new Vector3(0f, wallBaseY + bodyHeight + ridgeHeight + 0.14f, 0f),
                new Vector3(0.24f, 0.22f, bodyDepth + 1.20f),
                materials.TimberDark);

            // 6. Front wooden porch, posts, awning & steps (facing -Z)
            float porchDepth = 1.65f;
            float porchWidth = 3.1f;
            float porchCenterZ = -(bodyDepth * 0.5f + porchDepth * 0.5f);
            CreateBox("PorchDeck", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.10f, porchCenterZ),
                new Vector3(porchWidth, 0.22f, porchDepth),
                materials.TimberWarm);

            // Porch stone footing
            CreateBox("PorchSupport", houseRoot.transform,
                new Vector3(0f, wallBaseY * 0.5f - 0.45f, porchCenterZ),
                new Vector3(porchWidth - 0.2f, wallBaseY + 0.5f, porchDepth - 0.2f),
                materials.Stone);

            // Porch posts
            float postZ = -(bodyDepth * 0.5f + porchDepth - 0.16f);
            float postHeight = 2.15f;
            CreateBox("PorchPost_L", houseRoot.transform,
                new Vector3(-porchWidth * 0.5f + 0.16f, wallBaseY + postHeight * 0.5f, postZ),
                new Vector3(0.15f, postHeight, 0.15f),
                materials.TimberDark);
            CreateBox("PorchPost_R", houseRoot.transform,
                new Vector3(porchWidth * 0.5f - 0.16f, wallBaseY + postHeight * 0.5f, postZ),
                new Vector3(0.15f, postHeight, 0.15f),
                materials.TimberDark);

            // Sloped porch overhang roof
            GameObject porchRoof = CreateBox("PorchRoof", houseRoot.transform,
                new Vector3(0f, wallBaseY + postHeight + 0.15f, porchCenterZ - 0.05f),
                new Vector3(porchWidth + 0.55f, 0.14f, porchDepth + 0.55f),
                materials.RoofShingle);
            porchRoof.transform.localRotation = Quaternion.Euler(-13f, 0f, 0f);

            // Porch front steps leading down to the dirt path
            CreateBox("PorchStep_Top", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.28f, -(bodyDepth * 0.5f + porchDepth + 0.22f)),
                new Vector3(1.55f, 0.18f, 0.45f),
                materials.TimberWarm);
            CreateBox("PorchStep_Bottom", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.48f, -(bodyDepth * 0.5f + porchDepth + 0.62f)),
                new Vector3(1.65f, 0.18f, 0.45f),
                materials.TimberWarm);

            // 7. Front wooden door + frame + handle + warm porch lantern
            float doorWidth = 1.08f;
            float doorHeight = 2.02f;
            float frontWallZ = -bodyDepth * 0.5f;

            CreateBox("DoorFrame", houseRoot.transform,
                new Vector3(0f, wallBaseY + doorHeight * 0.5f, frontWallZ - 0.03f),
                new Vector3(doorWidth + 0.20f, doorHeight + 0.14f, 0.12f),
                materials.TimberDark);
            CreateBox("FrontDoor", houseRoot.transform,
                new Vector3(0f, wallBaseY + doorHeight * 0.5f, frontWallZ - 0.06f),
                new Vector3(doorWidth, doorHeight, 0.08f),
                materials.DoorWood);
            CreateBox("DoorHandle", houseRoot.transform,
                new Vector3(0.36f, wallBaseY + 0.96f, frontWallZ - 0.13f),
                new Vector3(0.08f, 0.18f, 0.08f),
                materials.MetalDark);

            // Porch lantern mounted beside the door
            Vector3 lanternPos = new Vector3(0.84f, wallBaseY + 1.85f, frontWallZ - 0.22f);
            CreateBox("LanternBracket", houseRoot.transform,
                lanternPos + new Vector3(0f, 0.14f, 0.10f),
                new Vector3(0.06f, 0.06f, 0.24f),
                materials.MetalDark);
            CreateBox("LanternCap", houseRoot.transform,
                lanternPos + new Vector3(0f, 0.11f, 0f),
                new Vector3(0.18f, 0.06f, 0.18f),
                materials.MetalDark);
            CreateBox("LanternGlass", houseRoot.transform,
                lanternPos,
                new Vector3(0.13f, 0.18f, 0.13f),
                materials.LanternGlow);

            GameObject lanternLightObj = new GameObject("PorchLanternLight");
            lanternLightObj.transform.SetParent(houseRoot.transform, false);
            lanternLightObj.transform.localPosition = lanternPos + new Vector3(0f, -0.05f, -0.15f);
            Light lanternLight = lanternLightObj.AddComponent<Light>();
            lanternLight.type = LightType.Point;
            lanternLight.color = new Color(1.0f, 0.78f, 0.42f);
            lanternLight.intensity = 1.6f;
            lanternLight.range = 7.5f;
            lanternLight.shadows = LightShadows.None;

            // 8. Framed glowing cottage windows (front sides, left, right, back, attic)
            BuildWindow(houseRoot.transform, "Window_FrontLeft",
                new Vector3(-1.72f, wallBaseY + 1.48f, frontWallZ - 0.03f), 0f, 0.88f, 0.92f, materials);
            BuildWindow(houseRoot.transform, "Window_FrontRight",
                new Vector3(1.72f, wallBaseY + 1.48f, frontWallZ - 0.03f), 0f, 0.88f, 0.92f, materials);
            BuildWindow(houseRoot.transform, "Window_Left",
                new Vector3(-hx - 0.03f, wallBaseY + 1.48f, 0f), 90f, 1.05f, 0.96f, materials);
            BuildWindow(houseRoot.transform, "Window_Right",
                new Vector3(hx + 0.03f, wallBaseY + 1.48f, -0.3f), -90f, 1.05f, 0.96f, materials);
            BuildWindow(houseRoot.transform, "Window_Back",
                new Vector3(0f, wallBaseY + 1.48f, hz + 0.03f), 180f, 1.15f, 0.92f, materials);
            BuildWindow(houseRoot.transform, "Window_AtticFront",
                new Vector3(0f, wallBaseY + bodyHeight + 0.85f, frontWallZ - 0.03f), 0f, 0.68f, 0.68f, materials);

            // 9. Stone chimney + cap + gentle smoke particles
            Vector3 chimneyPos = new Vector3(1.55f, wallBaseY + bodyHeight + 1.05f, 0.85f);
            CreateBox("StoneChimney", houseRoot.transform,
                chimneyPos,
                new Vector3(0.82f, 2.55f, 0.82f),
                materials.Stone);
            CreateBox("ChimneyCap", houseRoot.transform,
                chimneyPos + new Vector3(0f, 1.32f, 0f),
                new Vector3(0.98f, 0.14f, 0.98f),
                materials.TimberDark);

            if (settings.includeChimneySmoke)
            {
                BuildChimneySmoke(houseRoot.transform, chimneyPos + new Vector3(0f, 1.45f, 0f), materials.SmokeParticle);
            }

            // 10. Stacked firewood beside the right wall
            BuildFirewoodStack(houseRoot.transform, new Vector3(hx + 0.48f, wallBaseY - 0.45f, 1.25f), materials);

            // 11. Optional rustic split-rail fence & stone stepping path in the clearing
            if (settings.includeFenceAndPath)
            {
                BuildYardFenceAndSteps(houseRoot.transform, terrain, settings, materials);
            }

            return houseRoot;
        }

        private static void BuildWindow(
            Transform parent,
            string name,
            Vector3 localPos,
            float rotY,
            float width,
            float height,
            ForestMaterialPalette materials)
        {
            GameObject winRoot = new GameObject(name);
            winRoot.transform.SetParent(parent, false);
            winRoot.transform.localPosition = localPos;
            winRoot.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

            // Outer frame
            CreateBox("Frame", winRoot.transform, Vector3.zero,
                new Vector3(width + 0.14f, height + 0.14f, 0.10f), materials.WindowFrame);
            // Warm glass pane
            CreateBox("Glass", winRoot.transform, new Vector3(0f, 0f, -0.02f),
                new Vector3(width - 0.04f, height - 0.04f, 0.08f), materials.WindowGlow);
            // Cross mullions
            CreateBox("MullionV", winRoot.transform, new Vector3(0f, 0f, -0.05f),
                new Vector3(0.06f, height, 0.05f), materials.WindowFrame);
            CreateBox("MullionH", winRoot.transform, new Vector3(0f, 0f, -0.05f),
                new Vector3(width, 0.06f, 0.05f), materials.WindowFrame);
            // Sill
            CreateBox("Sill", winRoot.transform, new Vector3(0f, -height * 0.5f - 0.06f, -0.08f),
                new Vector3(width + 0.26f, 0.09f, 0.22f), materials.TimberWarm);
        }

        private static void BuildFirewoodStack(Transform parent, Vector3 localPos, ForestMaterialPalette materials)
        {
            GameObject stack = new GameObject("FirewoodStack");
            stack.transform.SetParent(parent, false);
            stack.transform.localPosition = localPos;

            int[] rowCounts = { 5, 4, 3 };
            for (int r = 0; r < rowCounts.Length; r++)
            {
                int count = rowCounts[r];
                for (int i = 0; i < count; i++)
                {
                    float zOffset = (i - (count - 1) * 0.5f) * 0.22f;
                    float yOffset = 0.12f + r * 0.19f;
                    GameObject log = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    log.name = "Log_" + r + "_" + i;
                    log.transform.SetParent(stack.transform, false);
                    log.transform.localPosition = new Vector3(0f, yOffset, zOffset);
                    log.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    log.transform.localScale = new Vector3(0.18f, 0.36f, 0.18f);
                    log.GetComponent<Renderer>().sharedMaterial = (i + r) % 2 == 0 ? materials.TreeBark : materials.TimberWarm;
                }
            }
        }

        private static void BuildYardFenceAndSteps(
            Transform houseRoot,
            Terrain terrain,
            ForestTerrainSettings settings,
            ForestMaterialPalette materials)
        {
            GameObject yardRoot = new GameObject("YardDetails");
            yardRoot.transform.SetParent(houseRoot, false);

            // Stepping stones along the front path (-Z in house space)
            for (int i = 0; i < 8; i++)
            {
                float dist = 4.9f + i * 1.35f;
                float sway = Mathf.Sin(i * 0.65f) * 0.45f;
                Vector3 localCandidate = new Vector3(sway, 0f, -dist);
                Vector3 worldPos = houseRoot.TransformPoint(localCandidate);
                if (terrain != null)
                {
                    worldPos.y = terrain.SampleHeight(worldPos) + terrain.transform.position.y + 0.02f;
                }

                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stone.name = "SteppingStone_" + i;
                stone.transform.SetParent(yardRoot.transform, true);
                stone.transform.position = worldPos;
                stone.transform.rotation = Quaternion.Euler(0f, i * 33f, 0f);
                stone.transform.localScale = new Vector3(0.75f + (i % 2) * 0.15f, 0.06f, 0.58f);
                stone.GetComponent<Renderer>().sharedMaterial = materials.Stone;
            }

            // Two short rustic split-rail fence sections framing the front yard
            BuildFenceArc(yardRoot.transform, houseRoot, terrain, materials, -7.2f, -2.0f, -5.8f, 4);
            BuildFenceArc(yardRoot.transform, houseRoot, terrain, materials, 2.0f, 7.2f, -5.8f, 4);
        }

        private static void BuildFenceArc(
            Transform yardRoot,
            Transform houseRoot,
            Terrain terrain,
            ForestMaterialPalette materials,
            float startX,
            float endX,
            float localZ,
            int segments)
        {
            Vector3[] posts = new Vector3[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float x = Mathf.Lerp(startX, endX, t);
                float z = localZ + Mathf.Abs(x) * 0.18f;
                Vector3 world = houseRoot.TransformPoint(new Vector3(x, 0f, z));
                if (terrain != null)
                {
                    world.y = terrain.SampleHeight(world) + terrain.transform.position.y;
                }
                posts[i] = world;

                GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = "FencePost";
                post.transform.SetParent(yardRoot, true);
                post.transform.position = world + Vector3.up * 0.45f;
                post.transform.rotation = houseRoot.rotation;
                post.transform.localScale = new Vector3(0.14f, 1.05f, 0.14f);
                post.GetComponent<Renderer>().sharedMaterial = materials.TimberDark;
            }

            for (int i = 0; i < segments; i++)
            {
                Vector3 a = posts[i];
                Vector3 b = posts[i + 1];
                Vector3 dir = b - a;
                float len = dir.magnitude;
                Quaternion rot = Quaternion.LookRotation(dir.normalized, Vector3.up);

                for (int rail = 0; rail < 2; rail++)
                {
                    float railHeight = rail == 0 ? 0.35f : 0.72f;
                    GameObject railObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    railObj.name = "FenceRail";
                    railObj.transform.SetParent(yardRoot, true);
                    railObj.transform.position = (a + b) * 0.5f + Vector3.up * railHeight;
                    railObj.transform.rotation = rot;
                    railObj.transform.localScale = new Vector3(0.08f, 0.10f, len + 0.08f);
                    railObj.GetComponent<Renderer>().sharedMaterial = materials.TimberWarm;
                }
            }
        }

        private static void BuildChimneySmoke(Transform parent, Vector3 localPos, Material smokeMaterial)
        {
            GameObject smokeObj = new GameObject("ChimneySmoke");
            smokeObj.transform.SetParent(parent, false);
            smokeObj.transform.localPosition = localPos;
            smokeObj.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

            ParticleSystem ps = smokeObj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.2f, 6.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.65f, 1.15f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.55f);
            main.startColor = new Color(0.92f, 0.92f, 0.90f, 0.45f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 40;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 3.2f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 14f;
            shape.radius = 0.18f;

            ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0.35f);
            vel.y = new ParticleSystem.MinMaxCurve(0.25f);
            vel.z = new ParticleSystem.MinMaxCurve(0.15f);

            ParticleSystem.SizeOverLifetimeModule sizeOver = ps.sizeOverLifetime;
            sizeOver.enabled = true;
            AnimationCurve sizeCurve = new AnimationCurve(
                new Keyframe(0f, 0.6f),
                new Keyframe(0.5f, 1.45f),
                new Keyframe(1f, 2.4f));
            sizeOver.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

            ParticleSystem.ColorOverLifetimeModule colorOver = ps.colorOverLifetime;
            colorOver.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(new Color(0.95f, 0.94f, 0.92f), 0f),
                    new GradientColorKey(new Color(0.85f, 0.87f, 0.88f), 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.45f, 0.2f),
                    new GradientAlphaKey(0.25f, 0.7f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOver.color = grad;

            ParticleSystemRenderer renderer = smokeObj.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = smokeMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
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
    }
}
