using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Put on a platform piece (e.g. brick_top). When the player LANDS on top of it,
// it disappears suddenly. Jumping over it is safe.
public class TrapPlatform : MonoBehaviour
{
    [Header("Vanish")]
    public float delay = 0.05f;              // 0 = instant. Small number = "sudden"
    public float respawnAfter = 0f;          // 0 = never comes back, otherwise seconds until it reappears
    public GameObject[] alsoVanish;          // other bricks that should vanish together (drag them in)

    [Header("Punishment (optional)")]
    public int heartsToLose = 3;             // 0 = none (use this if spikes below already hurt the player)
    public string damageMethodName = "TakeDamage"; // method on your player script that removes hearts
    public UnityEvent onTriggered;           // or hook your own function here

    bool triggered;
    Collider2D myCollider;

    void Awake() { myCollider = GetComponent<Collider2D>(); }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered || !collision.collider.CompareTag("Player")) return;

        // Only when the player's feet are ABOVE the platform (landing on it, not hitting from the side)
        float feet = collision.collider.bounds.min.y;
        float top = myCollider != null ? myCollider.bounds.max.y : transform.position.y;
        if (feet < top - 0.15f) return;

        triggered = true;
        StartCoroutine(Vanish(collision.collider.transform.root));
    }

    IEnumerator Vanish(Transform playerRoot)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        SetVisible(gameObject, false);
        foreach (var g in alsoVanish) if (g != null) SetVisible(g, false);

        Debug.Log("[TrapPlatform] vanished");
        onTriggered?.Invoke();

        if (heartsToLose > 0 && !string.IsNullOrEmpty(damageMethodName))
            playerRoot.BroadcastMessage(damageMethodName, heartsToLose, SendMessageOptions.DontRequireReceiver);

        if (respawnAfter > 0f)
        {
            yield return new WaitForSeconds(respawnAfter);
            SetVisible(gameObject, true);
            foreach (var g in alsoVanish) if (g != null) SetVisible(g, true);
            triggered = false;
        }
    }

    static void SetVisible(GameObject g, bool on)
    {
        foreach (var r in g.GetComponentsInChildren<SpriteRenderer>()) r.enabled = on;
        foreach (var c in g.GetComponentsInChildren<Collider2D>()) c.enabled = on;
    }
}
