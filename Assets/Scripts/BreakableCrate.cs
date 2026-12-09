using UnityEngine;

public class BreakableCrate : MonoBehaviour, IDamageable
{
    [Header("Visual Destruction")]
    [Tooltip("The particle that will be used once the crate is broken")]
    [SerializeField] GameObject breakEffectPrefab;

    [Header("Loot Table")]
    [Range(0, 100)][SerializeField] int coinDropChance = 60;

    [Header("Dropped Prefab")]
    [SerializeField] GameObject coinPrefab;

    public void TakeDamage(int damageAmount)
    {
        if (coinPrefab != null)
        {
            Instantiate(breakEffectPrefab, transform.position, Quaternion.identity);
        }

        int roll = Random.Range(0, 100);

        if (roll < coinDropChance)
        {
            if (coinPrefab != null)
            {
                Instantiate(coinPrefab, transform.position, Quaternion.identity);
            }
        }

        Destroy(gameObject);
    }
}
