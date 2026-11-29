using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Editor utility that configures sprites, creates the Ball prefab,
/// and builds SampleScene.unity matching the reference gameplay.
/// </summary>
public static class GameSceneSetup
{
    [MenuItem("Tools/Build Coin Game Scene")]
    public static void BuildScene()
    {
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Scenes");

        Sprite squareSprite = LoadAsSprite("Assets/Sprites/Square.png", 64f);
        Sprite circleSprite = LoadAsSprite("Assets/Sprites/Circle.png", 128f);
        Sprite heartSprite = LoadAsSprite("Assets/Sprites/Heart.png", 128f);

        GameObject ballPrefab = CreateBallPrefab(circleSprite);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 1. Main Camera
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.11f, 0.25f, 0.98f, 1f);
        camObj.transform.position = new Vector3(0f, 0f, -10f);
        camObj.AddComponent<AudioListener>();

        // 2. Player Paddle (Capture_ball)
        GameObject paddleObj = new GameObject("Capture_ball");
        paddleObj.tag = "Player";
        paddleObj.transform.position = new Vector3(0f, -4f, 0f);
        paddleObj.transform.localScale = new Vector3(2.8f, 0.7f, 1f);
        SpriteRenderer paddleSr = paddleObj.AddComponent<SpriteRenderer>();
        paddleSr.sprite = squareSprite;
        paddleSr.color = new Color(0.88f, 0.42f, 0.48f, 1f);
        BoxCollider2D paddleCol = paddleObj.AddComponent<BoxCollider2D>();
        paddleCol.isTrigger = true;
        PaddleController paddleCtrl = paddleObj.AddComponent<PaddleController>();

        // 3. Ball Spawner
        GameObject spawnerObj = new GameObject("BallSpawner");
        BallSpawner spawner = spawnerObj.AddComponent<BallSpawner>();
        SerializedObject spawnerSO = new SerializedObject(spawner);
        spawnerSO.FindProperty("ballPrefab").objectReferenceValue = ballPrefab;
        spawnerSO.ApplyModifiedPropertiesWithoutUndo();

        // 4. Canvas & UI
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // EventSystem
        GameObject eventObj = new GameObject("EventSystem");
        eventObj.AddComponent<EventSystem>();
        eventObj.AddComponent<StandaloneInputModule>();

        // GameManager (create before wiring button listeners)
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();

        // Score Text (top-right corner, anchored & pivoted cleanly inside screen)
        Text scoreText = CreateUIText("ScoreText", canvasObj.transform, "0", 72,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(300f, 100f),
            TextAnchor.UpperRight, Color.white);
        scoreText.rectTransform.pivot = new Vector2(1f, 1f);

        // Lives Container (top-center, 3 hearts)
        GameObject livesObj = new GameObject("LivesContainer");
        livesObj.transform.SetParent(canvasObj.transform, false);
        RectTransform livesRect = livesObj.AddComponent<RectTransform>();
        livesRect.anchorMin = new Vector2(0.5f, 1f);
        livesRect.anchorMax = new Vector2(0.5f, 1f);
        livesRect.anchoredPosition = new Vector2(0f, -55f);
        livesRect.sizeDelta = new Vector2(220f, 64f);
        HorizontalLayoutGroup hlg = livesObj.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 16f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;

