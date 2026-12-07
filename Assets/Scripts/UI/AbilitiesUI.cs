using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityUI : MonoBehaviour
{
    [System.Serializable]
    public class AbilityIcon
    {
        public GameObject panel;
        public Image cooldownRadial;
        public TMP_Text timer;
    }

    [Header("Ability Icons")]
    public AbilityIcon smoke = new AbilityIcon();
    public AbilityIcon repair = new AbilityIcon();
    public AbilityIcon repairParty = new AbilityIcon();

    [Header("Status Icons")]
    public GameObject firePanel;
    public TMP_Text fireTimer;

    public GameObject floodingPanel;
    public TMP_Text floodingTimer;

    private ShipAbilities playerAbilities;
    private ShipFire playerFire;
    private ShipFlooding playerFlooding;

    private void Start()
    {
        Invoke(nameof(FindPlayer), 0.1f);
    }

    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        playerAbilities = player.GetComponent<ShipAbilities>();
        playerFire = player.GetComponent<ShipFire>();
        playerFlooding = player.GetComponent<ShipFlooding>();

        UpdateAbilityVisibility();
    }

    private void Update()
    {
        if (playerAbilities != null)
        {
            UpdateSmokeUI();
            UpdateRepairUI();
            UpdateRepairPartyUI();
        }

        UpdateFireUI();
        UpdateFloodingUI();
    }

    private void UpdateAbilityVisibility()
    {
        if (playerAbilities == null)
            return;

        if (smoke != null && smoke.panel != null)
            smoke.panel.SetActive(playerAbilities.hasSmoke);

        if (repair != null && repair.panel != null)
            repair.panel.SetActive(playerAbilities.hasRepair);

        if (repairParty != null && repairParty.panel != null)
            repairParty.panel.SetActive(playerAbilities.hasRepairParty);
    }

    private void UpdateSmokeUI()
    {
        if (!playerAbilities.hasSmoke)
            return;

        if (playerAbilities.IsInSmoke)
        {
            float remaining =
                playerAbilities.GetSmokeDurationRemaining();

            SetAbilityDisplay(
                smoke,
                remaining,
                playerAbilities.smokeDuration,
                remaining.ToString("F1")
            );
        }
        else
        {
            float remaining =
                playerAbilities.GetSmokeCooldownRemaining();

            SetAbilityDisplay(
                smoke,
                remaining,
                playerAbilities.smokeCooldown,
                remaining > 0f ? remaining.ToString("F1") : "F"
            );
        }
    }

    private void UpdateRepairUI()
    {
        if (!playerAbilities.hasRepair)
            return;

        float remaining =
            playerAbilities.GetRepairCooldownRemaining();

        SetAbilityDisplay(
            repair,
            remaining,
            playerAbilities.repairCooldown,
            remaining > 0f ? remaining.ToString("F1") : "E"
        );
    }

    private void UpdateRepairPartyUI()
    {
        if (!playerAbilities.hasRepairParty)
            return;

        float remaining =
            playerAbilities.GetRepairPartyCooldownRemaining();

        SetAbilityDisplay(
            repairParty,
            remaining,
            playerAbilities.repairPartyCooldown,
            remaining > 0f ? remaining.ToString("F1") : "C"
        );
    }

    private void SetAbilityDisplay(
        AbilityIcon ability,
        float remaining,
        float totalTime,
        string displayText)
    {
        if (ability == null)
            return;

        if (ability.timer != null)
            ability.timer.text = displayText;

        if (ability.cooldownRadial != null)
        {
            float fill = totalTime > 0f
                ? Mathf.Clamp01(remaining / totalTime)
                : 0f;

            ability.cooldownRadial.fillAmount = fill;
        }
    }

    private void UpdateFireUI()
    {
        bool burning =
            playerFire != null && playerFire.IsBurning;

        if (firePanel != null)
            firePanel.SetActive(burning);

        if (burning && fireTimer != null)
        {
            fireTimer.text =
                playerFire.FireTimeRemaining.ToString("F0");
        }
    }

    private void UpdateFloodingUI()
    {
        bool flooding =
            playerFlooding != null && playerFlooding.IsFlooding;

        if (floodingPanel != null)
            floodingPanel.SetActive(flooding);

        if (flooding && floodingTimer != null)
        {
            floodingTimer.text =
                playerFlooding.FloodingTimeRemaining.ToString("F0");
        }
    }
}