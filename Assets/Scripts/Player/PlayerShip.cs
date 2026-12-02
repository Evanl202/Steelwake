using UnityEngine;

public class PlayerShip : MonoBehaviour
{
    [Header ("Ship Class")]
    public ShipClass shipClass = ShipClass.Destroyer;
    
    [Header ("Health")]
    public float maxHealth = 1000f;

    [Header ("Armor")]
    public float armor = 80f;

    [Header ("Torpedo Protection")]
    [Range (0f, 0.5f)]
    public float torpedoProtection = 0.05f;

    [Header ("Ramming")]
    [Range(1, 3)]
    public int shipWeight = 1;

    private float currentHealth;

    public float CurrentHealth => currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        PickupEffects effects = GetComponent<PickupEffects>();

        if (effects != null && effects.IsInvulnerable)
        {
            Debug.Log("Damage blocked by invulnerability!");
            return;
        }
        
        float actualDamage = Mathf.Min(
            damage,
            Mathf.Max(0f, currentHealth)
        );

        currentHealth -= damage;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RecordDamageReceived(actualDamage);
        }

        if (GameAudioSFX.Instance != null)
        {
            GameAudioSFX.Instance.PlayPlayerHit();
        }

        if (CombatFeedbackManager.Instance != null)
        {
            CombatFeedbackManager.Instance.HitFlash(gameObject);
            
            CombatFeedbackManager.Instance.ShowDamage(
                damage,
                transform.position
            );
        }

        Debug.Log("Player HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        
    }

    private void Die()
    {
        Debug.Log("Ship destroyed");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }

        if (GameAudioSFX.Instance != null)
        {
            GameAudioSFX.Instance.PlayPlayerDestroyed();
        }
        
        Destroy(gameObject);
    }

    // Repairs
    public void RepairFlat()
    {
        currentHealth = Mathf.Min(currentHealth + 100f, maxHealth);
    }

    public void RepairHalf()
    {
        currentHealth = Mathf.Min(currentHealth + (maxHealth / 2f), maxHealth);
    }

    public void RepairFull()
    {
        currentHealth = maxHealth;
    }

    public void RepairPercent(float percent)
    {
        float repairAmount = maxHealth * percent;

        currentHealth = Mathf.Min(
            currentHealth + repairAmount,
            maxHealth
        );
    }
}