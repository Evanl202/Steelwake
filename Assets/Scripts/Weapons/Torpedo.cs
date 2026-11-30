using UnityEngine;

public class Torpedo : MonoBehaviour
{
    [Header ("Torpedo settings")]
    public float speed = 20f;
    public float damage = 50f;
    public float maxDistance = 35f;

    private float distanceTravelled = 0f;
    
    [Header("Flooding")]
    [Range(0f, 1f)]
    public float floodingChance = 0.30f;

    private void Update()
    {
        float movement = speed * Time.deltaTime;

        transform.position += transform.forward * movement;

        distanceTravelled += movement;

        if (distanceTravelled >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        EnemyShip enemy = other.GetComponent<EnemyShip>();

        if (enemy != null)
        {
            float protection = Mathf.Clamp(
                enemy.torpedoProtection,
                0f,
                0.5f
            );

            float finalDamage = damage * (1f - protection);

            Debug.Log(
                "Torpedo dealing " + finalDamage +
                " damage after " + (protection * 100f) +
                "% protection."
            );

            enemy.TakeDamage(finalDamage);

            ShipFlooding flooding = enemy.GetComponent<ShipFlooding>();

            if (flooding != null &&
                flooding.TryStartFlooding(floodingChance))
            {
                Debug.Log("Enemy ship is flooding!");
            }

            if (GameAudioSFX.Instance != null)
            {
                GameAudioSFX.Instance.PlayUnderwaterExplosion();
            }

            Destroy(gameObject);
        }
    }
}