using System.IO;
using Kairo.Core;
using Kairo.Player;
using Kairo.Settings;
using Kairo.UI;
using Kairo.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Kairo.EditorTools
{
    /// <summary>
    /// Gera uma cena blockout para validar movimento, câmera e controles touch.
    /// Os elementos 3D são placeholders geométricos, não arte final.
    /// Menu: KAIRO > Gerar cena inicial Hoshimura.
    /// </summary>
    public static class KairoWorldGenerator
    {
        private const string ScenePath = "Assets/_Project/Scenes/Regions/Hoshimura_Blockout.unity";
        private const string MaterialFolder = "Assets/_Project/Art/Materials/Generated";

        [MenuItem("KAIRO/World/Gerar cena inicial Hoshimura")]
        public static void GenerateHoshimura()
        {
            EnsureFolders();
            KairoProjectSetup.EnsureUrpPipeline();
            AssetDatabase.Refresh();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Material grass = CreateMaterial("MAT_Blockout_Grass", new Color(0.20f, 0.43f, 0.26f));
            Material path = CreateMaterial("MAT_Blockout_Path", new Color(0.54f, 0.36f, 0.24f));
            Material wood = CreateMaterial("MAT_Blockout_Wood", new Color(0.30f, 0.16f, 0.12f));
            Material blossom = CreateMaterial("MAT_Blockout_Blossom", new Color(0.95f, 0.48f, 0.68f));
            Material roof = CreateMaterial("MAT_Blockout_Roof", new Color(0.23f, 0.15f, 0.30f));
            Material stone = CreateMaterial("MAT_Blockout_Stone", new Color(0.42f, 0.45f, 0.50f));
            Material water = CreateMaterial("MAT_Blockout_Water", new Color(0.12f, 0.55f, 0.74f));
            Material playerMaterial = CreateMaterial("MAT_Blockout_Player", new Color(0.18f, 0.65f, 0.95f));
            Material enemyMaterial = CreateMaterial("MAT_Blockout_Enemy", new Color(0.83f, 0.18f, 0.22f));

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.67f, 0.90f);
            RenderSettings.ambientEquatorColor = new Color(0.54f, 0.59f, 0.49f);
            RenderSettings.ambientGroundColor = new Color(0.20f, 0.18f, 0.20f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.73f, 0.78f, 0.87f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.0025f;

            CreatePrimitive("Hoshimura_Ground", PrimitiveType.Plane, new Vector3(0f, 0f, 0f),
                new Vector3(14f, 1f, 14f), grass, true);

            CreatePrimitive("Caminho_das_Cerejeiras", PrimitiveType.Cube,
                new Vector3(0f, 0.08f, 12f), new Vector3(5f, 0.12f, 28f), path, true);

            CreatePrimitive("Riacho", PrimitiveType.Cube,
                new Vector3(22f, 0.02f, 2f), new Vector3(5f, 0.06f, 42f), water, true);

            CreateHouse("Casa_de_Hana", new Vector3(-13f, 0f, 4f), wood, roof);
            CreateHouse("Oficina_de_Toma", new Vector3(13f, 0f, 4f), wood, roof);
            CreateTorii(new Vector3(0f, 0f, 26f), blossom, wood);

            System.Random random = new System.Random(2603);
            for (int i = 0; i < 34; i++)
            {
                float x = (float)(random.NextDouble() * 70.0 - 35.0);
                float z = (float)(random.NextDouble() * 62.0 - 18.0);
                if (Mathf.Abs(x) < 5f && z < 24f)
                    continue;

                CreateCherryTree("Cerejeira_" + i, new Vector3(x, 0f, z), wood, blossom, random);
            }

            for (int i = 0; i < 16; i++)
            {
                float x = (float)(random.NextDouble() * 60.0 - 30.0);
                float z = (float)(random.NextDouble() * 58.0 - 24.0);
                CreatePrimitive("Rocha_" + i, PrimitiveType.Sphere,
                    new Vector3(x, 0.35f, z),
                    new Vector3(0.6f + (float)random.NextDouble(), 0.5f, 0.7f + (float)random.NextDouble()),
                    stone, false);
            }

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "NAO_Player_Blockout";
            player.transform.position = new Vector3(0f, 1.05f, -5f);
            player.transform.localScale = new Vector3(0.78f, 0.95f, 0.78f);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

            CharacterController characterController = player.AddComponent<CharacterController>();
            characterController.height = 1.9f;
            characterController.radius = 0.42f;
            characterController.center = Vector3.zero;
            characterController.stepOffset = 0.35f;
            characterController.slopeLimit = 48f;
            player.GetComponent<Renderer>().sharedMaterial = playerMaterial;

            PlayerInputReader input = player.AddComponent<PlayerInputReader>();
            PlayerController playerController = player.AddComponent<PlayerController>();
            player.AddComponent<PlayerMeleeAttack>();

            GameObject target = new GameObject("Camera_Focus");
            target.transform.SetParent(player.transform);
            target.transform.localPosition = new Vector3(0f, 0.65f, 0f);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 66f;
            camera.nearClipPlane = 0.08f;
            camera.farClipPlane = 650f;
            cameraObject.AddComponent<AudioListener>();

            ThirdPersonCameraRig cameraRig = cameraObject.AddComponent<ThirdPersonCameraRig>();
            cameraRig.SetTarget(target.transform, input);
            playerController.SetCamera(cameraObject.transform);
            cameraObject.transform.position = new Vector3(0f, 3.2f, -10f);

            GameObject lightObject = new GameObject("Sun_Directional");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            sun.color = new Color(1f, 0.88f, 0.77f);
            sun.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            GameObject runtime = new GameObject("[KAIRO] Runtime");
            runtime.AddComponent<GameBootstrap>();
            runtime.AddComponent<KairoQualityBootstrap>();

            GameObject dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.name = "Training_Dummy";
            dummy.transform.position = new Vector3(0f, 1f, 8f);
            dummy.GetComponent<Renderer>().sharedMaterial = enemyMaterial;
            dummy.AddComponent<TrainingDummy>();

            CreateMobileHud(input);

            EditorSceneManager.MarkSceneDirty(scene);
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            System.Collections.Generic.List<EditorBuildSettingsScene> buildScenes =
                new System.Collections.Generic.List<EditorBuildSettingsScene>();
            bool alreadyAdded = false;

            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i].path == ScenePath)
                    alreadyAdded = true;
                else
                    buildScenes.Add(existing[i]);
            }

            buildScenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeGameObject = player;

            Debug.Log("KAIRO: cena blockout de Hoshimura criada. Aperte Play para testar teclado/mouse; no telefone, gere APK após configurar Android.");
        }

        private static void EnsureFolders()
        {
            string[] folders =
            {
                "Assets/_Project", "Assets/_Project/Art", "Assets/_Project/Art/Materials",
                MaterialFolder, "Assets/_Project/Scenes", "Assets/_Project/Scenes/Regions",
                "Assets/_Project/Scenes/Bootstrap", "Assets/_Project/Scripts",
                "Assets/_Project/Scripts/Core", "Assets/_Project/Scripts/Player",
                "Assets/_Project/Scripts/Player/Input", "Assets/_Project/Scripts/Player/Camera",
                "Assets/_Project/Scripts/Combat", "Assets/_Project/Scripts/Powers",
                "Assets/_Project/Scripts/Enemies", "Assets/_Project/Scripts/AI",
                "Assets/_Project/Scripts/World", "Assets/_Project/Scripts/Quests",
                "Assets/_Project/Scripts/Dialogue", "Assets/_Project/Scripts/Inventory",
                "Assets/_Project/Scripts/Progression", "Assets/_Project/Scripts/UI",
                "Assets/_Project/Scripts/Audio", "Assets/_Project/Scripts/SaveLoad",
                "Assets/_Project/Scripts/Settings", "Assets/_Project/Scripts/Utils",
                "Assets/_Project/Scripts/Editor", "Assets/_Project/Shaders",
                "Assets/_Project/Shaders/Toon", "Assets/_Project/VFX",
                "Assets/_Project/Prefabs", "Assets/_Project/Settings",
                "Assets/_Project/Animations", "Assets/_Project/ScriptableObjects",
                "Assets/_Project/Audio", "Assets/_Project/UI", "Assets/_Project/Tests"
            };

            for (int i = 0; i < folders.Length; i++)
            {
                if (!AssetDatabase.IsValidFolder(folders[i]))
                {
                    string parent = Path.GetDirectoryName(folders[i]).Replace("\\", "/");
                    string folderName = Path.GetFileName(folders[i]);
                    AssetDatabase.CreateFolder(parent, folderName);
                }
            }
        }

        private static Material CreateMaterial(string materialName, Color color)
        {
            string path = MaterialFolder + "/" + materialName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Kairo/Toon/ToonLitOutline");
                if (shader == null)
                    shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Standard");

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            else
                material.color = color;

            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject CreatePrimitive(string objectName, PrimitiveType type, Vector3 position,
            Vector3 scale, Material material, bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = objectName;
            go.transform.position = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;

            if (!keepCollider)
            {
                Collider collider = go.GetComponent<Collider>();
                if (collider != null)
                    Object.DestroyImmediate(collider);
            }

            return go;
        }

        private static void CreateCherryTree(string objectName, Vector3 position,
            Material trunkMaterial, Material blossomMaterial, System.Random random)
        {
            GameObject root = new GameObject(objectName);
            root.transform.position = position;

            GameObject trunk = CreatePrimitive("Tronco", PrimitiveType.Cylinder,
                position + new Vector3(0f, 1.6f, 0f), new Vector3(0.25f, 1.6f, 0.25f),
                trunkMaterial, false);
            trunk.transform.SetParent(root.transform);

            for (int i = 0; i < 4; i++)
            {
                Vector3 offset = new Vector3(
                    (float)(random.NextDouble() * 1.5 - 0.75),
                    3.1f + (float)random.NextDouble() * 0.65f,
                    (float)(random.NextDouble() * 1.5 - 0.75));

                GameObject canopy = CreatePrimitive("Copa", PrimitiveType.Sphere,
                    position + offset, new Vector3(1.25f, 0.9f, 1.2f),
                    blossomMaterial, false);
                canopy.transform.SetParent(root.transform);
            }
        }

        private static void CreateHouse(string objectName, Vector3 position, Material wall, Material roof)
        {
            GameObject root = new GameObject(objectName);
            root.transform.position = position;

            GameObject body = CreatePrimitive("Estrutura", PrimitiveType.Cube,
                position + new Vector3(0f, 1.4f, 0f), new Vector3(7f, 2.8f, 6f), wall, true);
            body.transform.SetParent(root.transform);

            GameObject roofPart = CreatePrimitive("Telhado", PrimitiveType.Cube,
                position + new Vector3(0f, 3.2f, 0f), new Vector3(8f, 0.55f, 7f), roof, true);
            roofPart.transform.SetParent(root.transform);
        }

        private static void CreateTorii(Vector3 position, Material red, Material dark)
        {
            CreatePrimitive("Torii_Pilar_Esquerdo", PrimitiveType.Cylinder,
                position + new Vector3(-2.2f, 2.1f, 0f), new Vector3(0.25f, 2.1f, 0.25f), red, true);
            CreatePrimitive("Torii_Pilar_Direito", PrimitiveType.Cylinder,
                position + new Vector3(2.2f, 2.1f, 0f), new Vector3(0.25f, 2.1f, 0.25f), red, true);
            CreatePrimitive("Torii_Viga", PrimitiveType.Cube,
                position + new Vector3(0f, 4.15f, 0f), new Vector3(6.3f, 0.35f, 0.65f), dark, true);
            CreatePrimitive("Torii_Cobertura", PrimitiveType.Cube,
                position + new Vector3(0f, 4.55f, 0f), new Vector3(7.2f, 0.3f, 1.1f), red, true);
        }

        private static void CreateMobileHud(PlayerInputReader input)
        {
            GameObject canvasObject = new GameObject("Mobile_HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();

            RectTransform joystickRoot = CreateImage("Joystick_Fundo", canvasObject.transform,
                new Vector2(0.14f, 0.16f), new Vector2(235f, 235f),
                new Color(0.08f, 0.10f, 0.17f, 0.45f), out Image joystickImage);

            RectTransform knob = CreateImage("Joystick_Alavanca", joystickRoot,
                new Vector2(0.5f, 0.5f), new Vector2(92f, 92f),
                new Color(0.82f, 0.87f, 1f, 0.62f), out Image knobImage);
            knobImage.raycastTarget = false;

            MobileVirtualJoystick joystick = joystickRoot.gameObject.AddComponent<MobileVirtualJoystick>();
            joystick.Configure(input, knob);

            RectTransform lookArea = CreateAnchoredArea("Camera_Touch_Area", canvasObject.transform,
                new Vector2(0.52f, 0.38f), new Vector2(0.98f, 0.94f), new Color(0f, 0f, 0f, 0.01f));
            lookArea.gameObject.AddComponent<MobileLookPad>().Configure(input);

            CreateActionButton("ATK", canvasObject.transform, new Vector2(0.88f, 0.19f),
                new Vector2(142f, 142f), input, MobileButtonAction.Attack);
            CreateActionButton("PULO", canvasObject.transform, new Vector2(0.72f, 0.13f),
                new Vector2(108f, 108f), input, MobileButtonAction.Jump);
            CreateActionButton("CORRER", canvasObject.transform, new Vector2(0.69f, 0.31f),
                new Vector2(104f, 104f), input, MobileButtonAction.Sprint);
        }

        private static RectTransform CreateImage(string objectName, Transform parent, Vector2 anchor,
            Vector2 size, Color color, out Image image)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;

            image = go.GetComponent<Image>();
            image.color = color;
            return rect;
        }

        private static RectTransform CreateAnchoredArea(string objectName, Transform parent,
            Vector2 minimum, Vector2 maximum, Color color)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = minimum;
            rect.anchorMax = maximum;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image image = go.GetComponent<Image>();
            image.color = color;
            return rect;
        }

        private static void CreateActionButton(string label, Transform parent, Vector2 anchor,
            Vector2 size, PlayerInputReader input, MobileButtonAction action)
        {
            RectTransform rect = CreateImage("Button_" + label, parent, anchor, size,
                new Color(0.12f, 0.16f, 0.26f, 0.72f), out Image image);

            MobileControlButton button = rect.gameObject.AddComponent<MobileControlButton>();
            button.Configure(input, action);

            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(rect, false);

            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 26;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.raycastTarget = false;
        }
    }
}
