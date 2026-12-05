#if UNITY_EDITOR
using System.Collections.Generic;
using MobileStrike.Mobile;
using MobileStrike.Player;
using PlayerSettingsAsset = MobileStrike.Player.PlayerSettings;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MobileStrike.Editor
{
    [InitializeOnLoad]
    public static class CoreSceneBootstrap
    {
        private const string ScenePath = "Assets/MobileStrike/Scenes/CoreTest.unity";
        private const string SettingsPath = "Assets/MobileStrike/Settings/PlayerSettings.asset";

        static CoreSceneBootstrap()
        {
            EditorApplication.delayCall += EnsureScene;
        }

        [MenuItem("Mobile Strike/Generate Core Test Scene")]
        public static void GenerateFromMenu() => BuildScene(true);

        public static void GenerateForBuild()
        {
            if (EditorApplication.isCompiling)
                throw new System.InvalidOperationException("Unity is still compiling scripts; scene generation cannot start.");
            BuildScene(false);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
                throw new System.InvalidOperationException("CoreTest scene was not generated.");
            EnsureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void EnsureScene()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (!System.IO.Directory.Exists("Assets/MobileStrike/Scenes"))
                System.IO.Directory.CreateDirectory("Assets/MobileStrike/Scenes");
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
                BuildScene(false);
            else
                EnsureBuildSettings();
        }

        private static void BuildScene(bool force)
        {
            if (!force && AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
            {
                EnsureBuildSettings();
                return;
            }

            System.IO.Directory.CreateDirectory("Assets/MobileStrike/Scenes");
            System.IO.Directory.CreateDirectory("Assets/MobileStrike/Settings");

            var settings = AssetDatabase.LoadAssetAtPath<PlayerSettingsAsset>(SettingsPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<PlayerSettingsAsset>();
                AssetDatabase.CreateAsset(settings, SettingsPath);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "CoreTest";

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Arena_Floor";
            floor.transform.localScale = new Vector3(5f, 1f, 5f);

            CreateBlock("Cover_Left", new Vector3(-3f, 1f, 5f), new Vector3(2f, 2f, 1f));
            CreateBlock("Cover_Right", new Vector3(3f, 1f, 8f), new Vector3(2f, 2f, 1f));
            CreateBlock("Cover_Center", new Vector3(0f, 0.75f, 13f), new Vector3(3f, 1.5f, 1f));

            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.1f, 0f);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            var cameraPivot = new GameObject("CameraPivot");
            cameraPivot.transform.SetParent(player.transform, false);
            cameraPivot.transform.localPosition = new Vector3(0f, 1.58f, 0f);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(cameraPivot.transform, false);
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            var hudObject = new GameObject("MobileHUD");
            var hud = hudObject.AddComponent<MobileHUD>();

            var canvasObject = new GameObject("MobileCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var joystick = CreatePanel("MovementJoystick", canvas.transform, new Vector2(0f, 0f), new Vector2(0.06f, 0.08f), new Vector2(0.25f, 0.43f), new Color(0.12f, 0.14f, 0.18f, 0.48f));
            var joystickRect = joystick.GetComponent<RectTransform>();
            var handle = CreatePanel("JoystickHandle", joystick.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.78f, 0.82f, 0.9f, 0.8f));
            var handleRect = handle.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(100f, 100f);
            var joystickLogic = joystick.AddComponent<VirtualJoystick>();
            SetObjectReference(joystickLogic, "background", joystickRect);
            SetObjectReference(joystickLogic, "handle", handleRect);
            hud.MovementJoystick = joystickLogic;

            var lookArea = CreatePanel("LookArea", canvas.transform, new Vector2(0.48f, 0f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Color(0f, 0f, 0f, 0.015f));
            var look = lookArea.AddComponent<TouchLook>();
            hud.LookArea = look;

            var sprint = CreateButton("SPRINT", canvas.transform, new Vector2(1f, 0f), new Vector2(0.91f, 0.08f), new Vector2(0.99f, 0.25f), 25f);
            AddPointerEvent(sprint, EventTriggerType.PointerDown, hudObject, "SetSprint", true);
            AddPointerEvent(sprint, EventTriggerType.PointerUp, hudObject, "SetSprint", false);
            AddPointerEvent(sprint, EventTriggerType.PointerExit, hudObject, "SetSprint", false);

            var jump = CreateButton("JUMP", canvas.transform, new Vector2(1f, 0f), new Vector2(0.82f, 0.29f), new Vector2(0.94f, 0.47f), 25f);
            var jumpButton = jump.GetComponent<Button>();
            jumpButton.onClick.AddListener(hud.RequestJump);

            var cameraDriver = player.AddComponent<PlayerCamera>();
            SetObjectReference(cameraDriver, "cameraPivot", cameraPivot.transform);
            SetObjectReference(cameraDriver, "mobileHUD", hud);
            SetObjectReference(cameraDriver, "settings", settings);

            var movementDriver = player.AddComponent<PlayerController>();
            SetObjectReference(movementDriver, "characterController", controller);
            SetObjectReference(movementDriver, "mobileHUD", hud);
            SetObjectReference(movementDriver, "settings", settings);

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem.transform.SetAsLastSibling();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Mobile Strike] CoreTest scene generated and added to build settings.");
        }

        private static void CreateBlock(string name, Vector3 position, Vector3 scale)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static GameObject CreateButton(string label, Transform parent, Vector2 anchor, Vector2 min, Vector2 max, float fontSize)
        {
            var root = CreatePanel(label + "Button", parent, min, max, anchor, new Color(0.12f, 0.15f, 0.2f, 0.72f));
            var button = root.AddComponent<Button>();
            var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(root.transform, false);
            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            var text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");\n            if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = (int)fontSize;
            text.color = Color.white;
            button.targetGraphic = root.GetComponent<Image>();
            return root;
        }

        private static void AddPointerEvent(GameObject target, EventTriggerType type, GameObject receiver, string method, bool value)
        {
            var trigger = target.GetComponent<EventTrigger>() ?? target.AddComponent<EventTrigger>();
            trigger.triggers ??= new List<EventTrigger.Entry>();
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => receiver.GetComponent<MobileHUD>().SetSprint(value));
            trigger.triggers.Add(entry);
        }

        private static void SetObjectReference(Object target, string propertyName, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool exists = scenes.Exists(s => s.path == ScenePath);
            if (!exists)
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }
    }
}
#endif
