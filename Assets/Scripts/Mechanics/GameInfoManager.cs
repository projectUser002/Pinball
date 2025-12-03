// GameInfoManager.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameInfoManager : MonoBehaviour
{
    private static GameInfoManager _instance;
    public static GameInfoManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameInfoManager>();
                if (_instance == null)
                {
                    GameObject obj = new GameObject("GameInfoManager");
                    _instance = obj.AddComponent<GameInfoManager>();
                    DontDestroyOnLoad(obj);
                }
            }
            return _instance;
        }
    }

    [Header("Game Settings")]
    [SerializeField] private int maxBalls = 3;
    [SerializeField] private int startingBalls = 3;
    [SerializeField] private Vector3 ballSpawnPosition = new Vector3(0, 0.5f, 0);
    [SerializeField] private GameObject ballPrefab;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI ballsText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip ballSpawnSound;

    private int currentScore = 0;
    private int ballsRemaining;
    private int highScore = 0;
    private bool isGameActive = true;
    private bool ballInPlay = false;
    private GameObject currentBall;
    private AudioSource audioSource;

    public int CurrentScore => currentScore;
    public int BallsRemaining => ballsRemaining;
    public bool IsGameActive => isGameActive;
    public bool BallInPlay => ballInPlay;

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    void Start()
    {
        InitializeGame();
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
        if (!isGameActive && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindUIReferences();
        UpdateUI();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(!isGameActive);
        }
    }

    private void FindUIReferences()
    {
        gameOverPanel.SetActive(false);
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(RestartGame);
    }

    public void InitializeGame()
    {
        currentScore = 0;
        ballsRemaining = startingBalls;
        isGameActive = true;
        ballInPlay = false;
        SpawnNewBall();

        UpdateUI();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public GameObject SpawnNewBall(Vector3 spawnPosition)
    {
        if (ballPrefab == null)
        {
            Debug.LogError("Ball prefab is not assigned!");
            return null;
        }

        if (ballInPlay)
        {
            Debug.LogWarning("Cannot spawn new ball - ball is already in play!");
            return null;
        }

        if (ballsRemaining <= 0)
        {
            Debug.LogWarning("No balls remaining!");
            return null;
        }

        currentBall = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
        ballInPlay = true;
        ballsRemaining--;
        UpdateUI();
        if (audioSource != null && ballSpawnSound != null)
        {
            audioSource.PlayOneShot(ballSpawnSound);
        }

        return currentBall;
    }
    public GameObject SpawnNewBall()
    {
        return SpawnNewBall(ballSpawnPosition);
    }
    public void AddScore(int points)
    {
        if (!isGameActive) return;

        currentScore += points;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateUI();

        if (audioSource != null && scoreSound != null)
        {
            audioSource.pitch = 1f + Mathf.Clamp(points / 100f, 0f, 0.5f);
            audioSource.PlayOneShot(scoreSound);
        }
    }

    public void SubtractScore(int points)
    {
        currentScore = Mathf.Max(0, currentScore - points);
        UpdateUI();
    }

    public void BallLost()
    {
        ballInPlay = false;
        if (ballsRemaining <= 0)
        {
            GameOver();
        }
        else
        {
            SpawnNewBall();
        }
        UpdateUI();
    }

    public void ResetBallInPlay()
    {
        ballInPlay = false;
        if (currentBall != null)
        {
            Destroy(currentBall);
            currentBall = null;
        }
    }

    public bool CanSpawnNewBall()
    {
        return isGameActive && !ballInPlay && ballsRemaining > 0;
    }

    private void GameOver()
    {
        isGameActive = false;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {currentScore}";
            }
        }
        if (audioSource != null && gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }

        Debug.Log("Game Over! Final Score: " + currentScore);
    }
    public void RestartGame()
    {
        ResetBallInPlay();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Destroy(this.gameObject);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
        }

        if (ballsText != null)
        {
            ballsText.text = $"Balls: {ballsRemaining}";
        }
    }

    public void SetBallPrefab(GameObject newPrefab)
    {
        ballPrefab = newPrefab;
    }

    public void SaveGame()
    {
        PlayerPrefs.SetInt("SavedScore", currentScore);
        PlayerPrefs.SetInt("SavedBalls", ballsRemaining);
        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        currentScore = PlayerPrefs.GetInt("SavedScore", 0);
        ballsRemaining = PlayerPrefs.GetInt("SavedBalls", startingBalls);
        UpdateUI();
    }
}