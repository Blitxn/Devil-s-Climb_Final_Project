using UnityEngine;

public class CursedCoin : MonoBehaviour
{
    public int damage = 1;
    public AudioClip hurtSound;  

    void Start()
    {
        gameObject.tag = "CursedCoin";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Debug.Log("Cursed coin! Health: " + player.health);
        }

        if (hurtSound != null)
            AudioSource.PlayClipAtPoint(hurtSound, transform.position);

        Destroy(gameObject);
    }
}