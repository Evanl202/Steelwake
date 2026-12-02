using UnityEngine;

public class ExperienceManager : MonoBehaviour
{
    public static ExperienceManager Instance;

    [Header("Experience")]
    public int currentLevel = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100;
    public float xpMultiplier = 1f;

    [Header("Level Up UI")]
    public LevelUpUI levelUpUI;

    [Header("Upgrade Bans")]
    [SerializeField] private int banTokens = 0;
    [SerializeField] private int completedLevelUpChoices = 0;

    private const int MAX_BAN_TOKENS = 10;
    private const int LEVEL_UPS_PER_TOKEN = 3;

    public int BanTokens => banTokens;

    private int pendingLevelUps = 0;
    private bool isProcessingLevelUps = false;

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
        // A newly loaded gameplay scene starts a fresh run.
        banTokens = 0;
        completedLevelUpChoices = 0;
    }

    public int AddXP(int amount)
    {
        int finalXP = Mathf.RoundToInt(amount * xpMultiplier);

        currentXP += finalXP;

        Debug.Log(
            "Gained: " + finalXP +
            " XP (Multiplier: " + xpMultiplier + "x). Total XP: " +
            currentXP + "/" + xpToNextLevel
        );

        CheckLevel();

        return finalXP;
    }

    public void CheckLevel()
    {
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            currentLevel++;

            xpToNextLevel = Mathf.RoundToInt(
                xpToNextLevel * 1.5f
            );

            pendingLevelUps++;

            Debug.Log(
                "LEVEL UP! Current Level: " + currentLevel
            );
        }

        ProcessNextLevelUp();
    }

    public void ProcessNextLevelUp()
    {
        if (isProcessingLevelUps || pendingLevelUps <= 0)
            return;

        if (levelUpUI == null)
        {
            Debug.LogWarning("ExperienceManager has no LevelUpUI assigned");
            return;
        }

        isProcessingLevelUps = true;
        levelUpUI.ShowLevelUp();
    }

    public bool TrySpendBanToken()
    {
        if (banTokens <= 0)
            return false;

        banTokens--;
        return true;
    }

    public void CompleteLevelUpChoice()
    {
        pendingLevelUps--;
        isProcessingLevelUps = false;

        completedLevelUpChoices++;

        if (completedLevelUpChoices % LEVEL_UPS_PER_TOKEN == 0)
        {
            if (banTokens < MAX_BAN_TOKENS)
            {
                banTokens++;

                Debug.Log(
                    "Earned an upgrade ban token! Tokens: " +
                    banTokens + "/" + MAX_BAN_TOKENS
                );
            }
            else
            {
                Debug.Log("Ban token reward discarded. Maximum reached.");
            }
        }

        if (pendingLevelUps > 0)
        {
            ProcessNextLevelUp();
        }
        else
        {
            if (GameManager.Instance != null &&
                GameManager.Instance.gameRunning)
            {
                Time.timeScale = 1f;
            }
        }
    }
}
