using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages score, lives (hearts), pause menu, and game-over state.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Gameplay References")]
    [SerializeField] private BallSpawner spawner;
    [SerializeField] private PaddleController paddle;
    [SerializeField] private CollectorBox collectorBox;

    [Header("UI References")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Image[] heartIcons;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text finalScoreText;

    private int score;
    private int lives;
    private bool isPaused;
    private bool isGameOver;

    private Font runtimeFont;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        runtimeFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (runtimeFont == null)
        {
            runtimeFont = Font.CreateDynamicFontFromOSFont("Arial", 48);
        }
        EnsureUIReady();
    }

    private void EnsureUIReady()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        // If SampleScene still has TMP components from an earlier build, replace them with UI.Text
        if (scoreText == null)
        {
            Transform st = canvas.transform.Find("ScoreText");
            if (st != null)
            {
                scoreText = ReplaceWithUIText(st.gameObject, "0", 72, TextAnchor.UpperRight);
            }
        }
        if (scoreText != null && scoreText.font == null)
        {
            scoreText.font = runtimeFont;
        }

        if (gameOverPanel != null && finalScoreText == null)
        {
            Transform ts = gameOverPanel.transform.Find("TotalScoreText");
            if (ts != null)
            {
                finalScoreText = ReplaceWithUIText(ts.gameObject, "Total score: 0", 42, TextAnchor.MiddleCenter);
            }
        }

        // Convert any remaining TextMeshProUGUI components (titles, buttons) to UI.Text
        foreach (Transform child in canvas.GetComponentsInChildren<Transform>(true))
        {
            foreach (Component c in child.GetComponents<Component>())
            {
                if (c != null && c.GetType().Name == "TextMeshProUGUI")
                {
                    var textProp = c.GetType().GetProperty("text");
                    string existing = textProp != null ? textProp.GetValue(c) as string : "";
                    int size = child.name.Contains("Title") ? 64 : (child.name == "ScoreText" ? 72 : 30);
                    ReplaceWithUIText(child.gameObject, existing ?? "", size, TextAnchor.MiddleCenter);
                    break;
                }
            }
        }

        // Ensure all UI.Text elements on the canvas have a valid font
        foreach (Text t in canvas.GetComponentsInChildren<Text>(true))
        {
            if (t.font == null) t.font = runtimeFont;
        }
    }

    private Text ReplaceWithUIText(GameObject target, string defaultText, int fontSize, TextAnchor alignment)
    {
        foreach (Component c in target.GetComponents<Component>())
        {
            if (c != null && c.GetType().Name.Contains("TextMeshPro"))
            {
                DestroyImmediate(c);
            }
        }
        Text uiText = target.GetComponent<Text>();
        if (uiText == null) uiText = target.AddComponent<Text>();
        uiText.font = runtimeFont;
        uiText.text = defaultText;
        uiText.fontSize = fontSize;
        uiText.alignment = alignment;
        uiText.color = Color.white;
        uiText.fontStyle = FontStyle.Bold;
        uiText.horizontalOverflow = HorizontalWrapMode.Overflow;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;
        return uiText;
    }

    private void Start()
    {
        StartNewGame();
    }

    private void Update()
    {
        if (isGameOver) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void StartNewGame()
    {
        score = 0;
        lives = heartIcons != null && heartIcons.Length > 0 ? heartIcons.Length : 3;
        isPaused = false;
        isGameOver = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (spawner != null)
        {
            spawner.ClearAllBalls();
            spawner.SetSpawning(true);
        }

        if (paddle != null)
        {
            paddle.ResetPosition();
        }
        if (collectorBox != null)
        {
            collectorBox.ResetPosition();
        }

        UpdateScoreUI();
        UpdateLivesUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreUI();
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        lives = Mathf.Max(0, lives - 1);
        UpdateLivesUI();

        if (lives <= 0)
        {
            TriggerGameOver();
        }
    }

    public void PauseGame()
    {
        if (isGameOver) return;
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (isGameOver) return;
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void RestartGame()
    {
        StartNewGame();
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (spawner != null) spawner.SetSpawning(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        if (finalScoreText != null)
        {
            finalScoreText.text = $"Total score: {score}";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    private void UpdateLivesUI()
    {
        if (heartIcons == null) return;

        for (int i = 0; i < heartIcons.Length; i++)
        {
            if (heartIcons[i] != null)
            {
                heartIcons[i].enabled = i < lives;
            }
        }
    }
}
