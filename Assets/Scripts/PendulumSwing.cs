using UnityEngine;
using UnityEngine.Events;

// Put on each axe_pendulum object. Swings it like a pendulum from the TOP of its sprite.
// When it touches the Player, the player loses 1 heart (with a short cooldown).
public class PendulumSwing : MonoBehaviour
{
    [Header("Swing")]
    public float maxAngle = 80f;      // wide swing = the axe goes high to the sides, leaving a gap to run through
    public float speed = 1.2f;        // lower = slower = easier to time
    public float timeOffset = 0f;     // different value on each axe so they don't swing together
    [Range(0f, 1f)]
    public float endHold = 0.6f;      // 0 = normal swing, higher = axe waits longer at each side (easier to run through)

    [Header("Pivot (the point it hangs from)")]
    public bool useSpriteTop = true;
    public Vector2 pivotOffset = Vector2.zero;

    [Header("Damage")]
    public int damage = 1;                          // hearts lost per hit
    public float hitCooldown = 1.5f;                // seconds before it can hurt again
    public string damageMethodName = "TakeDamage";  // method on your player script that removes hearts
    public UnityEvent onHitPlayer;                  // or hook it up in the Inspector

    Vector3 pivotWorld;
    float currentAngle;
    float nextHitTime;

    void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (useSpriteTop && sr != null)
        {
            var b = sr.bounds;
            pivotWorld = new Vector3(b.center.x, b.max.y, transform.position.z);
        }
        else pivotWorld = transform.position;
        pivotWorld += (Vector3)pivotOffset;
    }

    void Update()
    {
        float s = Mathf.Sin(Time.time * speed + timeOffset);
        float shaped = Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), Mathf.Lerp(1f, 0.3f, endHold));
        float target = maxAngle * shaped;
        transform.RotateAround(pivotWorld, Vector3.forward, target - currentAngle);
        currentAngle = target;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || Time.time < nextHitTime) return;
        nextHitTime = Time.time + hitCooldown;

        Debug.Log($"[Pendulum] hit the player, -{damage} heart");
        onHitPlayer?.Invoke();

        if (!string.IsNullOrEmpty(damageMethodName))
            other.transform.root.BroadcastMessage(damageMethodName, damage, SendMessageOptions.DontRequireReceiver);
    }

    void OnDrawGizmosSelected()
    {
        var sr = GetComponent<SpriteRenderer>();
        Vector3 p = (useSpriteTop && sr != null)
            ? new Vector3(sr.bounds.center.x, sr.bounds.max.y, transform.position.z)
            : transform.position;
        p += (Vector3)pivotOffset;
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(p, 0.1f);
    }
}