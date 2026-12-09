using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Collected Loot")]
    public int coinCount = 0;
    public int keyCount = 0;

    public void AddCoins(int amount)
    {
        coinCount += amount;
        Debug.Log($"Gold collected! (+{amount}) | Total gold count: {coinCount}");
    }

    public void AddKey()
    {
        ++keyCount;
        Debug.Log($"Gold key picked up! | Total key count: {keyCount}");
    }

    public bool UseKey()
    {
        if (keyCount > 0) {
            --keyCount;
            Debug.Log($"Key used! | Total key count: {keyCount}");
            return true;
        }

        Debug.Log("You don't have any keys to open this door!");
        return false;
    }
}
