using System.Collections;
using UnityEngine;

public class HiddenSpring : MonoBehaviour
{
    [Header("Launch")]
    public float bounceForce = 11f;
    public float maxLaunchSpeed = 16f;
    public Transform target;
    public float extraHeight = 0.5f;

    [Header("Spikes to reveal instantly")]
    public HiddenSpike[] spikes;
    public bool syncSpikeDuration = true;

    [Header("Behaviour")]
    public bool hideAgain = true;
    public float visibleTime = 1.5f;
    public float cooldown = 0.5f;
    public AudioClip bounceSound;

    SpriteRenderer sr;
    Vector3 startScale;
    float nextUse;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        startScale = transform.localScale;
    }

    void Start()
    {
        if (sr != null) sr.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (Time.time < nextUse) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        // Reveal linked spikes on the same frame
        if (spikes != null)
        {
            foreach (HiddenSpike s in spikes)
            {
                if (s == null) continue;
                s.mode = HiddenSpike.Mode.TriggeredBySpring;
                if (syncSpikeDuration)
                    s.Reveal(visibleTime, hideAgain);
                else
                    s.Reveal();
            }
        }

        Rigidbody2D rb = player.GetComponentInChildren<Rigidbody2D>();
        if (rb != null)
        {
            float launchY = Mathf.Clamp(GetLaunchSpeed(rb), 0f, maxLaunchSpeed);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, launchY);
        }

        nextUse = Time.time + cooldown;

        if (bounceSound != null)
        {
            AudioSource.PlayClipAtPoint(bounceSound, transform.position);
        }

        StopAllCoroutines();
        StartCoroutine(Pop());
    }

    float GetLaunchSpeed(Rigidbody2D rb)
    {
        if (target == null) return bounceForce;
        float height = Mathf.Max(0.1f, target.position.y - rb.position.y + extraHeight);
        float g = Mathf.Max(0.01f, Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale);
        return Mathf.Sqrt(2f * g * height);
    }

    IEnumerator Pop()
    {
        if (sr != null) sr.enabled = true;
        transform.localScale = new Vector3(startScale.x, startScale.y * 0.6f, startScale.z);
        yield return new WaitForSeconds(0.1f);
        transform.localScale = startScale;

        if (hideAgain)
        {
            yield return new WaitForSeconds(visibleTime);
            transform.localScale = startScale;
            if (sr != null) sr.enabled = false;
        }
    }
}