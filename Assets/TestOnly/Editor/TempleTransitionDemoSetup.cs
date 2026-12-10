using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Scene authoring only. Nothing runs on import, and existing scenes/assets are never saved.
public static class TempleTransitionDemoSetup
{
    public const string ScenePath = "Assets/Scenes/TempleTransitionTest.unity";
    private const string TownSpritePath = "Assets/Art/Generated/Buildings/TownHall/town-hall-front.png";
    private const string InputPath = "Assets/InputSystem_Actions.inputactions";
    private static readonly Color Gold = new Color32(245, 206, 126, 255);
    private static readonly Color Dormant = new Color32(93, 119, 153, 255);

    [MenuItem("Tools/NPC/Create Temple Transition Demo")]
    public static void CreateScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            PrefabStageUtility.GetCurrentPrefabStage() != null)
            throw new InvalidOperationException("Temple demo requires idle Edit Mode without a Prefab Stage.");
        if (File.Exists(ScenePath) || File.Exists(ScenePath + ".meta"))
            throw new InvalidOperationException("Temple demo already exists; existing scene will not be overwritten.");

        Sprite templeSprite = null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(TownSpritePath))
            if (asset is Sprite sprite) { templeSprite = sprite; break; }
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        InputActionAsset input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
        if (!templeSprite || !font || !input)
            throw new InvalidOperationException("Temple demo requires existing TownHall sprite, built-in font and project input actions.");

        Scene previous = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            BuildScene(templeSprite, font, input);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Failed to save " + ScenePath);
            Debug.Log("Temple transition demo created: " + ScenePath + ". Open this scene alone and press Play to try it.");
        }
        finally
        {
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static void BuildScene(Sprite templeSprite, Font font, InputActionAsset input)
    {
        var labels = new List<Text>();
        var cameraObject = new GameObject("Demo Camera", typeof(Camera));
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.transform.position = new Vector3(0f, 0f, -10f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(9, 17, 34, 255);
        camera.cullingMask = 0;
        var canvasObject = new GameObject("Temple Transition Demo", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        Image backdrop = Box("Night surround", canvasObject.transform, Vector2.zero, Vector2.zero, new Color32(9, 17, 34, 255));
        Stretch(backdrop.rectTransform);
        RectTransform viewport = Rect("Viewport 16 by 9", canvasObject.transform, Vector2.zero, new Vector2(1280f, 720f));
        viewport.gameObject.AddComponent<RectMask2D>();
        Image background = Box("Day to night", viewport, Vector2.zero, new Vector2(1280f, 720f), new Color32(151, 185, 193, 255));

        RectTransform village = Rect("Village scenery", viewport, Vector2.zero, new Vector2(1280f, 720f));
        CanvasGroup villageGroup = Group(village, 1f);
        BuildVillage(village);
        Image temple = Box("Temporary temple", village, new Vector2(0f, -60f), new Vector2(470f, 314f), Color.white);
        temple.sprite = templeSprite;
        temple.preserveAspect = true;
        temple.raycastTarget = true;
        Button templeButton = temple.gameObject.AddComponent<Button>();
        templeButton.targetGraphic = temple;
        SetButtonColors(templeButton, Color.white, new Color(1f, 0.94f, 0.77f));

        RectTransform villageHud = Rect("Village HUD", viewport, Vector2.zero, new Vector2(1280f, 720f));
        CanvasGroup villageHudGroup = Group(villageHud, 1f);
        Label("Title", villageHud, "신전으로 향하는 기도", new Vector2(0f, 286f), new Vector2(800f, 48f), 30, Color.white, font, labels);
        Label("Subtitle", villageHud, "전환 체험", new Vector2(0f, 245f), new Vector2(600f, 32f), 18, new Color32(231, 239, 219, 255), font, labels);
        Box("Temple label panel", villageHud, new Vector2(0f, -251f), new Vector2(430f, 64f), new Color32(37, 57, 62, 245));
        Label("Temple label", villageHud, "임시 신전 · 건물을 눌러 기도하기", new Vector2(0f, -250f), new Vector2(420f, 54f), 21, Gold, font, labels);
        Label("Village hint", villageHud, "기도를 올려 밤하늘을 바라봅니다", new Vector2(0f, -307f), new Vector2(800f, 36f), 18, Color.white, font, labels);

        RectTransform sky = Rect("Constellation sky", viewport, Vector2.zero, new Vector2(1280f, 720f));
        CanvasGroup skyGroup = Group(sky, 0f);
        skyGroup.blocksRaycasts = false;
        BuildStarfield(sky);
        var regions = new List<RectTransform>();
        var glows = new List<CanvasGroup>();
        BuildConstellation(sky, "새벽의 관", new Vector2(-408f, 155f), 0, new[] { new Vector2(-78, 5), new Vector2(-45, 55), new Vector2(0, 12), new Vector2(47, 60), new Vector2(83, 4) }, font, labels, regions, glows);
        BuildConstellation(sky, "순례자의 등불", new Vector2(-35f, 190f), 1, new[] { new Vector2(0, 64), new Vector2(-43, 14), new Vector2(-25, -45), new Vector2(28, -45), new Vector2(45, 14), new Vector2(0, 64) }, font, labels, regions, glows);
        BuildConstellation(sky, "잠든 날개", new Vector2(367f, 118f), 2, new[] { new Vector2(-86, 54), new Vector2(-48, -4), new Vector2(0, -30), new Vector2(44, 3), new Vector2(90, 62) }, font, labels, regions, glows);
        BuildConstellation(sky, "수확의 가지", new Vector2(-347f, -140f), 1, new[] { new Vector2(-66, 30), new Vector2(-24, 0), new Vector2(4, 55), new Vector2(-24, 0), new Vector2(48, -44), new Vector2(78, 5) }, font, labels, regions, glows);
        BuildConstellation(sky, "별의 샘", new Vector2(53f, -106f), 0, new[] { new Vector2(-62, 15), new Vector2(-12, 63), new Vector2(54, 18), new Vector2(28, -40), new Vector2(-40, -30), new Vector2(-62, 15) }, font, labels, regions, glows);
        BuildConstellation(sky, "먼 길의 수호자", new Vector2(405f, -179f), 2, new[] { new Vector2(-58, 53), new Vector2(24, 37), new Vector2(4, -7), new Vector2(-39, -50), new Vector2(68, -42) }, font, labels, regions, glows);

        RectTransform prayer = Rect("Rising prayer", viewport, Vector2.zero, new Vector2(1280f, 720f));
        CanvasGroup prayerGlow = Group(prayer, 0f);
        prayerGlow.blocksRaycasts = false;
        PixelStar(prayer, new Vector2(0f, 80f), 10f, Gold, "Prayer star");
        Box("Prayer halo outer", prayer, new Vector2(0f, 80f), new Vector2(58f, 58f), new Color(1f, 0.8f, 0.35f, 0.07f));
        Box("Prayer halo inner", prayer, new Vector2(0f, 80f), new Vector2(34f, 34f), new Color(1f, 0.9f, 0.55f, 0.15f));
        var particles = new List<RectTransform>();
        for (int i = 0; i < 18; i++)
            particles.Add(Box("Prayer mote " + i, prayer, Vector2.zero, Vector2.one * (i % 3 == 0 ? 6f : 4f), Gold).rectTransform);

        RectTransform skyHud = Rect("Sky HUD", viewport, Vector2.zero, new Vector2(1280f, 720f));
        CanvasGroup skyHudGroup = Group(skyHud, 0f);
        skyHudGroup.blocksRaycasts = false;
        Label("Sky title", skyHud, "잃어버린 별들의 하늘", new Vector2(0f, 308f), new Vector2(780f, 44f), 26, new Color32(229, 228, 214, 255), font, labels);
        Label("Sky hint", skyHud, "별자리에 마우스를 올려보세요 · 화면 가장자리에서 주위를 바라봅니다", new Vector2(-105f, -321f), new Vector2(920f, 34f), 17, new Color32(163, 180, 202, 255), font, labels);
        Image returnImage = Box("Return to village", skyHud, new Vector2(482f, -313f), new Vector2(216f, 52f), new Color32(41, 58, 83, 255));
        returnImage.raycastTarget = true;
        Button returnButton = returnImage.gameObject.AddComponent<Button>();
        returnButton.targetGraphic = returnImage;
        SetButtonColors(returnButton, Color.white, new Color(1f, 0.9f, 0.7f));
        Label("Return label", returnImage.transform, "마을로 돌아가기", Vector2.zero, new Vector2(210f, 48f), 20, Gold, font, labels);
        Label("Palette legend", skyHud, "빛난 별 · 일부 깨어난 별 · 잠든 별", new Vector2(0f, 271f), new Vector2(900f, 30f), 16, new Color32(158, 177, 201, 255), font, labels);

        var events = new GameObject("Demo EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        InputSystemUIInputModule module = events.GetComponent<InputSystemUIInputModule>();
        module.actionsAsset = input;
        module.point = InputReference("Point");
        module.leftClick = InputReference("Click");
        module.move = InputReference("Navigate");
        module.submit = InputReference("Submit");
        module.cancel = InputReference("Cancel");
        module.scrollWheel = InputReference("ScrollWheel");
        module.rightClick = null;
        module.middleClick = null;
        module.trackedDevicePosition = null;
        module.trackedDeviceOrientation = null;
        // Disable automatic selection: a held submit cannot re-enter immediately after returning.
        events.GetComponent<EventSystem>().firstSelectedGameObject = null;
        DisableNavigation(templeButton);
        DisableNavigation(returnButton);

        TempleTransitionDemo demo = canvasObject.AddComponent<TempleTransitionDemo>();
        var serialized = new SerializedObject(demo);
        Set(serialized, "_villageVisuals", village);
        Set(serialized, "_villageGroup", villageGroup);
        Set(serialized, "_villageHud", villageHudGroup);
        Set(serialized, "_skyVisuals", sky);
        Set(serialized, "_skyGroup", skyGroup);
        Set(serialized, "_skyHud", skyHudGroup);
        Set(serialized, "_background", background);
        Set(serialized, "_prayerGlow", prayerGlow);
        Set(serialized, "_templeButton", templeButton);
        Set(serialized, "_returnButton", returnButton);
        SetArray(serialized, "_particles", particles);
        SetArray(serialized, "_constellationRegions", regions);
        SetArray(serialized, "_constellationGlows", glows);
        SetArray(serialized, "_labels", labels);
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildVillage(RectTransform parent)
    {
        Box("Distant hills", parent, new Vector2(0f, -88f), new Vector2(1400f, 150f), new Color32(105, 143, 133, 255));
        for (int i = 0; i < 12; i++)
            Box("Hill step " + i, parent, new Vector2(-660f + i * 120f, -24f + (i % 3) * 12f), new Vector2(124f, 46f), new Color32(105, 143, 133, 255));
        Box("Meadow", parent, new Vector2(0f, -260f), new Vector2(1400f, 340f), new Color32(139, 163, 108, 255));
        Box("Stone court", parent, new Vector2(0f, -193f), new Vector2(540f, 76f), new Color32(186, 179, 145, 255));
        Box("Village path", parent, new Vector2(0f, -320f), new Vector2(158f, 190f), new Color32(194, 181, 144, 255));
        for (int i = 0; i < 24; i++)
        {
            float x = i < 12 ? -600f + i * 24f : 330f + (i - 12) * 24f;
            Box("Grass tuft " + i, parent, new Vector2(x, -170f - (i % 5) * 32f), new Vector2(8f, 4f), new Color32(104, 138, 91, 255));
        }
        for (int i = 0; i < 4; i++)
        {
            float x = i < 2 ? -510f + i * 135f : 375f + (i - 2) * 135f;
            Box("Tree trunk " + i, parent, new Vector2(x, -88f), new Vector2(16f, 92f), new Color32(106, 93, 71, 255));
            Box("Tree crown " + i, parent, new Vector2(x, -38f), new Vector2(96f, 80f), new Color32(73, 115, 89, 255));
            Box("Tree top " + i, parent, new Vector2(x - 8f, 5f), new Vector2(64f, 32f), new Color32(84, 131, 97, 255));
        }
    }

    private static void BuildStarfield(RectTransform sky)
    {
        var random = new System.Random(1211);
        for (int i = 0; i < 210; i++)
        {
            Vector2 position = new Vector2(random.Next(-710, 711) / 4 * 4, random.Next(-415, 416) / 4 * 4);
            Color color = i % 5 == 0 ? new Color32(151, 169, 191, 255) : new Color32(58, 76, 109, 255);
            Box("Distant pixel " + i, sky, position, Vector2.one * (i % 7 == 0 ? 4f : 2f), color);
        }
    }

    private static void BuildConstellation(Transform parent, string title, Vector2 position, int palette,
        Vector2[] points, Font font, List<Text> labels, List<RectTransform> regions, List<CanvasGroup> glows)
    {
        RectTransform region = Rect(title, parent, position, new Vector2(220f, 175f));
        regions.Add(region);
        for (int i = 1; i < points.Length; i++)
        {
            Color line = palette == 0 || (palette == 1 && i < 3) ? Gold * 0.65f : Dormant * 0.65f;
            line.a = 1f;
            PixelLine(region, points[i - 1], points[i], line, "Link " + i);
        }
        RectTransform glow = Rect("Hover aura", region, Vector2.zero, new Vector2(220f, 175f));
        CanvasGroup glowGroup = Group(glow, 0f);
        glows.Add(glowGroup);
        for (int i = 0; i < points.Length; i++)
        {
            Color star = palette == 0 || (palette == 1 && i < 3) ? Gold : Dormant;
            // Cool outer halo on dormant nodes preserves the distinction from activation.
            Box("Hover halo " + i, glow, points[i], new Vector2(24f, 24f), new Color(star.r, star.g, star.b, 0.18f));
            PixelStar(region, points[i], 4f, star, "Star " + i);
        }
        Label("Name", region, title, new Vector2(0f, -86f), new Vector2(250f, 30f), 17,
            palette == 0 ? Gold : new Color32(149, 169, 194, 255), font, labels);
    }

    private static void PixelLine(Transform parent, Vector2 from, Vector2 to, Color color, string name)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, to) / 5f));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 point = Vector2.Lerp(from, to, i / (float)steps);
            point = new Vector2(Mathf.Round(point.x / 4f) * 4f, Mathf.Round(point.y / 4f) * 4f);
            Box(name + " pixel " + i, parent, point, new Vector2(4f, 4f), color);
        }
    }

    private static void PixelStar(Transform parent, Vector2 position, float pixel, Color color, string name)
    {
        Box(name + " horizontal", parent, position, new Vector2(pixel * 3f, pixel), color);
        Box(name + " vertical", parent, position, new Vector2(pixel, pixel * 3f), color);
        Box(name + " core", parent, position, Vector2.one * pixel, Color.Lerp(color, Color.white, 0.3f));
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static Image Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image image = Rect(name, parent, position, size).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static CanvasGroup Group(RectTransform rect, float alpha)
    {
        CanvasGroup group = rect.gameObject.AddComponent<CanvasGroup>();
        group.alpha = alpha;
        return group;
    }

    private static void Label(string name, Transform parent, string value, Vector2 position, Vector2 size,
        int fontSize, Color color, Font font, List<Text> labels)
    {
        Text text = Rect(name, parent, position, size).gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.text = value;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        labels.Add(text);
    }

    private static void SetButtonColors(Button button, Color normal, Color hover)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = hover;
        colors.pressedColor = new Color(0.9f, 0.82f, 0.65f);
        colors.disabledColor = normal;
        button.colors = colors;
    }

    private static void DisableNavigation(Button button)
    {
        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;
    }

    private static InputActionReference InputReference(string name)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(InputPath))
            if (asset is InputActionReference reference && reference.action != null &&
                reference.action.actionMap.name == "UI" && reference.action.name == name)
                return reference;
        throw new InvalidOperationException("Missing existing UI input reference: " + name);
    }

    private static void Set(SerializedObject target, string field, Object value)
    {
        target.FindProperty(field).objectReferenceValue = value;
    }

    private static void SetArray<T>(SerializedObject target, string field, List<T> values) where T : Object
    {
        SerializedProperty array = target.FindProperty(field);
        array.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }
}
