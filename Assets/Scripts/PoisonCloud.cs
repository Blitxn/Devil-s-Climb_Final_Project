using UnityEngine;

public class PoisonCloud : MonoBehaviour
{
    public int damage = 1;
    public float damageInterval = 1f;      // seconds between hits while standing inside
    public bool startInvisible = true;     // hidden until the player touches it
    public bool hideAgain = true;          // fade out again after the player leaves
    public float hideDelay = 1.5f;

    SpriteRenderer[] renderers;
    float nextHit;

    void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        if (startInvisible) SetVisible(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        CancelInvoke(nameof(Hide));
        SetVisible(true);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController p = other.GetComponentInParent<PlayerController>();
        if (p == null || Time.time < nextHit) return;

        nextHit = Time.time + damageInterval;
        p.TakeDamage(damage);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        if (hideAgain) Invoke(nameof(Hide), hideDelay);
    }

    void Hide() { SetVisible(false); }

    void SetVisible(bool v)
    {
        foreach (SpriteRenderer r in renderers) r.enabled = v;
    }
}
