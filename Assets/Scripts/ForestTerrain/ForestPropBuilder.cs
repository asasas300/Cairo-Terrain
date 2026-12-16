using System.Collections.Generic;
using UnityEngine;

namespace CairoTerrain
{
    public static class ForestPropBuilder
    {
        public static void PopulateForest(
            Transform parent,
            Terrain terrain,
            ForestTerrainSettings settings,
            ForestMaterialPalette materials,
            System.Func<float, float, float> getDistanceToPath,
            Mesh pineConeMesh,
            Mesh[] rockMeshes,
            Mesh grassTuftMesh)
        {
            System.Random rng = new System.Random(settings.seed + 101);
            Vector3 terrainPos = terrain.transform.position;
            float size = settings.terrainSize;
            float half = size * 0.5f;
            float margin = 4.5f;

            GameObject pinesRoot = new GameObject("PineTrees");
            pinesRoot.transform.SetParent(parent, false);

            GameObject broadleafRoot = new GameObject("BroadleafTrees");
            broadleafRoot.transform.SetParent(parent, false);

            GameObject rocksRoot = new GameObject("ForestRocks");
            rocksRoot.transform.SetParent(parent, false);

            GameObject bushesRoot = new GameObject("ForestBushes");
            bushesRoot.transform.SetParent(parent, false);

            GameObject grassRoot = new GameObject("MeadowTufts");
            grassRoot.transform.SetParent(parent, false);

            List<Vector2> placedTrees = new List<Vector2>();
            Material[] pineFoliageMats = { materials.PineNeedleDark, materials.PineNeedleMid, materials.PineNeedleLight };

            // 1. Pine trees surrounding the clearing
            int pineAttempts = settings.pineTreeCount * 8;
            int placedPines = 0;
            for (int a = 0; a < pineAttempts && placedPines < settings.pineTreeCount; a++)
            {
                float lx = Range(rng, -half + margin, half - margin);
                float lz = Range(rng, -half + margin, half - margin);

                if (!CanPlaceTree(lx, lz, settings, getDistanceToPath, placedTrees))
                {
                    continue;
                }

                float wx = terrainPos.x + half + lx;
                float wz = terrainPos.z + half + lz;
                float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrainPos.y;

                float scale = Range(rng, 0.85f, 1.55f);
                Material foliage = pineFoliageMats[rng.Next(pineFoliageMats.Length)];
                CreatePineTree(pinesRoot.transform, "Pine_" + placedPines,
                    new Vector3(wx, wy - 0.15f, wz), scale, rng, pineConeMesh, materials.TreeBark, foliage);

                placedTrees.Add(new Vector2(lx, lz));
                placedPines++;
            }

            // 2. Broadleaf / birch-accent trees mixed into the forest edge
            int broadleafAttempts = settings.broadleafTreeCount * 8;
            int placedBroadleaf = 0;
            for (int a = 0; a < broadleafAttempts && placedBroadleaf < settings.broadleafTreeCount; a++)
            {
                float lx = Range(rng, -half + margin, half - margin);
                float lz = Range(rng, -half + margin, half - margin);

                if (!CanPlaceTree(lx, lz, settings, getDistanceToPath, placedTrees))
                {
                    continue;
                }

                float wx = terrainPos.x + half + lx;
                float wz = terrainPos.z + half + lz;
                float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrainPos.y;

                float scale = Range(rng, 0.85f, 1.35f);
                bool birch = rng.NextDouble() < 0.45;
                Material bark = birch ? materials.BirchBark : materials.TreeBark;
                Material leaves = rng.NextDouble() < 0.28 ? materials.BroadleafWarm : materials.BroadleafGreen;

                CreateBroadleafTree(broadleafRoot.transform, "Broadleaf_" + placedBroadleaf,
                    new Vector3(wx, wy - 0.15f, wz), scale, rng, bark, leaves);

                placedTrees.Add(new Vector2(lx, lz));
                placedBroadleaf++;
            }

            // 3. Mossy rocks & boulders along hillsides and forest edges
            int rockPlaced = 0;
            for (int a = 0; a < settings.rockCount * 5 && rockPlaced < settings.rockCount; a++)
            {
                float lx = Range(rng, -half + margin, half - margin);
                float lz = Range(rng, -half + margin, half - margin);
                float distCenter = Mathf.Sqrt(lx * lx + lz * lz);

                if (distCenter < 7.5f || getDistanceToPath(lx, lz) < 2.4f)
                {
                    continue;
                }

                float wx = terrainPos.x + half + lx;
                float wz = terrainPos.z + half + lz;
                float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrainPos.y;

                GameObject rock = new GameObject("Rock_" + rockPlaced);
                rock.transform.SetParent(rocksRoot.transform, false);
                rock.transform.position = new Vector3(wx, wy - 0.12f, wz);
                rock.transform.rotation = Quaternion.Euler(Range(rng, -15f, 15f), Range(rng, 0f, 360f), Range(rng, -15f, 15f));
                float sx = Range(rng, 0.55f, 1.85f);
                float sy = Range(rng, 0.40f, 1.20f);
                float sz = Range(rng, 0.55f, 1.75f);
                rock.transform.localScale = new Vector3(sx, sy, sz);

                Mesh chosenMesh = rockMeshes[rng.Next(rockMeshes.Length)];
                rock.AddComponent<MeshFilter>().sharedMesh = chosenMesh;
                rock.AddComponent<MeshRenderer>().sharedMaterial = rng.NextDouble() < 0.6 ? materials.RockMossy : materials.RockGrey;
                rock.AddComponent<MeshCollider>().sharedMesh = chosenMesh;
                rockPlaced++;
            }

            // 4. Bushes & shrubs around the clearing perimeter and tree bases
            int bushPlaced = 0;
            for (int a = 0; a < settings.bushCount * 5 && bushPlaced < settings.bushCount; a++)
            {
                float lx = Range(rng, -half + margin, half - margin);
                float lz = Range(rng, -half + margin, half - margin);
                float distCenter = Mathf.Sqrt(lx * lx + lz * lz);

                if (distCenter < 6.8f || getDistanceToPath(lx, lz) < 2.2f)
                {
                    continue;
                }

                float wx = terrainPos.x + half + lx;
                float wz = terrainPos.z + half + lz;
                float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrainPos.y;

                CreateBush(bushesRoot.transform, "Bush_" + bushPlaced,
                    new Vector3(wx, wy, wz), Range(rng, 0.65f, 1.35f), rng, materials.BushGreen);
                bushPlaced++;
            }

            // 5. Meadow grass & wildflower tufts mostly in the clearing and sunny glades
            int tuftPlaced = 0;
            for (int a = 0; a < settings.grassTuftCount * 4 && tuftPlaced < settings.grassTuftCount; a++)
            {
                float radius = rng.NextDouble() < 0.65
                    ? Range(rng, 5.2f, settings.clearingRadius + 10f)
                    : Range(rng, settings.clearingRadius + 8f, half - margin);
                float angle = Range(rng, 0f, Mathf.PI * 2f);
                float lx = Mathf.Cos(angle) * radius;
                float lz = Mathf.Sin(angle) * radius;

                if (getDistanceToPath(lx, lz) < 1.9f)
                {
                    continue;
                }

                float wx = terrainPos.x + half + lx;
                float wz = terrainPos.z + half + lz;
                float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz)) + terrainPos.y;

