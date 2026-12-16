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

            const float bodyWidth = 5.6f;
            const float bodyDepth = 4.8f;
            const float bodyHeight = 2.85f;
            const float wallThick = 0.24f;
            const float foundationHeight = 0.70f;
            const float ridgeHeight = 2.20f;
            const float doorWidth = 1.24f;
            const float doorHeight = 2.15f;

            float wallBaseY = foundationHeight;
            float hx = bodyWidth * 0.5f;
            float hz = bodyDepth * 0.5f;
            float frontWallZ = -hz;

            // 1. Stone foundation (sunk slightly into ground so it never floats)
            CreateBox("StoneFoundation", houseRoot.transform,
                new Vector3(0f, foundationHeight * 0.5f - 0.35f, 0f),
                new Vector3(bodyWidth + 0.36f, foundationHeight + 0.70f, bodyDepth + 0.36f),
                materials.Stone);

            // Warm interior wood floorboards
            CreateBox("InteriorFloor", houseRoot.transform,
                new Vector3(0f, wallBaseY + 0.02f, 0f),
                new Vector3(bodyWidth - 0.12f, 0.06f, bodyDepth - 0.12f),
                materials.FloorWood);

            // Interior ceiling rafters slab
            CreateBox("InteriorCeiling", houseRoot.transform,
                new Vector3(0f, wallBaseY + bodyHeight - 0.05f, 0f),
                new Vector3(bodyWidth - 0.10f, 0.10f, bodyDepth - 0.10f),
                materials.TimberWarm);

            // 2. Hollow walk-in walls with open front doorway
            // Back wall
            CreateBox("Wall_Back", houseRoot.transform,
                new Vector3(0f, wallBaseY + bodyHeight * 0.5f, hz - wallThick * 0.5f),
                new Vector3(bodyWidth, bodyHeight, wallThick),
                materials.WallPlaster);
            // Left wall
            CreateBox("Wall_Left", houseRoot.transform,
                new Vector3(-hx + wallThick * 0.5f, wallBaseY + bodyHeight * 0.5f, 0f),
                new Vector3(wallThick, bodyHeight, bodyDepth - wallThick * 2f),
                materials.WallPlaster);
            // Right wall
            CreateBox("Wall_Right", houseRoot.transform,
                new Vector3(hx - wallThick * 0.5f, wallBaseY + bodyHeight * 0.5f, 0f),
                new Vector3(wallThick, bodyHeight, bodyDepth - wallThick * 2f),
                materials.WallPlaster);

            // Front wall split around doorway
            float sideWallW = (bodyWidth - doorWidth) * 0.5f;
            CreateBox("Wall_FrontLeft", houseRoot.transform,
                new Vector3(-(doorWidth * 0.5f + sideWallW * 0.5f), wallBaseY + bodyHeight * 0.5f, frontWallZ + wallThick * 0.5f),
                new Vector3(sideWallW, bodyHeight, wallThick),
                materials.WallPlaster);
            CreateBox("Wall_FrontRight", houseRoot.transform,
                new Vector3(doorWidth * 0.5f + sideWallW * 0.5f, wallBaseY + bodyHeight * 0.5f, frontWallZ + wallThick * 0.5f),
                new Vector3(sideWallW, bodyHeight, wallThick),
                materials.WallPlaster);
            float headerH = bodyHeight - doorHeight;
            CreateBox("Wall_FrontDoorHeader", houseRoot.transform,
                new Vector3(0f, wallBaseY + doorHeight + headerH * 0.5f, frontWallZ + wallThick * 0.5f),
                new Vector3(doorWidth + 0.04f, headerH, wallThick),
                materials.WallPlaster);

            // 3. Corner & horizontal timber beams for half-timbered cottage charm
            float beamSize = 0.24f;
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

            // Perimeter horizontal eaves beams (hollow so they don't block the doorway)
            CreateBox("TopTrim_Front", houseRoot.transform, new Vector3(0f, wallBaseY + bodyHeight - 0.06f, -hz), new Vector3(bodyWidth + 0.22f, 0.14f, 0.22f), materials.TimberDark);
            CreateBox("TopTrim_Back", houseRoot.transform, new Vector3(0f, wallBaseY + bodyHeight - 0.06f, hz), new Vector3(bodyWidth + 0.22f, 0.14f, 0.22f), materials.TimberDark);
            CreateBox("TopTrim_Left", houseRoot.transform, new Vector3(-hx, wallBaseY + bodyHeight - 0.06f, 0f), new Vector3(0.22f, 0.14f, bodyDepth + 0.22f), materials.TimberDark);
            CreateBox("TopTrim_Right", houseRoot.transform, new Vector3(hx, wallBaseY + bodyHeight - 0.06f, 0f), new Vector3(0.22f, 0.14f, bodyDepth + 0.22f), materials.TimberDark);

            // 4. Triangular gable walls
            GameObject gableWall = new GameObject("GableWalls");
            gableWall.transform.SetParent(houseRoot.transform, false);
            gableWall.transform.localPosition = new Vector3(0f, wallBaseY + bodyHeight, 0f);
            gableWall.AddComponent<MeshFilter>().sharedMesh = gableWallMesh;
            gableWall.AddComponent<MeshRenderer>().sharedMaterial = materials.WallPlaster;
            gableWall.AddComponent<MeshCollider>().sharedMesh = gableWallMesh;

            // 5. Pitched shingled gable roof flush with gable slope
            GameObject roofObj = new GameObject("GableRoof");
            roofObj.transform.SetParent(houseRoot.transform, false);
            roofObj.transform.localPosition = new Vector3(0f, wallBaseY + bodyHeight - 0.432f, 0f);
            roofObj.AddComponent<MeshFilter>().sharedMesh = gableRoofMesh;
            roofObj.AddComponent<MeshRenderer>().sharedMaterial = materials.RoofShingle;
            roofObj.AddComponent<MeshCollider>().sharedMesh = gableRoofMesh;

            CreateBox("RoofRidgeCap", houseRoot.transform,
                new Vector3(0f, wallBaseY + bodyHeight + ridgeHeight + 0.15f, 0f),
                new Vector3(0.26f, 0.22f, bodyDepth + 1.24f),
                materials.TimberDark);

            // 6. Front wooden porch, posts, sloped awning & walkable steps
            float porchDepth = 1.75f;
            float porchWidth = 3.4f;
            float porchCenterZ = -(hz + porchDepth * 0.5f);

            CreateBox("PorchDeck", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.10f, porchCenterZ),
                new Vector3(porchWidth, 0.22f, porchDepth),
                materials.TimberWarm);
            CreateBox("PorchSupport", houseRoot.transform,
                new Vector3(0f, wallBaseY * 0.5f - 0.45f, porchCenterZ),
                new Vector3(porchWidth - 0.22f, wallBaseY + 0.5f, porchDepth - 0.22f),
                materials.Stone);

            float postZ = -(hz + porchDepth - 0.16f);
            float postHeight = 2.25f;
            CreateBox("PorchPost_L", houseRoot.transform,
                new Vector3(-porchWidth * 0.5f + 0.16f, wallBaseY + postHeight * 0.5f, postZ),
                new Vector3(0.16f, postHeight, 0.16f),
                materials.TimberDark);
            CreateBox("PorchPost_R", houseRoot.transform,
                new Vector3(porchWidth * 0.5f - 0.16f, wallBaseY + postHeight * 0.5f, postZ),
                new Vector3(0.16f, postHeight, 0.16f),
                materials.TimberDark);

            // Porch side railings
            CreateBox("PorchRail_L", houseRoot.transform,
                new Vector3(-porchWidth * 0.5f + 0.16f, wallBaseY + 0.78f, porchCenterZ),
                new Vector3(0.10f, 0.10f, porchDepth - 0.2f),
                materials.TimberWarm);
            CreateBox("PorchRail_R", houseRoot.transform,
                new Vector3(porchWidth * 0.5f - 0.16f, wallBaseY + 0.78f, porchCenterZ),
                new Vector3(0.10f, 0.10f, porchDepth - 0.2f),
                materials.TimberWarm);

            GameObject porchRoof = CreateBox("PorchRoof", houseRoot.transform,
                new Vector3(0f, wallBaseY + postHeight + 0.18f, porchCenterZ - 0.05f),
                new Vector3(porchWidth + 0.58f, 0.14f, porchDepth + 0.58f),
                materials.RoofShingle);
            porchRoof.transform.localRotation = Quaternion.Euler(-13f, 0f, 0f);

            // Smooth walkable front steps (3 gentle risers within CharacterController stepOffset)
            CreateBox("PorchStep_1", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.22f, -(hz + porchDepth + 0.22f)),
                new Vector3(1.65f, 0.16f, 0.44f),
                materials.TimberWarm);
            CreateBox("PorchStep_2", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.42f, -(hz + porchDepth + 0.62f)),
                new Vector3(1.75f, 0.16f, 0.44f),
                materials.TimberWarm);
            CreateBox("PorchStep_3", houseRoot.transform,
                new Vector3(0f, wallBaseY - 0.60f, -(hz + porchDepth + 1.00f)),
                new Vector3(1.85f, 0.16f, 0.42f),
                materials.Stone);

            // 7. Door frame & interactive swinging front door (Press E to open/close!)
            CreateBox("DoorFrame_L", houseRoot.transform, new Vector3(-doorWidth * 0.5f - 0.06f, wallBaseY + doorHeight * 0.5f, frontWallZ + 0.05f), new Vector3(0.14f, doorHeight + 0.12f, 0.30f), materials.TimberDark);
            CreateBox("DoorFrame_R", houseRoot.transform, new Vector3(doorWidth * 0.5f + 0.06f, wallBaseY + doorHeight * 0.5f, frontWallZ + 0.05f), new Vector3(0.14f, doorHeight + 0.12f, 0.30f), materials.TimberDark);
            CreateBox("DoorFrame_Top", houseRoot.transform, new Vector3(0f, wallBaseY + doorHeight + 0.06f, frontWallZ + 0.05f), new Vector3(doorWidth + 0.26f, 0.14f, 0.30f), materials.TimberDark);

            GameObject doorHinge = new GameObject("InteractiveFrontDoor");
            doorHinge.transform.SetParent(houseRoot.transform, false);
            doorHinge.transform.localPosition = new Vector3(-doorWidth * 0.5f + 0.03f, wallBaseY, frontWallZ + 0.08f);
            InteractableDoor doorScript = doorHinge.AddComponent<InteractableDoor>();
            doorScript.closedAngleY = 0f;
            doorScript.openAngleY = -104f; // swings inward cleanly into the cozy cabin

            CreateBox("DoorPanel", doorHinge.transform,
                new Vector3(doorWidth * 0.5f - 0.03f, doorHeight * 0.5f, 0f),
                new Vector3(doorWidth - 0.06f, doorHeight - 0.04f, 0.08f),
                materials.DoorWood);
            CreateBox("DoorHandle_Out", doorHinge.transform,
                new Vector3(doorWidth - 0.22f, 1.02f, -0.07f),
                new Vector3(0.08f, 0.18f, 0.08f),
                materials.MetalDark);
            CreateBox("DoorHandle_In", doorHinge.transform,
                new Vector3(doorWidth - 0.22f, 1.02f, 0.07f),
                new Vector3(0.08f, 0.18f, 0.08f),
                materials.MetalDark);

            // Warm flickering porch lantern
            Vector3 lanternPos = new Vector3(0.95f, wallBaseY + 1.92f, frontWallZ - 0.22f);
            CreateBox("LanternBracket", houseRoot.transform, lanternPos + new Vector3(0f, 0.14f, 0.12f), new Vector3(0.06f, 0.06f, 0.26f), materials.MetalDark);
            CreateBox("LanternCap", houseRoot.transform, lanternPos + new Vector3(0f, 0.11f, 0f), new Vector3(0.18f, 0.06f, 0.18f), materials.MetalDark);
            CreateBox("LanternGlass", houseRoot.transform, lanternPos, new Vector3(0.13f, 0.18f, 0.13f), materials.LanternGlow);

            GameObject lanternLightObj = new GameObject("PorchLanternLight");
            lanternLightObj.transform.SetParent(houseRoot.transform, false);
            lanternLightObj.transform.localPosition = lanternPos + new Vector3(0f, -0.06f, -0.18f);
            Light lanternLight = lanternLightObj.AddComponent<Light>();
            lanternLight.type = LightType.Point;
            lanternLight.color = new Color(1.0f, 0.78f, 0.40f);
            lanternLight.intensity = 1.9f;
            lanternLight.range = 9.0f;
            lanternLight.shadows = LightShadows.None;
            lanternLightObj.AddComponent<WarmLightFlicker>();

            // 8. Framed glowing windows with lush flower boxes
            BuildWindow(houseRoot.transform, "Window_FrontLeft", new Vector3(-1.82f, wallBaseY + 1.52f, frontWallZ - 0.03f), 0f, 0.88f, 0.94f, true, materials);
            BuildWindow(houseRoot.transform, "Window_FrontRight", new Vector3(1.82f, wallBaseY + 1.52f, frontWallZ - 0.03f), 0f, 0.88f, 0.94f, true, materials);
            BuildWindow(houseRoot.transform, "Window_Left", new Vector3(-hx - 0.03f, wallBaseY + 1.52f, 0f), 90f, 1.10f, 0.96f, true, materials);
            BuildWindow(houseRoot.transform, "Window_Right", new Vector3(hx + 0.03f, wallBaseY + 1.52f, -0.25f), -90f, 1.10f, 0.96f, true, materials);
            BuildWindow(houseRoot.transform, "Window_Back", new Vector3(-1.15f, wallBaseY + 1.52f, hz + 0.03f), 180f, 1.05f, 0.92f, false, materials);
            BuildWindow(houseRoot.transform, "Window_AtticFront", new Vector3(0f, wallBaseY + bodyHeight + 0.88f, frontWallZ - 0.03f), 0f, 0.72f, 0.72f, false, materials);

            // 9. Cozy Walk-In Interior: Fireplace Hearth, Woven Rug, Table + Candle, Chairs
            BuildCozyInterior(houseRoot.transform, wallBaseY, hz, materials);

            // 10. Stone chimney + cap + gentle drifting smoke
            Vector3 chimneyPos = new Vector3(1.45f, wallBaseY + bodyHeight + 1.10f, 1.15f);
            CreateBox("StoneChimney", houseRoot.transform, chimneyPos, new Vector3(0.88f, 2.65f, 0.88f), materials.Stone);
            CreateBox("ChimneyCap", houseRoot.transform, chimneyPos + new Vector3(0f, 1.38f, 0f), new Vector3(1.04f, 0.14f, 1.04f), materials.TimberDark);

            if (settings.includeChimneySmoke)
            {
                BuildChimneySmoke(houseRoot.transform, chimneyPos + new Vector3(0f, 1.50f, 0f), materials.SmokeParticle);
            }

            // 11. Stacked firewood beside the right wall
            BuildFirewoodStack(houseRoot.transform, new Vector3(hx + 0.50f, wallBaseY - 0.45f, 1.25f), materials);

            // 12. Draped warm string fairy lights from porch eave to a yard lantern post
            BuildStringLights(houseRoot.transform, terrain,
                new Vector3(porchWidth * 0.5f, wallBaseY + postHeight + 0.08f, postZ),
                new Vector3(7.2f, 2.5f, -5.2f),
                materials);

            // 13. Rustic split-rail fence, mailbox & stepping stones
            if (settings.includeFenceAndPath)
            {
                BuildYardFenceAndSteps(houseRoot.transform, terrain, materials);
            }

            return houseRoot;
        }

        private static void BuildCozyInterior(Transform houseRoot, float floorY, float halfDepth, ForestMaterialPalette materials)
        {
            GameObject interior = new GameObject("CozyInterior");
            interior.transform.SetParent(houseRoot, false);

            // Cozy woven rug in the center
            CreateBox("CozyRug", interior.transform, new Vector3(-0.2f, floorY + 0.06f, 0.15f), new Vector3(2.3f, 0.03f, 1.7f), materials.RugRed);

            // Stone hearth fireplace against the back-right wall (matches chimney above!)
            Vector3 hearthPos = new Vector3(1.45f, floorY, halfDepth - 0.58f);
            CreateBox("FireplaceBack", interior.transform, hearthPos + new Vector3(0f, 0.95f, 0.24f), new Vector3(1.45f, 1.90f, 0.30f), materials.Stone);
            CreateBox("FireplaceLeft", interior.transform, hearthPos + new Vector3(-0.56f, 0.65f, -0.06f), new Vector3(0.32f, 1.30f, 0.65f), materials.Stone);
            CreateBox("FireplaceRight", interior.transform, hearthPos + new Vector3(0.56f, 0.65f, -0.06f), new Vector3(0.32f, 1.30f, 0.65f), materials.Stone);
            CreateBox("FireplaceMantel", interior.transform, hearthPos + new Vector3(0f, 1.36f, -0.10f), new Vector3(1.64f, 0.14f, 0.78f), materials.TimberDark);
            CreateBox("FireplaceEmbers", interior.transform, hearthPos + new Vector3(0f, 0.16f, -0.02f), new Vector3(0.62f, 0.18f, 0.36f), materials.FireEmber);

            GameObject hearthLightObj = new GameObject("HearthLight");
            hearthLightObj.transform.SetParent(interior.transform, false);
            hearthLightObj.transform.localPosition = hearthPos + new Vector3(0f, 0.55f, -0.35f);
            Light hearthLight = hearthLightObj.AddComponent<Light>();
            hearthLight.type = LightType.Point;
            hearthLight.color = new Color(1.0f, 0.62f, 0.25f);
            hearthLight.intensity = 2.1f;
            hearthLight.range = 8.0f;
            hearthLight.shadows = LightShadows.None;
            WarmLightFlicker flicker = hearthLightObj.AddComponent<WarmLightFlicker>();
            flicker.flickerAmount = 0.28f;
            flicker.speed = 6.2f;

            // Wooden cabin table + glowing candle
            Vector3 tablePos = new Vector3(-1.35f, floorY, 0.65f);
            CreateBox("TableTop", interior.transform, tablePos + new Vector3(0f, 0.78f, 0f), new Vector3(1.25f, 0.08f, 0.85f), materials.TimberWarm);
            CreateBox("TableLeg_1", interior.transform, tablePos + new Vector3(-0.52f, 0.38f, -0.32f), new Vector3(0.09f, 0.76f, 0.09f), materials.TimberDark);
            CreateBox("TableLeg_2", interior.transform, tablePos + new Vector3(0.52f, 0.38f, -0.32f), new Vector3(0.09f, 0.76f, 0.09f), materials.TimberDark);
            CreateBox("TableLeg_3", interior.transform, tablePos + new Vector3(-0.52f, 0.38f, 0.32f), new Vector3(0.09f, 0.76f, 0.09f), materials.TimberDark);
            CreateBox("TableLeg_4", interior.transform, tablePos + new Vector3(0.52f, 0.38f, 0.32f), new Vector3(0.09f, 0.76f, 0.09f), materials.TimberDark);

            // Candle on table
            GameObject candle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            candle.name = "TableCandle";
            candle.transform.SetParent(interior.transform, false);
            candle.transform.localPosition = tablePos + new Vector3(0.12f, 0.90f, 0.05f);
            candle.transform.localScale = new Vector3(0.08f, 0.11f, 0.08f);
            candle.GetComponent<Renderer>().sharedMaterial = materials.WallPlaster;

            GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.name = "CandleFlame";
            flame.transform.SetParent(interior.transform, false);
            flame.transform.localPosition = tablePos + new Vector3(0.12f, 1.04f, 0.05f);
            flame.transform.localScale = new Vector3(0.05f, 0.09f, 0.05f);
            RemoveCollider(flame);
            flame.GetComponent<Renderer>().sharedMaterial = materials.LanternGlow;

            // Simple chair beside table
            Vector3 chairPos = tablePos + new Vector3(0f, 0f, -0.68f);
            CreateBox("ChairSeat", interior.transform, chairPos + new Vector3(0f, 0.45f, 0f), new Vector3(0.46f, 0.06f, 0.46f), materials.TimberWarm);
            CreateBox("ChairBack", interior.transform, chairPos + new Vector3(0f, 0.74f, -0.20f), new Vector3(0.46f, 0.56f, 0.06f), materials.TimberDark);
            CreateBox("ChairLeg_1", interior.transform, chairPos + new Vector3(-0.18f, 0.22f, -0.18f), new Vector3(0.06f, 0.44f, 0.06f), materials.TimberDark);
            CreateBox("ChairLeg_2", interior.transform, chairPos + new Vector3(0.18f, 0.22f, -0.18f), new Vector3(0.06f, 0.44f, 0.06f), materials.TimberDark);
            CreateBox("ChairLeg_3", interior.transform, chairPos + new Vector3(-0.18f, 0.22f, 0.18f), new Vector3(0.06f, 0.44f, 0.06f), materials.TimberDark);
            CreateBox("ChairLeg_4", interior.transform, chairPos + new Vector3(0.18f, 0.22f, 0.18f), new Vector3(0.06f, 0.44f, 0.06f), materials.TimberDark);
        }

        private static void BuildWindow(
            Transform parent,
            string name,
            Vector3 localPos,
            float rotY,
            float width,
            float height,
            bool addFlowerBox,
            ForestMaterialPalette materials)
        {
            GameObject winRoot = new GameObject(name);
            winRoot.transform.SetParent(parent, false);
            winRoot.transform.localPosition = localPos;
            winRoot.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

            CreateBox("Frame", winRoot.transform, Vector3.zero, new Vector3(width + 0.14f, height + 0.14f, 0.10f), materials.WindowFrame);
            CreateBox("Glass", winRoot.transform, new Vector3(0f, 0f, -0.02f), new Vector3(width - 0.04f, height - 0.04f, 0.08f), materials.WindowGlow);
            CreateBox("MullionV", winRoot.transform, new Vector3(0f, 0f, -0.05f), new Vector3(0.06f, height, 0.05f), materials.WindowFrame);
            CreateBox("MullionH", winRoot.transform, new Vector3(0f, 0f, -0.05f), new Vector3(width, 0.06f, 0.05f), materials.WindowFrame);
            CreateBox("Sill", winRoot.transform, new Vector3(0f, -height * 0.5f - 0.06f, -0.08f), new Vector3(width + 0.26f, 0.09f, 0.22f), materials.TimberWarm);

            if (addFlowerBox)
            {
                Vector3 boxCenter = new Vector3(0f, -height * 0.5f - 0.18f, -0.18f);
                CreateBox("FlowerBox", winRoot.transform, boxCenter, new Vector3(width + 0.08f, 0.18f, 0.24f), materials.TimberDark);

                Material[] petals = { materials.FlowerYellow, materials.FlowerPink, materials.FlowerWhite };
                for (int i = 0; i < 4; i++)
                {
                    float fx = Mathf.Lerp(-width * 0.34f, width * 0.34f, i / 3f);
                    GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    foliage.name = "BoxLeaf_" + i;
                    foliage.transform.SetParent(winRoot.transform, false);
                    foliage.transform.localPosition = boxCenter + new Vector3(fx, 0.11f, -0.01f);
                    foliage.transform.localScale = new Vector3(0.22f, 0.16f, 0.20f);
                    RemoveCollider(foliage);
                    foliage.GetComponent<Renderer>().sharedMaterial = materials.BushGreen;

                    GameObject bloom = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bloom.name = "BoxFlower_" + i;
                    bloom.transform.SetParent(winRoot.transform, false);
                    bloom.transform.localPosition = boxCenter + new Vector3(fx, 0.18f, -0.04f);
                    bloom.transform.localScale = Vector3.one * 0.10f;
                    RemoveCollider(bloom);
                    bloom.GetComponent<Renderer>().sharedMaterial = petals[i % petals.Length];
                }
            }
        }

        private static void BuildStringLights(
            Transform houseRoot,
            Terrain terrain,
            Vector3 localStart,
            Vector3 localEndXZ,
            ForestMaterialPalette materials)
        {
            GameObject stringRoot = new GameObject("PorchStringLights");
            stringRoot.transform.SetParent(houseRoot, false);

            Vector3 worldEndBase = houseRoot.TransformPoint(new Vector3(localEndXZ.x, 0f, localEndXZ.z));
            if (terrain != null)
            {
                worldEndBase.y = terrain.SampleHeight(worldEndBase) + terrain.transform.position.y;
            }
            Vector3 localEndGround = houseRoot.InverseTransformPoint(worldEndBase);
            Vector3 localEndTop = localEndGround + Vector3.up * 2.55f;

            // Wooden yard pole holding the outer end of the fairy lights
            CreateBox("StringLightPost", stringRoot.transform,
                localEndGround + Vector3.up * 1.25f,
                new Vector3(0.14f, 2.75f, 0.14f),
                materials.TimberDark);

            int bulbCount = 8;
            for (int i = 0; i <= bulbCount; i++)
            {
                float t = i / (float)bulbCount;
                Vector3 p = Vector3.Lerp(localStart, localEndTop, t);
                p.y -= Mathf.Sin(t * Mathf.PI) * 0.58f; // cozy natural catenary sag

                if (i > 0 && i < bulbCount)
                {
                    GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bulb.name = "FairyBulb_" + i;
                    bulb.transform.SetParent(stringRoot.transform, false);
                    bulb.transform.localPosition = p;
                    bulb.transform.localScale = Vector3.one * 0.11f;
                    RemoveCollider(bulb);
                    bulb.GetComponent<Renderer>().sharedMaterial = materials.LanternGlow;
                }

                if (i < bulbCount)
                {
                    float tNext = (i + 1) / (float)bulbCount;
                    Vector3 pNext = Vector3.Lerp(localStart, localEndTop, tNext);
                    pNext.y -= Mathf.Sin(tNext * Mathf.PI) * 0.58f;
                    Vector3 diff = pNext - p;
                    GameObject cord = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    cord.name = "CordSeg_" + i;
                    cord.transform.SetParent(stringRoot.transform, false);
                    cord.transform.localPosition = (p + pNext) * 0.5f;
                    cord.transform.localRotation = Quaternion.FromToRotation(Vector3.up, diff.normalized);
                    cord.transform.localScale = new Vector3(0.018f, diff.magnitude * 0.5f, 0.018f);
                    RemoveCollider(cord);
                    cord.GetComponent<Renderer>().sharedMaterial = materials.MetalDark;
                }
            }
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
            ForestMaterialPalette materials)
        {
            GameObject yardRoot = new GameObject("YardDetails");
            yardRoot.transform.SetParent(houseRoot, false);

            // Stepping stones along the front path (-Z in house space)
            for (int i = 0; i < 9; i++)
            {
                float dist = 5.3f + i * 1.35f;
                float sway = Mathf.Sin(i * 0.65f) * 0.45f;
                Vector3 worldPos = houseRoot.TransformPoint(new Vector3(sway, 0f, -dist));
                if (terrain != null)
                {
                    worldPos.y = terrain.SampleHeight(worldPos) + terrain.transform.position.y + 0.02f;
                }

                GameObject stone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stone.name = "SteppingStone_" + i;
                stone.transform.SetParent(yardRoot.transform, true);
                stone.transform.position = worldPos;
                stone.transform.rotation = Quaternion.Euler(0f, i * 33f, 0f);
                stone.transform.localScale = new Vector3(0.78f + (i % 2) * 0.15f, 0.06f, 0.60f);
                stone.GetComponent<Renderer>().sharedMaterial = materials.Stone;
            }

            // Rustic split-rail fence sections framing the front yard
            BuildFenceArc(yardRoot.transform, houseRoot, terrain, materials, -7.6f, -2.2f, -6.2f, 4);
            BuildFenceArc(yardRoot.transform, houseRoot, terrain, materials, 2.2f, 7.6f, -6.2f, 4);

            // Cute wooden mailbox beside the front path gate
            Vector3 mbWorld = houseRoot.TransformPoint(new Vector3(-2.3f, 0f, -7.1f));
            if (terrain != null)
            {
                mbWorld.y = terrain.SampleHeight(mbWorld) + terrain.transform.position.y;
            }
            GameObject mailbox = new GameObject("CozyMailbox");
            mailbox.transform.SetParent(yardRoot.transform, true);
            mailbox.transform.position = mbWorld;
            mailbox.transform.rotation = houseRoot.rotation * Quaternion.Euler(0f, -15f, 0f);
            CreateBox("MailboxPost", mailbox.transform, new Vector3(0f, 0.55f, 0f), new Vector3(0.11f, 1.15f, 0.11f), materials.TimberDark);
            CreateBox("MailboxBody", mailbox.transform, new Vector3(0f, 1.18f, 0f), new Vector3(0.30f, 0.28f, 0.52f), materials.RoofShingle);
            CreateBox("MailboxFlag", mailbox.transform, new Vector3(0.18f, 1.24f, 0.08f), new Vector3(0.04f, 0.22f, 0.06f), materials.FlowerYellow);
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
                float z = localZ + Mathf.Abs(x) * 0.16f;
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
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.4f, 6.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.65f, 1.15f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.36f, 0.56f);
            main.startColor = new Color(0.92f, 0.92f, 0.90f, 0.45f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 42;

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

        private static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col == null) return;
            if (Application.isPlaying) Object.Destroy(col);
            else Object.DestroyImmediate(col);
        }
    }
}
