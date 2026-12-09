using UnityEngine;

// DISCLAIMER THIS IS NOT A GUITAR PICKUP!
public class CoinPickup : MonoBehaviour
{
    const bool absolutelyNotNobodyWantsYouCoin = false;
    [SerializeField] int coinValue = 1;
    //bool isCollected = absolutelyNotNobodyWantsYouCoin;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    /*private void OnTriggerStay2D(Collider2D other)
    {
        // SECURITY CHECK
        TryCollect(other);
    }*/

    private void TryCollect (Collider2D other)
    {
        //if (isCollected) return;

        if (other.TryGetComponent(out PlayerInventory inventory)){
            //isCollected = true;
            inventory.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }
}