                GameObject tuft = new GameObject("GrassTuft_" + tuftPlaced);
                tuft.transform.SetParent(grassRoot.transform, false);
                tuft.transform.position = new Vector3(wx, wy - 0.03f, wz);
                tuft.transform.rotation = Quaternion.Euler(0f, Range(rng, 0f, 360f), 0f);
                float s = Range(rng, 0.75f, 1.45f);
                tuft.transform.localScale = new Vector3(s, s * Range(rng, 0.8f, 1.3f), s);

                tuft.AddComponent<MeshFilter>().sharedMesh = grassTuftMesh;
                MeshRenderer mr = tuft.AddComponent<MeshRenderer>();
                mr.sharedMaterial = materials.GrassBlade;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                // Occasional tiny meadow wildflower bud
                if (radius < settings.clearingRadius + 6f && rng.NextDouble() < 0.24)
                {
                    GameObject flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    flower.name = "Flower";
                    flower.transform.SetParent(tuft.transform, false);
                    flower.transform.localPosition = new Vector3(0f, 0.48f, 0f);
                    flower.transform.localScale = Vector3.one * 0.14f;
                    RemoveCollider(flower);
                    MeshRenderer fmr = flower.GetComponent<MeshRenderer>();
                    fmr.sharedMaterial = rng.NextDouble() < 0.55 ? materials.FlowerYellow : materials.FlowerWhite;
                    fmr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }

                tuftPlaced++;
            }

