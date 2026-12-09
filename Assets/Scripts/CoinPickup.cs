using UnityEngine;

// DISCLAIMER THIS IS NOT A GUITAR PICKUP!
public class CoinPickup : MonoBehaviour
{
    [SerializeField] int coinValue = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect (Collider2D other)
    {
        if (other.TryGetComponent(out PlayerInventory inventory)){
            inventory.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }
}
