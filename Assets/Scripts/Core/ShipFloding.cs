using System.Collections;
using UnityEngine;

public class ShipFlooding : MonoBehaviour
{
    [Header("Flooding Damage")]
    [Range(0f, 1f)]
    public float damagePercentPerSecond = 0.03f;

    public float floodingDuration = 15f;

    private bool isFlooding = false;
    private Coroutine floodingCoroutine;

    public bool IsFlooding => isFlooding;

    public float FloodingTimeRemaining { get; private set; }

    public bool TryStartFlooding(float floodingChance)
    {
        if (isFlooding)
        {
            return false;
        }

        if (Random.value > floodingChance)
        {
            return false;
        }

        isFlooding = true;
        FloodingTimeRemaining = floodingDuration;

        floodingCoroutine = StartCoroutine(FloodingRoutine());

        return true;
    }

    private IEnumerator FloodingRoutine()
    {
        float elapsed = 0f;

        while (elapsed < floodingDuration)
        {
            yield return new WaitForSeconds(1f);

            elapsed += 1f;

            FloodingTimeRemaining =
                Mathf.Max(0f, floodingDuration - elapsed);

            PlayerShip player = GetComponent<PlayerShip>();

            if (player != null)
            {
                player.TakeDamage(
                    player.maxHealth * damagePercentPerSecond
                );
            }
            else
            {
                EnemyShip enemy = GetComponent<EnemyShip>();

                if (enemy != null)
                {
                    enemy.TakeDamage(
                        enemy.maxHealth * damagePercentPerSecond
                    );
                }
            }

            if (this == null || gameObject == null)
            {
                yield break;
            }
        }

        isFlooding = false;
        floodingCoroutine = null;
        FloodingTimeRemaining = 0f;

        ClearFloodingEffect();
    }

    public void StopFlooding()
    {
        if (floodingCoroutine != null)
        {
            StopCoroutine(floodingCoroutine);
            floodingCoroutine = null;
        }

        isFlooding = false;
        FloodingTimeRemaining = 0f;

        ClearFloodingEffect();
    }

    private void ClearFloodingEffect()
    {
        if (activeFloodingEffect != null)
        {
            ParticleSystem[] particles =
                activeFloodingEffect.GetComponentsInChildren<ParticleSystem>(true);

            foreach (ParticleSystem particle in particles)
            {
                particle.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmittingAndClear
                );
            }

            Destroy(activeFloodingEffect);
            activeFloodingEffect = null;
        }
    }
}