        Image[] hearts = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject heartObj = new GameObject($"Heart_{i + 1}");
            heartObj.transform.SetParent(livesObj.transform, false);
            RectTransform hr = heartObj.AddComponent<RectTransform>();
            hr.sizeDelta = new Vector2(54f, 54f);
            Image img = heartObj.AddComponent<Image>();
            img.sprite = heartSprite;
            img.preserveAspect = true;
            hearts[i] = img;
        }

        // Pause Button (top-left)
        Button pauseBtn = CreateButton("PauseButton", canvasObj.transform, "PAUSE",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(160f, 54f),
            new Color(0.15f, 0.45f, 0.95f, 0.9f), Color.white, 28, squareSprite);
        pauseBtn.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
        UnityEventTools.AddPersistentListener(pauseBtn.onClick, gm.PauseGame);

        // Pause Panel (centered overlay)
        GameObject pausePanel = CreateOverlayPanel("PausePanel", canvasObj.transform, squareSprite);
        CreateUIText("PausedTitle", pausePanel.transform, "PAUSED", 64,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(500f, 90f),
            TextAnchor.MiddleCenter, Color.white);
        Button continueBtn = CreateButton("ContinueButton", pausePanel.transform, "CONTINUE",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(260f, 68f),
            new Color(0.18f, 0.55f, 0.95f, 1f), Color.white, 30, squareSprite);
        UnityEventTools.AddPersistentListener(continueBtn.onClick, gm.ResumeGame);
        Button pauseRestartBtn = CreateButton("RestartButton", pausePanel.transform, "RESTART",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -80f), new Vector2(260f, 68f),
            new Color(0.18f, 0.55f, 0.95f, 1f), Color.white, 30, squareSprite);
        UnityEventTools.AddPersistentListener(pauseRestartBtn.onClick, gm.RestartGame);
        pausePanel.SetActive(false);

        // Game Over Panel (centered overlay)
        GameObject gameOverPanel = CreateOverlayPanel("GameOverPanel", canvasObj.transform, squareSprite);
        CreateUIText("GameOverTitle", gameOverPanel.transform, "GAME OVER", 64,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(600f, 90f),
            TextAnchor.MiddleCenter, Color.white);
        Text finalScoreText = CreateUIText("TotalScoreText", gameOverPanel.transform, "Total score: 0", 42,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 35f), new Vector2(600f, 70f),
            TextAnchor.MiddleCenter, Color.white);
        Button gameOverRestartBtn = CreateButton("RestartButton", gameOverPanel.transform, "RESTART",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -65f), new Vector2(260f, 68f),
            new Color(0.18f, 0.55f, 0.95f, 1f), Color.white, 30, squareSprite);
        UnityEventTools.AddPersistentListener(gameOverRestartBtn.onClick, gm.RestartGame);
        gameOverPanel.SetActive(false);

        // Wire GameManager fields
        SerializedObject gmSO = new SerializedObject(gm);
        gmSO.FindProperty("spawner").objectReferenceValue = spawner;
        gmSO.FindProperty("paddle").objectReferenceValue = paddleCtrl;
        gmSO.FindProperty("scoreText").objectReferenceValue = scoreText;
        gmSO.FindProperty("pausePanel").objectReferenceValue = pausePanel;
        gmSO.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
        gmSO.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;

        SerializedProperty heartsProp = gmSO.FindProperty("heartIcons");
        heartsProp.arraySize = hearts.Length;
        for (int i = 0; i < hearts.Length; i++)
        {
            heartsProp.GetArrayElementAtIndex(i).objectReferenceValue = hearts[i];
        }
        gmSO.ApplyModifiedPropertiesWithoutUndo();

        string scenePath = "Assets/Scenes/SampleScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("GameSceneSetup: Built SampleScene.unity successfully.");
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/") ?? "Assets";
            string folder = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }

    private static Sprite LoadAsSprite(string assetPath, float pixelsPerUnit)
    {
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static GameObject CreateBallPrefab(Sprite circleSprite)
    {
        GameObject tempBall = new GameObject("Ball");
        tempBall.transform.localScale = new Vector3(0.85f, 0.85f, 1f);

        SpriteRenderer sr = tempBall.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        sr.color = new Color(0.95f, 0.18f, 0.18f, 1f);

        CircleCollider2D col = tempBall.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.48f;

        Rigidbody2D rb = tempBall.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        tempBall.AddComponent<FallingBall>();

        string prefabPath = "Assets/Prefabs/Ball.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tempBall, prefabPath);
        Object.DestroyImmediate(tempBall);
        return prefab;
    }

    private static GameObject CreateOverlayPanel(string name, Transform parent, Sprite bgSprite)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image img = panel.AddComponent<Image>();
        img.sprite = bgSprite;
        img.color = new Color(0f, 0f, 0f, 0.65f);
        return panel;
    }

    private static Text CreateUIText(
        string name, Transform parent, string text, int fontSize,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta,
        TextAnchor alignment, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Text uiText = obj.AddComponent<Text>();
        Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (builtinFont == null)
        {
            builtinFont = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
        }
        uiText.font = builtinFont;
        uiText.text = text;
        uiText.fontSize = fontSize;
        uiText.alignment = alignment;
        uiText.color = color;
        uiText.fontStyle = FontStyle.Bold;
        uiText.horizontalOverflow = HorizontalWrapMode.Overflow;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;
        return uiText;
    }

    private static Button CreateButton(
        string name, Transform parent, string label,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta,
        Color bgColor, Color textColor, int fontSize, Sprite bgSprite)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Image img = btnObj.AddComponent<Image>();
        img.sprite = bgSprite;
        img.color = bgColor;

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        CreateUIText("Label", btnObj.transform, label, fontSize,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            TextAnchor.MiddleCenter, textColor);

        return btn;
    }
}
