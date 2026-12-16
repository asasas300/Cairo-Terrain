using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CairoTerrain.EditorTools
{
    [InitializeOnLoad]
    public static class ForestTerrainBootstrap
    {
        private const string SessionKey = "CairoTerrain_AutoBootstrapV2_Completed";

        static ForestTerrainBootstrap()
        {
            EditorApplication.delayCall += TryInitialOrUpgradeSceneCreation;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.delayCall += TryInitialOrUpgradeSceneCreation;
            }
        }

        private static void TryInitialOrUpgradeSceneCreation()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            if (SessionState.GetBool(SessionKey, false))
            {
                return;
            }

            bool sceneExists = File.Exists(ForestTerrainEditorTools.GetFullPath(ForestTerrainEditorTools.ScenePath));
            bool v2AssetsExist = File.Exists(ForestTerrainEditorTools.GetFullPath(ForestTerrainEditorTools.V2MarkerPath));

            if (sceneExists && v2AssetsExist)
            {
                SessionState.SetBool(SessionKey, true);
                return;
            }

            Scene activeScene = SceneManager.GetActiveScene();
            bool isEmptyUntitled = string.IsNullOrEmpty(activeScene.path) && activeScene.rootCount <= 2;
            bool isForestScene = activeScene.path == ForestTerrainEditorTools.ScenePath;
            bool canAutoBuild = !activeScene.isDirty || isEmptyUntitled || isForestScene;

            if (canAutoBuild)
            {
                SessionState.SetBool(SessionKey, true);
                ForestTerrainEditorTools.GenerateForestHouseScene(true);
            }
            else
            {
                SessionState.SetBool(SessionKey, true);
                Debug.Log("[Forest Terrain] Upgraded assets ready! Use 'Tools > Forest Terrain > Generate Forest House Scene' to rebuild with pond, campfire, wishing well, walk-in house, and dynamic sky.");
            }
        }
    }

    public static class ForestTerrainEditorTools
    {
        public const string ScenePath = "Assets/Scenes/ForestHouse.unity";
        private const string GeneratedRoot = "Assets/Generated/ForestTerrain";
        private const string TexturesDir = GeneratedRoot + "/Textures";
        private const string LayersDir = GeneratedRoot + "/Layers";
        private const string MeshesDir = GeneratedRoot + "/Meshes";
        private const string MaterialsDir = GeneratedRoot + "/Materials";
        private const string TerrainDataPath = GeneratedRoot + "/ForestTerrainData.asset";
        public const string V2MarkerPath = MaterialsDir + "/Mat_ForestWater.mat";

        public static string GetFullPath(string assetPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, assetPath);
        }

        [MenuItem("Tools/Forest Terrain/Generate Forest House Scene", priority = 10)]
        public static void GenerateForestHouseSceneMenu()
        {
            GenerateForestHouseScene(false);
        }

        public static void GenerateForestHouseScene(bool skipSavePrompt = false)
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.isDirty && !skipSavePrompt)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    return;
                }
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            GameObject controllerObj = new GameObject("ForestFieldGenerator");
            ForestFieldGenerator generator = controllerObj.AddComponent<ForestFieldGenerator>();

            BuildAndPersist(generator);
            AddOrReplacePlayer(generator);
            generator.FrameMainCamera();

            EnsureFolder("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            FocusSceneViewOnHouse(generator);
            Selection.activeGameObject = controllerObj;
            Debug.Log("[Forest Terrain] Generated upgraded ForestHouse scene at " + ScenePath);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i].path == scenePath)
                {
                    return;
                }
            }

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[existing.Length + 1];
            updated[0] = new EditorBuildSettingsScene(scenePath, true);
            for (int i = 0; i < existing.Length; i++)
            {
                updated[i + 1] = existing[i];
            }
            EditorBuildSettings.scenes = updated;
        }

        [MenuItem("Tools/Forest Terrain/Rebuild In Current Scene", priority = 20)]
        public static void RebuildInCurrentScene()
        {
            ForestFieldGenerator generator = Object.FindObjectOfType<ForestFieldGenerator>();
            if (generator == null)
            {
                GameObject controllerObj = new GameObject("ForestFieldGenerator");
                generator = controllerObj.AddComponent<ForestFieldGenerator>();
            }

            BuildAndPersist(generator);
            AddOrReplacePlayer(generator);
            generator.FrameMainCamera();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            FocusSceneViewOnHouse(generator);
            Selection.activeGameObject = generator.gameObject;
        }

        [MenuItem("Tools/Forest Terrain/Add Player Character To Scene", priority = 25)]
        public static void AddPlayerCharacterMenu()
        {
            ForestFieldGenerator generator = Object.FindObjectOfType<ForestFieldGenerator>();
            ForestCharacterController player;

            if (generator != null)
            {
                player = AddOrReplacePlayer(generator);
            }
            else
            {
                ForestCharacterController existing = Object.FindObjectOfType<ForestCharacterController>();
                if (existing != null)
                {
                    Undo.DestroyObjectImmediate(existing.gameObject);
                }

                Vector3 pos = Vector3.zero;
                if (Terrain.activeTerrain != null)
                {
                    pos.y = Terrain.activeTerrain.SampleHeight(pos) + Terrain.activeTerrain.transform.position.y + 0.08f;
                }
                Camera cam = Camera.main != null ? Camera.main : Object.FindObjectOfType<Camera>();
                player = ForestPlayerBuilder.CreatePlayer(pos, 0f, cam);
                PersistPlayerMaterials(player.gameObject);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Selection.activeGameObject = player.gameObject;
        }

        public static ForestCharacterController AddOrReplacePlayer(ForestFieldGenerator generator)
        {
            ForestCharacterController existing = Object.FindObjectOfType<ForestCharacterController>();
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            ForestCharacterController player = generator.SpawnPlayerOnPath();
            PersistPlayerMaterials(player.gameObject);
            return player;
        }

        private static void PersistPlayerMaterials(GameObject playerRoot)
        {
            EnsureFolder("Assets/Generated");
            EnsureFolder(GeneratedRoot);
            EnsureFolder(MaterialsDir);

            Renderer[] renderers = playerRoot.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material mat = renderers[i].sharedMaterial;
                if (mat == null || AssetDatabase.Contains(mat))
                {
                    continue;
                }

                string matPath = MaterialsDir + "/" + mat.name + ".mat";
                Material existingMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (existingMat != null)
                {
                    renderers[i].sharedMaterial = existingMat;
                }
                else
                {
                    AssetDatabase.CreateAsset(mat, matPath);
                }
            }
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Forest Terrain/Randomize Seed And Rebuild", priority = 30)]
        public static void RandomizeSeedAndRebuild()
        {
            ForestFieldGenerator generator = Object.FindObjectOfType<ForestFieldGenerator>();
            if (generator == null)
            {
                RebuildInCurrentScene();
                return;
            }

            Undo.RecordObject(generator, "Randomize Forest Terrain Seed");
            generator.settings.seed = Random.Range(1, 99999);
            BuildAndPersist(generator);
            AddOrReplacePlayer(generator);
            generator.FrameMainCamera();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        public static void BuildAndPersist(ForestFieldGenerator generator)
        {
            EnsureFolder("Assets/Generated");
            EnsureFolder(GeneratedRoot);
            EnsureFolder(TexturesDir);
            EnsureFolder(LayersDir);
            EnsureFolder(MeshesDir);
            EnsureFolder(MaterialsDir);

            TerrainData existingTerrainData = AssetDatabase.LoadAssetAtPath<TerrainData>(TerrainDataPath);
            generator.persistentTerrainData = existingTerrainData;
            generator.persistentTerrainLayers = null;

            generator.Generate(null, (terrainData, layers, meshes, palette) =>
            {
                // 1. Persist TerrainLayer diffuse & normal textures and .terrainlayer assets
                for (int i = 0; i < layers.Length; i++)
                {
                    TerrainLayer layer = layers[i];
                    if (layer.diffuseTexture != null)
                    {
                        layer.diffuseTexture = SaveTextureAsset(layer.diffuseTexture, TexturesDir + "/" + layer.diffuseTexture.name + ".png", true, false);
                    }
                    if (layer.normalMapTexture != null)
                    {
                        layer.normalMapTexture = SaveTextureAsset(layer.normalMapTexture, TexturesDir + "/" + layer.normalMapTexture.name + ".png", true, true);
                    }

                    string layerPath = LayersDir + "/" + layer.name + ".terrainlayer";
                    TerrainLayer existingLayer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(layerPath);
                    if (existingLayer != null)
                    {
                        existingLayer.diffuseTexture = layer.diffuseTexture;
                        existingLayer.normalMapTexture = layer.normalMapTexture;
                        existingLayer.normalScale = layer.normalScale;
                        existingLayer.tileSize = layer.tileSize;
                        existingLayer.smoothness = layer.smoothness;
                        existingLayer.metallic = layer.metallic;
                        EditorUtility.SetDirty(existingLayer);
                        layers[i] = existingLayer;
                    }
                    else
                    {
                        AssetDatabase.CreateAsset(layer, layerPath);
                    }
                }

                terrainData.terrainLayers = layers;
                generator.persistentTerrainLayers = layers;

                // 2. Persist TerrainData asset
                if (!AssetDatabase.Contains(terrainData))
                {
                    AssetDatabase.CreateAsset(terrainData, TerrainDataPath);
                }
                else
                {
                    EditorUtility.SetDirty(terrainData);
                }
                generator.persistentTerrainData = terrainData;

                // 3. Persist procedural meshes
                for (int i = 0; i < meshes.Length; i++)
                {
                    Mesh mesh = meshes[i];
                    string meshPath = MeshesDir + "/" + mesh.name + ".asset";
                    if (AssetDatabase.LoadAssetAtPath<Mesh>(meshPath) != null)
                    {
                        AssetDatabase.DeleteAsset(meshPath);
                    }
                    AssetDatabase.CreateAsset(mesh, meshPath);
                }

                // 4. Persist PBR material textures (albedo + normal maps) and re-bind to materials
                Dictionary<Texture2D, Texture2D> savedTexMap = new Dictionary<Texture2D, Texture2D>();
                for (int i = 0; i < palette.GeneratedAlbedoTextures.Count; i++)
                {
                    Texture2D src = palette.GeneratedAlbedoTextures[i];
                    if (src != null)
                    {
                        savedTexMap[src] = SaveTextureAsset(src, TexturesDir + "/" + src.name + ".png", true, false);
                    }
                }
                for (int i = 0; i < palette.GeneratedNormalTextures.Count; i++)
                {
                    Texture2D src = palette.GeneratedNormalTextures[i];
                    if (src != null)
                    {
                        savedTexMap[src] = SaveTextureAsset(src, TexturesDir + "/" + src.name + ".png", true, true);
                    }
                }

                if (palette.SmokeParticle != null && palette.SmokeParticle.mainTexture is Texture2D smokeTex)
                {
                    palette.SmokeParticle.mainTexture = SaveTextureAsset(smokeTex, TexturesDir + "/SoftSmokePuff.png", false, false);
                }

                Material[] mats = palette.GetAllMaterials();
                for (int i = 0; i < mats.Length; i++)
                {
                    Material mat = mats[i];
                    if (mat == null) continue;

                    if (mat.HasProperty("_MainTex") && mat.mainTexture is Texture2D alb && savedTexMap.TryGetValue(alb, out Texture2D savedAlb))
                    {
                        mat.mainTexture = savedAlb;
                    }
                    if (mat.HasProperty("_BumpMap") && mat.GetTexture("_BumpMap") is Texture2D nrm && savedTexMap.TryGetValue(nrm, out Texture2D savedNrm))
                    {
                        mat.SetTexture("_BumpMap", savedNrm);
                    }

                    string matPath = MaterialsDir + "/" + mat.name + ".mat";
                    if (AssetDatabase.LoadAssetAtPath<Material>(matPath) != null)
                    {
                        AssetDatabase.DeleteAsset(matPath);
                    }
                    AssetDatabase.CreateAsset(mat, matPath);
                }

                AssetDatabase.SaveAssets();
            });

            EditorUtility.SetDirty(generator);
            AssetDatabase.SaveAssets();
        }

        private static Texture2D SaveTextureAsset(Texture2D source, string assetPath, bool repeatWrap, bool isNormalMap)
        {
            byte[] png = source.EncodeToPNG();
            File.WriteAllBytes(GetFullPath(assetPath), png);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = isNormalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
                importer.wrapMode = repeatWrap ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                importer.alphaIsTransparency = !repeatWrap && !isNormalMap;
                importer.mipmapEnabled = true;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static void FocusSceneViewOnHouse(ForestFieldGenerator generator)
        {
            SceneView sceneView = SceneView.lastActiveSceneView;
            if (sceneView == null || generator.GeneratedTerrain == null)
            {
                return;
            }

            Vector3 housePos = generator.transform.position;
            housePos.y = generator.GeneratedTerrain.SampleHeight(housePos) + generator.GeneratedTerrain.transform.position.y + 2.2f;
            sceneView.LookAt(housePos, Quaternion.Euler(20f, -155f, 0f), 24f);
            sceneView.Repaint();
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath).Replace("\\", "/");
            string name = Path.GetFileName(folderPath);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    [CustomEditor(typeof(ForestFieldGenerator))]
    public class ForestFieldGeneratorInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            ForestFieldGenerator generator = (ForestFieldGenerator)target;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Forest Field Actions", EditorStyles.boldLabel);

            if (GUILayout.Button("Generate / Rebuild Forest Field", GUILayout.Height(30)))
            {
                ForestTerrainEditorTools.BuildAndPersist(generator);
                ForestTerrainEditorTools.AddOrReplacePlayer(generator);
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Randomize Seed & Rebuild", GUILayout.Height(24)))
            {
                Undo.RecordObject(generator, "Randomize Forest Seed");
                generator.settings.seed = Random.Range(1, 99999);
                ForestTerrainEditorTools.BuildAndPersist(generator);
                ForestTerrainEditorTools.AddOrReplacePlayer(generator);
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }

            if (GUILayout.Button("Frame Camera", GUILayout.Height(24)))
            {
                generator.FrameMainCamera();
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Add / Reset Playable Character", GUILayout.Height(24)))
            {
                ForestCharacterController player = ForestTerrainEditorTools.AddOrReplacePlayer(generator);
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                Selection.activeGameObject = player.gameObject;
            }

            if (GUILayout.Button("Clear Generated Objects", GUILayout.Height(22)))
            {
                generator.ClearGenerated();
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            }
        }
    }
}
