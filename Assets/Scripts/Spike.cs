using UnityEngine;

public class Spike : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null) p.TakeDamage(damage);
    }
}