using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CombatUI : MonoBehaviour
{
    [Header("Main Battery")]
    public Image mainBatteryIcon;
    public Sprite heShellIcon;
    public Sprite apShellIcon;
    public Image mainBatteryRadial;
    public TMP_Text mainBatteryTimer;
    public GameObject shellSwitchPrompt;

    [Header("Torpedoes")]
    public GameObject torpedoPanel;
    public Image torpedoRadial;
    public TMP_Text torpedoTimer;

    private PlayerShip playerShip;
    private Weapon weapon;

    private void Update()
    {
        if (playerShip == null || weapon == null)
        {
            FindActiveWeapon();
        }

        if (weapon == null)
            return;

        UpdateMainBattery();
        UpdateTorpedoes();
    }

    private void FindActiveWeapon()
    {
        playerShip = FindAnyObjectByType<PlayerShip>();

        if (playerShip == null)
        {
            weapon = null;
            return;
        }

        weapon = playerShip.GetComponentInChildren<Weapon>();
    }

    private void UpdateMainBattery()
    {
        // Switch between the HE and AP shell icons.
        if (mainBatteryIcon != null)
        {
            mainBatteryIcon.sprite =
                weapon.isAP ? apShellIcon : heShellIcon;

            mainBatteryIcon.enabled =
                mainBatteryIcon.sprite != null;
        }

        float reloadTime = weapon.reloadTime;
        float remainingTime = weapon.ReloadTimer;

        float remainingRatio = reloadTime > 0f
            ? Mathf.Clamp01(remainingTime / reloadTime)
            : 0f;

        if (mainBatteryRadial != null)
            mainBatteryRadial.fillAmount = remainingRatio;

        if (mainBatteryTimer != null)
        {
            mainBatteryTimer.text = remainingTime > 0f
                ? remainingTime.ToString("0.0")
                : "";
        }

        if (shellSwitchPrompt != null)
        {
            shellSwitchPrompt.SetActive(remainingTime <= 0f);
        }
        
    }

    private void UpdateTorpedoes()
    {
        bool hasTorpedoes =
            weapon.torpedoPrefab != null &&
            weapon.torpedoReloadTime > 0f;

        if (torpedoPanel != null)
            torpedoPanel.SetActive(hasTorpedoes);

        if (!hasTorpedoes)
            return;

        float reloadTime = weapon.torpedoReloadTime;
        float remainingTime = weapon.TorpedoReloadTimer;

        float remainingRatio = reloadTime > 0f
            ? Mathf.Clamp01(remainingTime / reloadTime)
            : 0f;

        if (torpedoRadial != null)
            torpedoRadial.fillAmount = remainingRatio;

        if (torpedoTimer != null)
        {
            torpedoTimer.text = remainingTime > 0f
                ? remainingTime.ToString("0.0")
                : "";
        }
    }
}
