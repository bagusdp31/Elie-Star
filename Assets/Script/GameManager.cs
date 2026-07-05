using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Score")]
    public int score = 0;
    public int targetScore = 100;
    public TextMeshProUGUI scoreText;

    [Header("Lives")]
    public int lives = 3;
    public TextMeshProUGUI livesText;

    [Header("Player")]
    public PlayerController playerController;

    [Header("Spawner")]
    public FallingSpawner fallingSpawner;

    [Header("UI")]
    public GameObject restartButton;
    public GameObject gameOverText;
    public GameObject winText;

    [Header("Level")]
    public int currentLevel = 1;
    public TextMeshProUGUI levelText;

    private bool hasTransformed = false;
    private bool isGameEnded = false;

    public bool IsGameOver
    {
        get { return isGameEnded; }
    }

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        UpdateScoreText();
        UpdateLivesText();
        UpdateLevelText();

        if (restartButton != null)
            restartButton.SetActive(false);

        if (gameOverText != null)
            gameOverText.SetActive(false);

        if (winText != null)
            winText.SetActive(false);

        if (fallingSpawner != null)
            fallingSpawner.SetDifficulty(currentLevel);
    }

    public void AddScore(int amount)
    {
        if (isGameEnded) return;

        score += amount;

        if (score > targetScore)
        {
            score = targetScore;
        }

        UpdateScoreText();
        UpdateDifficulty();

        if (score >= targetScore && !hasTransformed)
        {
            hasTransformed = true;

            if (playerController != null)
            {
                playerController.ChangeToEliesWand();
            }

            WinGame();
        }
    }

    public void ReduceLife(int amount)
    {
        if (isGameEnded) return;

        lives -= amount;

        if (lives < 0)
        {
            lives = 0;
        }

        UpdateLivesText();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateDifficulty()
    {
        int newLevel = 1;

        if (score >= 80)
        {
            newLevel = 5;
        }
        else if (score >= 60)
        {
            newLevel = 4;
        }
        else if (score >= 40)
        {
            newLevel = 3;
        }
        else if (score >= 20)
        {
            newLevel = 2;
        }

        if (newLevel != currentLevel)
        {
            currentLevel = newLevel;

            if (fallingSpawner != null)
            {
                fallingSpawner.SetDifficulty(currentLevel);
            }

            UpdateLevelText();
        }
    }

    void WinGame()
    {
        isGameEnded = true;

        if (winText != null)
            winText.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);
    }

    void GameOver()
    {
        isGameEnded = true;

        if (gameOverText != null)
            gameOverText.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score + " / " + targetScore;
        }
    }

    void UpdateLivesText()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }
    }

    void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = "Level: " + currentLevel;
        }
    }
}