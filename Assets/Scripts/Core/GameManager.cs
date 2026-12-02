using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header ("Game State")]
    public bool gameRunning = true;

    [Header ("UI")]
    public GameObject gameOverPanel;

    [Header("Run Statistics")]
    public int enemiesDefeated;
    public int bossesDefeated;
    public float damageDealt;
    public float damageReceived;
    public int xpCollected;
    public int highestWave;
    public int elitesDefeated;

    [Header("Statistics UI")]
    public GameTimer gameTimer;
    public TMP_Text runStatisticsText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
          Destroy(gameObject);  
        }
    }

    private void Start()
    {
        //If restarted makes game run
        Time.timeScale = 1f;
        gameRunning = true;

        //Hide Game Over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (gameTimer == null)
    {
        gameTimer = FindFirstObjectByType<GameTimer>();
    }
    }

    public void GameOver()
    {
        if (!gameRunning)
            return;
        
        gameRunning = false;
        Debug.Log("Game Over");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void RecordEnemyDefeated(bool isBoss, bool isElite)
    {
        if (isBoss)
        {
            bossesDefeated++;
        }
        else
        {
            enemiesDefeated++;
        }

        if (isElite)
        {
            elitesDefeated++;
        }
    }

    public void RecordDamageDealt(float damage)
    {
        damageDealt += damage;
    }

    public void RecordDamageReceived(float damage)
    {
        damageReceived += damage;
    }

    public void RecordXPCollected(int amount)
    {
        xpCollected += amount;
    }

    public void RecordWave(int wave)
    {
        highestWave = Mathf.Max(highestWave, wave);
    }
}