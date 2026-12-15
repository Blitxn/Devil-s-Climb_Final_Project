using UnityEngine;

// Put this on each normal coin (NOT the Poison Coins). Collider2D must have "Is Trigger" ticked.
public class CoinPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var inv = other.GetComponent<PlayerInventory>();
        if (inv == null) return;

        inv.AddCoin();
        Destroy(gameObject);
    }
}