            // 6. One charming chopped tree stump near the house yard
            Vector3 stumpLocal = new Vector3(-5.8f, 0f, 3.2f);
            Vector3 stumpWorld = new Vector3(terrainPos.x + half + stumpLocal.x, 0f, terrainPos.z + half + stumpLocal.z);
            stumpWorld.y = terrain.SampleHeight(stumpWorld) + terrainPos.y;
            GameObject stump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stump.name = "YardTreeStump";
            stump.transform.SetParent(parent, false);
            stump.transform.position = stumpWorld + Vector3.up * 0.28f;
            stump.transform.localScale = new Vector3(0.72f, 0.38f, 0.72f);
            stump.GetComponent<Renderer>().sharedMaterial = materials.TreeBark;
        }

        private static bool CanPlaceTree(
            float lx,
            float lz,
            ForestTerrainSettings settings,
            System.Func<float, float, float> getDistanceToPath,
            List<Vector2> placedTrees)
        {
            float distFromHouse = Mathf.Sqrt(lx * lx + lz * lz);
            if (distFromHouse < settings.clearingRadius - 1.2f)
            {
                return false;
            }

            // Keep the winding dirt path clear of tree trunks
            if (getDistanceToPath(lx, lz) < 3.6f)
            {
                return false;
            }

            float minDistSq = settings.minTreeSpacing * settings.minTreeSpacing;
            for (int i = 0; i < placedTrees.Count; i++)
            {
                float dx = placedTrees[i].x - lx;
                float dz = placedTrees[i].y - lz;
                if (dx * dx + dz * dz < minDistSq)
                {
                    return false;
                }
            }

            return true;
        }

        private static void CreatePineTree(
            Transform parent,
            string name,
            Vector3 pos,
            float scale,
            System.Random rng,
            Mesh coneMesh,
            Material barkMat,
            Material foliageMat)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;
            tree.transform.rotation = Quaternion.Euler(Range(rng, -3.5f, 3.5f), Range(rng, 0f, 360f), Range(rng, -3.5f, 3.5f));
            tree.transform.localScale = Vector3.one * scale;

            // Trunk
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1.35f, 0f);
            trunk.transform.localScale = new Vector3(0.42f, 1.45f, 0.42f);
            trunk.GetComponent<Renderer>().sharedMaterial = barkMat;

            // 3 stacked stylized pine cone tiers
            float[] tierY = { 1.55f, 3.05f, 4.35f };
            float[] tierRadius = { 2.05f, 1.55f, 1.05f };
            float[] tierHeight = { 2.45f, 2.25f, 2.05f };

            for (int i = 0; i < 3; i++)
            {
                GameObject tier = new GameObject("PineTier_" + i);
                tier.transform.SetParent(tree.transform, false);
                tier.transform.localPosition = new Vector3(0f, tierY[i], 0f);
                tier.transform.localRotation = Quaternion.Euler(0f, i * 28f, 0f);
                tier.transform.localScale = new Vector3(tierRadius[i], tierHeight[i], tierRadius[i]);
                tier.AddComponent<MeshFilter>().sharedMesh = coneMesh;
                tier.AddComponent<MeshRenderer>().sharedMaterial = foliageMat;
            }
        }

        private static void CreateBroadleafTree(
            Transform parent,
            string name,
            Vector3 pos,
            float scale,
            System.Random rng,
            Material barkMat,
            Material leafMat)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;
            tree.transform.rotation = Quaternion.Euler(Range(rng, -4f, 4f), Range(rng, 0f, 360f), Range(rng, -4f, 4f));
            tree.transform.localScale = Vector3.one * scale;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            trunk.transform.localScale = new Vector3(0.36f, 1.75f, 0.36f);
            trunk.GetComponent<Renderer>().sharedMaterial = barkMat;

            // Multi-lobe crown
            Vector3[] crownOffsets =
            {
                new Vector3(0f, 3.85f, 0f),
                new Vector3(0.75f, 3.35f, 0.45f),
                new Vector3(-0.70f, 3.45f, -0.35f),
                new Vector3(0.15f, 3.50f, -0.75f)
            };
            float[] crownScales = { 2.35f, 1.65f, 1.55f, 1.45f };

            for (int i = 0; i < crownOffsets.Length; i++)
            {
                GameObject lobe = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                lobe.name = "Crown_" + i;
                lobe.transform.SetParent(tree.transform, false);
                lobe.transform.localPosition = crownOffsets[i];
                lobe.transform.localScale = new Vector3(crownScales[i], crownScales[i] * 0.84f, crownScales[i]);
                RemoveCollider(lobe);
                lobe.GetComponent<Renderer>().sharedMaterial = leafMat;
            }
        }

        private static void CreateBush(
            Transform parent,
            string name,
            Vector3 pos,
            float scale,
            System.Random rng,
            Material bushMat)
        {
            GameObject bush = new GameObject(name);
            bush.transform.SetParent(parent, false);
            bush.transform.position = pos;
            bush.transform.rotation = Quaternion.Euler(0f, Range(rng, 0f, 360f), 0f);
            bush.transform.localScale = Vector3.one * scale;

            Vector3[] offsets =
            {
                new Vector3(0f, 0.32f, 0f),
                new Vector3(0.35f, 0.24f, 0.18f),
                new Vector3(-0.30f, 0.22f, -0.20f)
            };
            float[] radii = { 0.85f, 0.62f, 0.58f };

            for (int i = 0; i < offsets.Length; i++)
            {
                GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                puff.name = "BushLobe_" + i;
                puff.transform.SetParent(bush.transform, false);
                puff.transform.localPosition = offsets[i];
                puff.transform.localScale = new Vector3(radii[i], radii[i] * 0.72f, radii[i]);
                RemoveCollider(puff);
                puff.GetComponent<Renderer>().sharedMaterial = bushMat;
            }
        }

        private static float Range(System.Random rng, float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }

        private static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col == null)
            {
                return;
            }
            if (Application.isPlaying)
            {
                Object.Destroy(col);
            }
            else
            {
                Object.DestroyImmediate(col);
            }
        }
    }
}
