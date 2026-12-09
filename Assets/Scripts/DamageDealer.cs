using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [Tooltip("Damage that the enemies will take")]
    [SerializeField] private int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;

        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(damage);
        }
    }
}
