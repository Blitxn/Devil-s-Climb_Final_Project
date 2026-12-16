using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    public AudioClip collectSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null) return;

        collected = true;

        player.coins += value;

        Debug.Log("Coins: " + player.coins);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateCoinCounter(player.coins);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(
                collectSound,
                transform.position
            );
        }

        Destroy(gameObject);
    }
}
