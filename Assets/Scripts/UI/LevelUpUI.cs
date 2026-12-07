using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class LevelUpUI : MonoBehaviour
{
    [Header ("Panel")]
    public GameObject levelUpPanel;
    
    [Header ("Buttons")]
    public Button button1;
    public Button button2;
    public Button button3;

    [Header ("Button Text")]
    public TMP_Text button1Name;
    public TMP_Text button1Description;

    public TMP_Text button2Name;
    public TMP_Text button2Description;

    public TMP_Text button3Name;
    public TMP_Text button3Description;

    [Header("Upgrade Ban Buttons")]
    public Button banButton1;
    public Button banButton2;
    public Button banButton3;

    public TMP_Text banTokenText;

    private HashSet<int> bannedUpgradeTypes =
        new HashSet<int>();

    private List<UpgradeData> availableUpgrades =
        new List<UpgradeData>();

    private UpgradeData[] upgrades =
    {
        // SPEED
        new UpgradeData(
            "SPEED +FLAT",
            "Increase maximum ship speed by 1",
            0
        ),

        new UpgradeData(
            "SPEED +%",
            "Increase maximum ship speed by 10%",
            1
        ),

        // UNIVERSAL DAMAGE
        new UpgradeData(
            "DAMAGE +FLAT",
            "Increase HE, AP, and torpedo damage by 20",
            2
        ),

        new UpgradeData(
            "DAMAGE +%",
            "Increase HE, AP, and torpedo damage by 5%",
            3
        ),

        // UNIVERSAL RELOAD
        new UpgradeData(
            "RELOAD +FLAT",
            "Reduce main battery and torpedo reload time by 0.05 seconds",
            4
        ),

        new UpgradeData(
            "RELOAD +%",
            "Reduce main battery and torpedo reload time by 5%",
            5
        ),

        // HEALTH
        new UpgradeData(
            "HEALTH +FLAT",
            "Increase maximum health by 100",
            6
        ),

        new UpgradeData(
            "HEALTH +%",
            "Increase maximum health by 5%",
            7
        ),

        // HE DAMAGE
        new UpgradeData(
            "HE DAMAGE +FLAT",
            "Increase HE shell damage by 15",
            8
        ),

        new UpgradeData(
            "HE DAMAGE +%",
            "Increase HE shell damage by 5%",
            9
        ),

        // AP DAMAGE
        new UpgradeData(
            "AP DAMAGE +FLAT",
            "Increase AP shell damage by 15",
            10
        ),

        new UpgradeData(
            "AP DAMAGE +%",
            "Increase AP shell damage by 5%",
            11
        ),

        // TORPEDO DAMAGE
        new UpgradeData(
            "TORPEDO DAMAGE +FLAT",
            "Increase torpedo damage by 15",
            12
        ),

        new UpgradeData(
            "TORPEDO DAMAGE +%",
            "Increase torpedo damage by 5%",
            13
        ),

        // AP PENETRATION
        new UpgradeData(
            "AP PENETRATION +FLAT",
            "Increase AP penetration by 5",
            14
        ),

        new UpgradeData(
            "AP PENETRATION +%",
            "Increase AP penetration by 5%",
            15
        ),

        // ARMOR
        new UpgradeData(
            "ARMOR +FLAT",
            "Increase armor by 10",
            16
        ),

        new UpgradeData(
            "ARMOR +%",
            "Increase armor by 5%",
            17
        ),

        // MAIN BATTERY RELOAD
        new UpgradeData(
            "MAIN RELOAD +FLAT",
            "Reduce main battery reload time by 0.05 seconds",
            18
        ),

        new UpgradeData(
            "MAIN RELOAD +%",
            "Reduce main battery reload time by 5%",
            19
        ),

        // TORPEDO RELOAD
        new UpgradeData(
            "TORPEDO RELOAD +FLAT",
            "Reduce torpedo reload time by 0.05 seconds",
            20
        ),

        new UpgradeData(
            "TORPEDO RELOAD +%",
            "Reduce torpedo reload time by 5%",
            21
        ),

        // REPAIR 
        new UpgradeData(
            "SHIP REPAIR +Flat",
            "Repair ship +100 HP",
            22
        ),

        new UpgradeData(
            "SHIP REPAIR +Half",
            "Repair half of max ship HP",
            23
        ),

        new UpgradeData(
            "SHIP REPAIR +FULL",
            "Repair ship Full HP",
            24
        ),

        new UpgradeData(
            "SMOKE DURATION",
            "Increase smoke duration by 1 second",
            25
        ),

        new UpgradeData(
            "SMOKE COOLDOWN",
            "Reduce smoke cooldown by 1 seconds",
            26
        ),

        new UpgradeData(
            "REPAIR AMOUNT",
            "Increase repair amount by 5% of max HP",
            27
        ),
        new UpgradeData(
            "REPAIR COOLDOWN",
            "Reduce repair cooldown by 1.5 seconds",
            28
        ),

        // MAIN BATTERY RANGE
        new UpgradeData(
            "MAIN RANGE +FLAT",
            "Increase main battery range by 5",
            29
        ),

        new UpgradeData(
            "MAIN RANGE +%",
            "Increase main battery range by 10%",
            30
        ),

        // SHELL SPEED
        new UpgradeData(
            "SHELL SPEED +FLAT",
            "Increase shell speed by 3",
            31
        ),

        new UpgradeData(
            "SHELL SPEED +%",
            "Increase shell speed by 10%",
            32
        ),

        // TORPEDO RANGE
        new UpgradeData(
            "TORPEDO RANGE +FLAT",
            "Increase torpedo range by 5",
            33
        ),

        new UpgradeData(
            "TORPEDO RANGE +%",
            "Increase torpedo range by 10%",
            34
        ),

        // TORPEDO SPEED
        new UpgradeData(
            "TORPEDO SPEED +FLAT",
            "Increase torpedo speed by 3",
            35
        ),

        new UpgradeData(
            "TORPEDO SPEED +%",
            "Increase torpedo speed by 10%",
            36
        ),

        // TORPEDO PROTECTION
        new UpgradeData(
            "TORPEDO PROTECTION",
            "Reduce torpedo damage taken by 5 percentage points",
            37
        ),

        // CRITICAL
        new UpgradeData(
            "AP CRITICAL CHANCE",
            "Increase AP critical hit chance by 5%",
            38
        ),

        new UpgradeData(
            "AP CRITICAL DAMAGE",
            "Increase AP critical damage multiplier by 0.25x",
            39
        ),

        new UpgradeData(
            "XP MULTIPLIER",
            "Increase XP gained by 10%. Maximum multiplier: 2x",
            40
        ),

        new UpgradeData(
            "ROTATION SPEED",
            "Increase gun and torpedo launcher rotation speed by 10% of original speed. Maximum: 360 degrees/second",
            41
        ),

        new UpgradeData(
            "TURNING SPEED",
            "Increase ship turning speed by 10% of original speed",
            42
        )
    };

    private UpgradeData choice1;
    private UpgradeData choice2;
    private UpgradeData choice3;
    private ShipAbilities abilities;

    private void Start()
    {
        levelUpPanel.SetActive(false);
        UpdateBanButtons();
    }

    public void ShowLevelUp()
    {
        GenerateChoices();

        levelUpPanel.SetActive(true);

        UpdateBanTokenText();
        UpdateBanButtons();

        if (GameAudioSFX.Instance != null)
        {
            GameAudioSFX.Instance.PlayLevelUp();
        }

        Time.timeScale = 0f;

        Debug.Log("Level up panel opened");
    }

    private void GenerateChoices()
    {
        availableUpgrades.Clear();

        if (UpgradeManager.Instance == null)
        {
            return;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("LevelUpUI: Player not found.");
            return;
        }

        abilities = player.GetComponent<ShipAbilities>();

        Weapon weapon =
            player.GetComponentInChildren<Weapon>();

        // Speed
        if (UpgradeManager.Instance.CanUpgradeSpeed())
        {
            availableUpgrades.Add(upgrades[0]);
            availableUpgrades.Add(upgrades[1]);
        }

        // Universal Damage
        availableUpgrades.Add(upgrades[2]);
        availableUpgrades.Add(upgrades[3]);

        // Universal Reload
        availableUpgrades.Add(upgrades[4]);
        availableUpgrades.Add(upgrades[5]);

        // Health
        if (UpgradeManager.Instance.CanUpgradeHealth())
        {
            availableUpgrades.Add(upgrades[6]);
            availableUpgrades.Add(upgrades[7]);
        }

        // HE Damage
        availableUpgrades.Add(upgrades[8]);
        availableUpgrades.Add(upgrades[9]);

        // AP Damage
        availableUpgrades.Add(upgrades[10]);
        availableUpgrades.Add(upgrades[11]);

        // AP penetration
        availableUpgrades.Add(upgrades[14]);
        availableUpgrades.Add(upgrades[15]);

        // AP Critical Hits
        if (UpgradeManager.Instance.CanUpgradeAPCriticalChance())
        {
            availableUpgrades.Add(upgrades[38]);
        }

        if (UpgradeManager.Instance.CanUpgradeAPCriticalDamage())
        {
            availableUpgrades.Add(upgrades[39]);
        }

        // Armor
        if (UpgradeManager.Instance.CanUpgradeArmor())
        {
            availableUpgrades.Add(upgrades[16]);
            availableUpgrades.Add(upgrades[17]);
        }

        if (UpgradeManager.Instance.CanUpgradeTorpedoProtection())
        {
            availableUpgrades.Add(upgrades[37]);
        }

        // Main battery reload
        availableUpgrades.Add(upgrades[18]);
        availableUpgrades.Add(upgrades[19]);

        // Main battery range
        if (UpgradeManager.Instance.CanUpgradeGunRange())
        {
            availableUpgrades.Add(upgrades[29]);
            availableUpgrades.Add(upgrades[30]);
        }

        // Shell speed
        if (UpgradeManager.Instance.CanUpgradeShellSpeed())
        {
            availableUpgrades.Add(upgrades[31]);
            availableUpgrades.Add(upgrades[32]);
        }

        // Universal Repair upgrades
        availableUpgrades.Add(upgrades[22]);
        availableUpgrades.Add(upgrades[23]);
        availableUpgrades.Add(upgrades[24]);

        // Destroyer / Cruiser only
        bool hasTorpedoes =
            weapon != null &&
            weapon.torpedoPrefab != null;

        if (hasTorpedoes)
        {
            // Torpedo damage
            availableUpgrades.Add(upgrades[12]);
            availableUpgrades.Add(upgrades[13]);

            // Torpedo reload
            availableUpgrades.Add(upgrades[20]);
            availableUpgrades.Add(upgrades[21]);

            // Torpedo range
            if (UpgradeManager.Instance.CanUpgradeTorpedoRange())
            {
                availableUpgrades.Add(upgrades[33]);
                availableUpgrades.Add(upgrades[34]);
            }

            // Torpedo speed
            if (UpgradeManager.Instance.CanUpgradeTorpedoSpeed())
            {
                availableUpgrades.Add(upgrades[35]);
                availableUpgrades.Add(upgrades[36]);
            }
        }

        // Destroyer / Cruiser only
        if (abilities != null && abilities.hasSmoke)
        {
            if (abilities.smokeDuration < 15f)
            {
                availableUpgrades.Add(upgrades[25]);
            }

            if (abilities.smokeCooldown > 10f)
            {
                availableUpgrades.Add(upgrades[26]);
            }
        }

        // Cruiser / Battleship only
        if (abilities != null && abilities.hasRepair)
        {
            if (abilities.repairPercent < 0.75f)
            {
                availableUpgrades.Add(upgrades[27]);
            }

            if (abilities.repairCooldown > 45f)
            {
                availableUpgrades.Add(upgrades[28]);
            }
        }

        // Rotation Speed
        if (UpgradeManager.Instance.CanUpgradeRotationSpeed())
        {
            availableUpgrades.Add(upgrades[41]);
        }

        // Turning Speed
        if (UpgradeManager.Instance.CanUpgradeTurnSpeed())
        {
            availableUpgrades.Add(upgrades[42]);
        }

        // XP Multiplier
        if (UpgradeManager.Instance.CanUpgradeXPMultiplier())
        {
            availableUpgrades.Add(upgrades[40]);
        }

        // Remove upgrades banned during this run.
        availableUpgrades.RemoveAll(
            upgrade => bannedUpgradeTypes.Contains(upgrade.upgradeType)
        );

        // Safety check
        if (availableUpgrades.Count < 3)
        {
            Debug.LogWarning(
                "LevelUpUI: Fewer than 3 upgrades are available."
            );

            return;
        }

        // Pick 3 unique choices
        choice1 = availableUpgrades[
            Random.Range(0, availableUpgrades.Count)
        ];

        do
        {
            choice2 = availableUpgrades[
                Random.Range(0, availableUpgrades.Count)
            ];
        }
        while (choice2 == choice1);

        do
        {
            choice3 = availableUpgrades[
                Random.Range(0, availableUpgrades.Count)
            ];
        }
        while (
            choice3 == choice1 ||
            choice3 == choice2
        );

        DisplayUpgrade(
            choice1,
            button1Name,
            button1Description
        );

        DisplayUpgrade(
            choice2,
            button2Name,
            button2Description
        );

        DisplayUpgrade(
            choice3,
            button3Name,
            button3Description
        );
    }

    private void DisplayUpgrade(
        UpgradeData upgrade,
        TMP_Text nameText,
        TMP_Text descriptionText
    )
    {
        nameText.text = upgrade.upgradeName;
        descriptionText.text = upgrade.description;
    }

    public void SelectButton1()
    {
        ApplyUpgrade(choice1);
    }

    public void SelectButton2()
    {
        ApplyUpgrade(choice2);
    }

    public void SelectButton3()
    {
        ApplyUpgrade(choice3);
    }

    private void ApplyUpgrade(UpgradeData upgrade)
    {
        if (GameAudioSFX.Instance != null)
        {
            GameAudioSFX.Instance.PlayUpgradeClick();
        }

        Debug.Log("Selected upgrade: " + upgrade.upgradeName);

        if (UpgradeManager.Instance == null)
        {
            Debug.LogWarning("UpgradeManager not found.");
            HideLevelUp();
            return;
        }

        switch (upgrade.upgradeType)
        {
            // SPEED
            case 0:
                UpgradeManager.Instance.UpgradeSpeedFlat();
                break;

            case 1:
                UpgradeManager.Instance.UpgradeSpeedPercent();
                break;

            // UNIVERSAL DAMAGE
            case 2:
                UpgradeManager.Instance.UpgradeDamageFlat();
                break;

            case 3:
                UpgradeManager.Instance.UpgradeDamagePercent();
                break;

            // UNIVERSAL RELOAD
            case 4:
                UpgradeManager.Instance.UpgradeReloadFlat();
                break;

            case 5:
                UpgradeManager.Instance.UpgradeReloadPercent();
                break;

            // HEALTH
            case 6:
                UpgradeManager.Instance.UpgradeHealthFlat();
                break;

            case 7:
                UpgradeManager.Instance.UpgradeHealthPercent();
                break;

            // HE DAMAGE
            case 8:
                UpgradeManager.Instance.UpgradeHEDamageFlat();
                break;

            case 9:
                UpgradeManager.Instance.UpgradeHEDamagePercent();
                break;

            // AP DAMAGE
            case 10:
                UpgradeManager.Instance.UpgradeAPDamageFlat();
                break;

            case 11:
                UpgradeManager.Instance.UpgradeAPDamagePercent();
                break;

            // TORPEDO DAMAGE
            case 12:
                UpgradeManager.Instance.UpgradeTorpedoDamageFlat();
                break;

            case 13:
                UpgradeManager.Instance.UpgradeTorpedoDamagePercent();
                break;

            // AP PENETRATION
            case 14:
                UpgradeManager.Instance.UpgradeAPPenetrationFlat();
                break;

            case 15:
                UpgradeManager.Instance.UpgradeAPPenetrationPercent();
                break;

            // ARMOR
            case 16:
                UpgradeManager.Instance.UpgradeArmorFlat();
                break;

            case 17:
                UpgradeManager.Instance.UpgradeArmorPercent();
                break;

            // MAIN BATTERY RELOAD
            case 18:
                UpgradeManager.Instance.UpgradeWeaponReloadFlat();
                break;

            case 19:
                UpgradeManager.Instance.UpgradeWeaponReloadPercent();
                break;

            // TORPEDO RELOAD
            case 20:
                UpgradeManager.Instance.UpgradeTorpedoReloadFlat();
                break;

            case 21:
                UpgradeManager.Instance.UpgradeTorpedoReloadPercent();
                break;

            // REPAIR
            case 22:
                UpgradeManager.Instance.RepairFlat();
                break;

            case 23:
                UpgradeManager.Instance.RepairHalf();
                break;
            
            case 24:
                UpgradeManager.Instance.RepairFull();
                break;

            // SMOKE
            case 25:
                UpgradeManager.Instance.UpgradeSmokeDuration();
                break;

            case 26:
                UpgradeManager.Instance.UpgradeSmokeCooldown();
                break;

            // REPAIR
            case 27:
                UpgradeManager.Instance.UpgradeRepairAmount();
                break;

            case 28:
                UpgradeManager.Instance.UpgradeRepairCooldown();
                break;

            // MAIN BATTERY RANGE
            case 29:
                UpgradeManager.Instance.UpgradeGunRangeFlat();
                break;

            case 30:
                UpgradeManager.Instance.UpgradeGunRangePercent();
                break;

            // SHELL SPEED
            case 31:
                UpgradeManager.Instance.UpgradeShellSpeedFlat();
                break;

            case 32:
                UpgradeManager.Instance.UpgradeShellSpeedPercent();
                break;

            // TORPEDO RANGE
            case 33:
                UpgradeManager.Instance.UpgradeTorpedoRangeFlat();
                break;

            case 34:
                UpgradeManager.Instance.UpgradeTorpedoRangePercent();
                break;

            // TORPEDO SPEED
            case 35:
                UpgradeManager.Instance.UpgradeTorpedoSpeedFlat();
                break;

            case 36:
                UpgradeManager.Instance.UpgradeTorpedoSpeedPercent();
                break;

            case 37:
                UpgradeManager.Instance.UpgradeTorpedoProtection();
                break;

            case 38:
                UpgradeManager.Instance.UpgradeAPCriticalChance();
                break;

            case 39:
                UpgradeManager.Instance.UpgradeAPCriticalDamage();
                break;

            case 40:
                UpgradeManager.Instance.UpgradeXPMultiplier();
                break;

            case 41:
                UpgradeManager.Instance.UpgradeRotationSpeed();
                break;

            case 42:
                UpgradeManager.Instance.UpgradeTurnSpeed();
                break;
        }

        levelUpPanel.SetActive(false);

        if (ExperienceManager.Instance != null)
        {
            ExperienceManager.Instance.CompleteLevelUpChoice();
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void HideLevelUp()
    {
        levelUpPanel.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Level up panel closed");
    }
    
    public void BanChoice(int choiceNumber)
    {
        if (ExperienceManager.Instance == null)
            return;

        UpgradeData selectedUpgrade = null;

        if (choiceNumber == 1)
            selectedUpgrade = choice1;
        else if (choiceNumber == 2)
            selectedUpgrade = choice2;
        else if (choiceNumber == 3)
            selectedUpgrade = choice3;
        else
            return;

        if (selectedUpgrade == null)
            return;

        if (bannedUpgradeTypes.Contains(selectedUpgrade.upgradeType))
            return;

        // Need at least one replacement.
        if (availableUpgrades.Count <= 3)
            return;

        // Spend token only after validation.
        if (!ExperienceManager.Instance.TrySpendBanToken())
            return;

        int bannedType = selectedUpgrade.upgradeType;

        bannedUpgradeTypes.Add(bannedType);

        availableUpgrades.RemoveAll(
            upgrade => upgrade.upgradeType == bannedType
        );

        ReplaceBannedChoice(choiceNumber);

        UpdateBanTokenText();
        UpdateBanButtons();

        if (GameAudioSFX.Instance != null)
        {
            GameAudioSFX.Instance.PlayUpgradeClick();
        }

        Debug.Log("Banned upgrade: " + selectedUpgrade.upgradeName);
    }

    private void UpdateBanButtons()
    {
        int tokens = ExperienceManager.Instance != null
            ? ExperienceManager.Instance.BanTokens
            : 0;

        bool canBan = tokens > 0 && availableUpgrades.Count > 3;

        if (banButton1 != null)
            banButton1.interactable = canBan;

        if (banButton2 != null)
            banButton2.interactable = canBan;

        if (banButton3 != null)
            banButton3.interactable = canBan;
    }

    private void ReplaceBannedChoice(int choiceNumber)
    {
        UpgradeData otherChoice1 = null;
        UpgradeData otherChoice2 = null;

        if (choiceNumber == 1)
        {
            otherChoice1 = choice2;
            otherChoice2 = choice3;
        }
        else if (choiceNumber == 2)
        {
            otherChoice1 = choice1;
            otherChoice2 = choice3;
        }
        else if (choiceNumber == 3)
        {
            otherChoice1 = choice1;
            otherChoice2 = choice2;
        }

        List<UpgradeData> replacements =
            new List<UpgradeData>();

        foreach (UpgradeData upgrade in availableUpgrades)
        {
            if (upgrade.upgradeType == otherChoice1.upgradeType)
                continue;

            if (upgrade.upgradeType == otherChoice2.upgradeType)
                continue;

            replacements.Add(upgrade);
        }

        if (replacements.Count == 0)
        {
            Debug.LogWarning("No replacement upgrades available.");
            return;
        }

        UpgradeData replacement =
            replacements[Random.Range(0, replacements.Count)];

        if (choiceNumber == 1)
        {
            choice1 = replacement;

            DisplayUpgrade(
                choice1,
                button1Name,
                button1Description
            );
        }
        else if (choiceNumber == 2)
        {
            choice2 = replacement;

            DisplayUpgrade(
                choice2,
                button2Name,
                button2Description
            );
        }
        else if (choiceNumber == 3)
        {
            choice3 = replacement;

            DisplayUpgrade(
                choice3,
                button3Name,
                button3Description
            );
        }
    }

    private void UpdateBanTokenText()
    {
        if (banTokenText == null)
            return;

        int tokens = ExperienceManager.Instance != null
            ? ExperienceManager.Instance.BanTokens
            : 0;

        banTokenText.text = "BAN TOKENS: " + tokens + "/10";
    }

}

[System.Serializable]
public class UpgradeData
{
    public string upgradeName;
    public string description;
    public int upgradeType;

    public UpgradeData(
        string name,
        string descriptionText,
        int type
    )
    {
        upgradeName = name;
        description = descriptionText;
        upgradeType = type;
    }
}