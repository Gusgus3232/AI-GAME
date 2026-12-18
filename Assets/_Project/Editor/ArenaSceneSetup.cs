#if UNITY_EDITOR
using System.IO;
using ArenaSurvivor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ArenaSurvivor.Editor
{
    /// <summary>
    /// Builds a clearly-labelled greybox integration scene. Replace proxy meshes with approved
    /// free Asset Store art after the gameplay wiring has been validated.
    /// </summary>
    public static class ArenaSceneSetup
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/ArenaVerticalSlice.unity";
        private const string EnemyPrefabPath = Root + "/Prefabs/Enemies/GreyboxEnemy.prefab";
        private const string PickupPrefabPath = Root + "/Prefabs/Progression/GreyboxExperiencePickup.prefab";
        private const string MaterialFolder = Root + "/Art/Materials";

        [MenuItem("Arena Survivor/Build Greybox Vertical Slice")]
        public static void BuildGreyboxVerticalSlice()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EnsureFolders();
            EnsureEnemyLayer();
            Material floorMaterial = CreateMaterial("GreyboxFloor", new Color(0.20f, 0.25f, 0.29f));
            Material playerMaterial = CreateMaterial("GreyboxPlayer", new Color(0.16f, 0.48f, 0.92f));
            Material enemyMaterial = CreateMaterial("GreyboxEnemy", new Color(0.82f, 0.20f, 0.16f));
            Material pickupMaterial = CreateMaterial("GreyboxXP", new Color(0.20f, 0.92f, 0.60f));
            Material wallMaterial = CreateMaterial("GreyboxWall", new Color(0.28f, 0.32f, 0.36f));

            GameObject enemyPrefab = CreateEnemyPrefab(enemyMaterial);
            GameObject pickupPrefab = CreatePickupPrefab(pickupMaterial);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.50f, 0.54f);

            CreateArena(floorMaterial, wallMaterial);
            GameObject player = CreatePlayer(playerMaterial);
            CreateCamera(player.transform);
            ArenaWaveSpawner spawner = CreateWaveSpawner(player.transform, enemyPrefab, pickupPrefab);
            CreateHud(player, spawner);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);

            EditorUtility.DisplayDialog("Arena Survivor",
                "Greybox vertical slice created. Open ArenaVerticalSlice and press Play.\n\n" +
                "This is an integration/test scene, not final art. Import approved free Asset Store models before visual production.",
                "OK");
        }

        private static void EnsureFolders()
        {
            string[] folders =
            {
                Root + "/Scenes", Root + "/Prefabs", Root + "/Prefabs/Enemies",
                Root + "/Prefabs/Progression", Root + "/Art", MaterialFolder
            };
            foreach (string folder in folders)
            {
                if (AssetDatabase.IsValidFolder(folder)) continue;
                string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
                string name = Path.GetFileName(folder);
                if (!AssetDatabase.IsValidFolder(parent))
                    Directory.CreateDirectory(parent);
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static void EnsureEnemyLayer()
        {
            const int layerIndex = 8;
            if (LayerMask.LayerToName(layerIndex) == "Enemy") return;
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            if (layers == null || layers.arraySize <= layerIndex)
                throw new System.InvalidOperationException("Unable to configure Enemy layer.");
            SerializedProperty slot = layers.GetArrayElementAtIndex(layerIndex);
            if (!string.IsNullOrEmpty(slot.stringValue) && slot.stringValue != "Enemy")
                throw new System.InvalidOperationException(
                    "Layer 8 is already named '" + slot.stringValue + "'. Assign an unused layer to Enemy before running setup.");
            slot.stringValue = "Enemy";
            tagManager.ApplyModifiedProperties();
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void CreateArena(Material floorMaterial, Material wallMaterial)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "GREYBOX Arena Floor - replace with approved environment art";
            floor.transform.localScale = new Vector3(3.6f, 1f, 3.6f);
            floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;

            CreateWall("North Boundary", new Vector3(0f, 1.25f, 18f), new Vector3(36f, 2.5f, 0.5f), wallMaterial);
            CreateWall("South Boundary", new Vector3(0f, 1.25f, -18f), new Vector3(36f, 2.5f, 0.5f), wallMaterial);
            CreateWall("East Boundary", new Vector3(18f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 36f), wallMaterial);
            CreateWall("West Boundary", new Vector3(-18f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 36f), wallMaterial);

            GameObject lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;
        }

        private static void CreateWall(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static GameObject CreatePlayer(Material material)
        {
            GameObject player = new GameObject("Player - Greybox Proxy");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 0.05f, 0f);

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.skinWidth = 0.04f;
            controller.minMoveDistance = 0f;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "VISUAL PROXY - replace with approved male character";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            visual.transform.localScale = new Vector3(0.72f, 0.9f, 0.72f);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.GetComponent<Renderer>().sharedMaterial = material;

            Health health = player.AddComponent<Health>();
            PlayerMotor motor = player.AddComponent<PlayerMotor>();
            player.AddComponent<PlayerProgression>();
            AutoTargetWeapon weapon = player.AddComponent<AutoTargetWeapon>();
            Transform muzzle = new GameObject("AutoWeapon Origin").transform;
            muzzle.SetParent(player.transform, false);
            muzzle.localPosition = new Vector3(0f, 1.35f, 0.35f);

            SerializedObject weaponData = new SerializedObject(weapon);
            weaponData.FindProperty("firingOrigin").objectReferenceValue = muzzle;
            weaponData.FindProperty("targetLayers").intValue = 1 << 8;
            weaponData.FindProperty("range").floatValue = 10f;
            weaponData.FindProperty("shotsPerSecond").floatValue = 1.25f;
            weaponData.FindProperty("damage").floatValue = 12f;
            weaponData.ApplyModifiedPropertiesWithoutUndo();

            return player;
        }

        private static GameObject CreateEnemyPrefab(Material material)
        {
            GameObject enemy = new GameObject("Enemy - Greybox Proxy");
            enemy.layer = 8;
            CharacterController controller = enemy.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.4f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.skinWidth = 0.04f;
            controller.minMoveDistance = 0f;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "VISUAL PROXY - replace with approved enemy model";
            visual.transform.SetParent(enemy.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            visual.transform.localScale = new Vector3(0.78f, 0.9f, 0.78f);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.layer = 8;
            visual.GetComponent<Renderer>().sharedMaterial = material;

            Health health = enemy.AddComponent<Health>();
            EnemyChaser chaser = enemy.AddComponent<EnemyChaser>();
            SerializedObject healthData = new SerializedObject(health);
            healthData.FindProperty("maximumHealth").floatValue = 45f;
            healthData.FindProperty("destroyOnDeath").boolValue = false;
            healthData.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject chaserData = new SerializedObject(chaser);
            chaserData.FindProperty("moveSpeed").floatValue = 2.8f;
            chaserData.FindProperty("contactDamage").floatValue = 8f;
            chaserData.FindProperty("attackInterval").floatValue = 1.1f;
            chaserData.FindProperty("attackRange").floatValue = 1.25f;
            chaserData.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(enemy, EnemyPrefabPath);
            Object.DestroyImmediate(enemy);
            return AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        }

        private static GameObject CreatePickupPrefab(Material material)
        {
            GameObject pickup = new GameObject("Experience Pickup - Greybox Proxy");
            SphereCollider trigger = pickup.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.55f;
            Rigidbody body = pickup.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            ExperiencePickup experience = pickup.AddComponent<ExperiencePickup>();

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "VISUAL PROXY - XP";
            visual.transform.SetParent(pickup.transform, false);
            visual.transform.localScale = Vector3.one * 0.45f;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.GetComponent<Renderer>().sharedMaterial = material;

            SerializedObject data = new SerializedObject(experience);
            data.FindProperty("experienceAmount").intValue = 5;
            data.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(pickup, PickupPrefabPath);
            Object.DestroyImmediate(pickup);
            return AssetDatabase.LoadAssetAtPath<GameObject>(PickupPrefabPath);
        }

        private static void CreateCamera(Transform player)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = player.position + new Vector3(0f, 8f, -7f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 60f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 120f;
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCameraRig rig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            SerializedObject data = new SerializedObject(rig);
            data.FindProperty("target").objectReferenceValue = player;
            data.FindProperty("offset").vector3Value = new Vector3(0f, 8f, -7f);
            data.FindProperty("positionSharpness").floatValue = 8f;
            data.FindProperty("lookHeight").floatValue = 1.1f;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ArenaWaveSpawner CreateWaveSpawner(Transform player, GameObject enemy, GameObject pickup)
        {
            GameObject manager = new GameObject("Arena Wave Director");
            ArenaWaveSpawner spawner = manager.AddComponent<ArenaWaveSpawner>();
            SerializedObject data = new SerializedObject(spawner);
            data.FindProperty("player").objectReferenceValue = player;
            data.FindProperty("enemyPrefab").objectReferenceValue = enemy;
            data.FindProperty("experiencePickupPrefab").objectReferenceValue = pickup;
            data.FindProperty("spawnRadius").floatValue = 13f;
            data.FindProperty("firstWaveDelay").floatValue = 2f;
            data.FindProperty("waveBreak").floatValue = 3f;
            data.FindProperty("baseSpawnInterval").floatValue = 1.15f;
            data.ApplyModifiedPropertiesWithoutUndo();
            return spawner;
        }

        private static void CreateHud(GameObject player, ArenaWaveSpawner spawner)
        {
            GameObject canvasObject = new GameObject("Gameplay HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Text status = CreateText(canvasObject.transform, "Status", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(30f, -25f), new Vector2(500f, 120f), 28, TextAnchor.UpperLeft);
            Text wave = CreateText(canvasObject.transform, "Wave", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -25f), new Vector2(620f, 110f), 30, TextAnchor.UpperCenter);
            Text help = CreateText(canvasObject.transform, "Help", new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-25f, -25f), new Vector2(600f, 70f), 22, TextAnchor.UpperRight);
            help.text = "MOVE  •  LEFT STICK\nAUTO ATTACK  •  STAY IN RANGE";

            GameObject joystickObject = new GameObject("Mobile Joystick", typeof(RectTransform), typeof(Image));
            RectTransform joystickRect = joystickObject.GetComponent<RectTransform>();
            joystickRect.SetParent(canvasObject.transform, false);
            joystickRect.anchorMin = new Vector2(0f, 0f);
            joystickRect.anchorMax = new Vector2(0f, 0f);
            joystickRect.pivot = new Vector2(0f, 0f);
            joystickRect.anchoredPosition = new Vector2(55f, 55f);
            joystickRect.sizeDelta = new Vector2(190f, 190f);
            Image baseImage = joystickObject.GetComponent<Image>();
            baseImage.color = new Color(0.08f, 0.10f, 0.13f, 0.48f);
            baseImage.raycastTarget = true;

            GameObject handleObject = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            RectTransform handleRect = handleObject.GetComponent<RectTransform>();
            handleRect.SetParent(joystickRect, false);
            handleRect.anchorMin = new Vector2(0.5f, 0.5f);
            handleRect.anchorMax = new Vector2(0.5f, 0.5f);
            handleRect.pivot = new Vector2(0.5f, 0.5f);
            handleRect.sizeDelta = new Vector2(76f, 76f);
            handleObject.GetComponent<Image>().color = new Color(0.82f, 0.88f, 0.96f, 0.8f);
            handleObject.GetComponent<Image>().raycastTarget = false;

            MobileJoystick joystick = joystickObject.AddComponent<MobileJoystick>();
            joystick.Configure(joystickRect, handleRect, player.GetComponent<PlayerMotor>());

            ArenaHUD hud = canvasObject.AddComponent<ArenaHUD>();
            hud.Configure(player.GetComponent<Health>(), player.GetComponent<PlayerProgression>(),
                spawner, player.GetComponent<PlayerMotor>(), status, wave, help);

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            InputSystemUIInputModule inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
            inputModule.AssignDefaultActions();
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(anchorMin.x, anchorMin.y);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static void AddSceneToBuildSettings(string path)
        {
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            foreach (EditorBuildSettingsScene scene in existing)
                if (scene.path == path) return;

            EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[existing.Length + 1];
            System.Array.Copy(existing, updated, existing.Length);
            updated[existing.Length] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = updated;
        }
    }
}
#endif
