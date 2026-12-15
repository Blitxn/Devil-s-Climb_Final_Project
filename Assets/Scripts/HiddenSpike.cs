using UnityEngine;

public class HiddenSpike : MonoBehaviour
{
    public enum Mode { TriggeredBySpring, Proximity, TrapTimer }

    [Header("Mode & Damage")]
    public Mode mode = Mode.Proximity;
    public int damage = 1;
    public float damageCooldown = 0.75f;
    [Tooltip("Prevents instant damage on the exact frame a spring reveals the spike.")]
    public float revealGracePeriod = 0.2f;

    [Header("Triggered By Spring")]
    public bool hideAgain = true;
    public float visibleTime = 1.5f;

    [Header("Proximity (first floor spikes)")]
    public float rangeX = 0.6f;
    public float rangeY = 1.0f;
    public float revealDelay = 0.3f;
    public bool proximityHideAgain = false;
    public float proximityVisibleTime = 2f;

    SpriteRenderer sr;
    Collider2D col;
    Transform player;
    bool revealing;
    bool revealed;
    float nextDamageTime;
    float earliestDamageTime;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        SetVisible(false);
    }

    void Start()
    {
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) player = pc.transform;
    }

    void Update()
    {
        if (mode == Mode.Proximity)
        {
            if (revealed || revealing || player == null) return;
            Vector2 d = player.position - transform.position;
            if (Mathf.Abs(d.x) <= rangeX && Mathf.Abs(d.y) <= rangeY)
            {
                revealing = true;
                Invoke(nameof(ProximityReveal), revealDelay);
            }
        }
        else if (mode == Mode.TrapTimer)
        {
            SetVisible(TrapTimer.IsVisible);
        }
    }

    void ProximityReveal()
    {
        revealed = true;
        earliestDamageTime = Time.time + revealGracePeriod;
        SetVisible(true);
        if (proximityHideAgain) Invoke(nameof(ProximityHide), proximityVisibleTime);
    }

    void ProximityHide()
    {
        SetVisible(false);
        revealed = false;
        revealing = false;
    }

    // Called by HiddenSpring
    public void Reveal(float? overrideVisibleTime = null, bool? overrideHideAgain = null)
    {
        if (mode != Mode.TriggeredBySpring) return;

        CancelInvoke(nameof(Hide));
        revealed = true;
        earliestDamageTime = Time.time + revealGracePeriod;
        SetVisible(true);

        bool shouldHide = overrideHideAgain ?? hideAgain;
        float duration = overrideVisibleTime ?? visibleTime;
        if (shouldHide && duration > 0f)
        {
            Invoke(nameof(Hide), duration);
        }
    }

    void Hide()
    {
        revealed = false;
        SetVisible(false);
    }

    void SetVisible(bool v)
    {
        if (sr != null) sr.enabled = v;
        if (col != null) col.enabled = v;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryDealDamage(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryDealDamage(other);
    }

    void TryDealDamage(Collider2D other)
    {
        if (col == null || !col.enabled) return;
        if (Time.time < earliestDamageTime || Time.time < nextDamageTime) return;

        PlayerController p = other.GetComponentInParent<PlayerController>();
        if (p != null)
        {
            nextDamageTime = Time.time + damageCooldown;
            p.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (mode != Mode.Proximity) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(rangeX * 2f, rangeY * 2f, 0f));
    }
}