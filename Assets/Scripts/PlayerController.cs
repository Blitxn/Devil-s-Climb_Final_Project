using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 9f;
    public float climbSpeed = 3f;

    [Header("Health")]
    public int maxHealth = 3;
    public int health = 3;
    public float invincibleTime = 1f;
    public float poisonInterval = 1f;
    public Transform respawnPoint;      // optional
    Vector3 savedCheckpointPosition;
    bool hasCheckpoint = false;

    [Header("Lives Display")]
    public TMP_Text livesText;
    SpriteRenderer[] parts;
    Color[] normalColors;

    [Header("Sounds")]
    public AudioClip coinSound;
    public AudioClip hurtSound;
    public AudioClip breakSound;
    public AudioClip jumpSound;
    public AudioClip teleportSound;

    [Header("Drop In")]
    public float dropHeight = 2f;
    AudioSource sfx;
    int lastCoins;

    [Header("Items")]
    public int coins => inventory != null ? inventory.coins : 0;
    public bool hasDagger = false;
    public float attackRange = 2f;

    [Header("Debug")]
    public bool debugMovement = false;

    Rigidbody2D rb;
    Collider2D col;
    PlayerInventory inventory;
    ContactFilter2D groundFilter;
    RaycastHit2D[] hits = new RaycastHit2D[5];

    int ladderCount;
    bool onLadder => ladderCount > 0;
    bool climbing;
    public bool IsClimbing => climbing;
    float defaultGravity;
    float invincibleUntil;
    float nextPoisonTick;
    Vector3 startPos;

    bool HasDagger => hasDagger || (inventory != null && inventory.hasDagger);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        inventory = GetComponent<PlayerInventory>();
        if (inventory == null)
            inventory = GetComponentInChildren<PlayerInventory>();

        if (inventory == null)
            Debug.LogError("PlayerInventory is missing from the Player.");

        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        defaultGravity = rb.gravityScale;
        startPos = transform.position;
        health = maxHealth;

        col.sharedMaterial = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };

        groundFilter = new ContactFilter2D();
        groundFilter.useTriggers = false;

        parts = GetComponentsInChildren<SpriteRenderer>(true);
        normalColors = new Color[parts.Length];
        for (int i = 0; i < parts.Length; i++)
            normalColors[i] = parts[i].color;

        // Adds a speaker automatically if the player has none.
        sfx = GetComponent<AudioSource>();
        if (sfx == null) sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        ShowLives();
    }

    void Start()
    {
        lastCoins = coins;
    }

    void Update()
    {
        // Play a sound whenever the coin number goes up.
        if (coins > lastCoins && coinSound != null)
            sfx.PlayOneShot(coinSound);
        lastCoins = coins;

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        float h = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h = 1f;

        float v = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v = 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v = -1f;

        bool jumpPressed = kb.spaceKey.wasPressedThisFrame;
        bool attackPressed = kb.fKey.wasPressedThisFrame;

        if (h > 0.01f) transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
        if (h < -0.01f) transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);

        if (onLadder && Mathf.Abs(v) > 0.01f) climbing = true;
        if (!onLadder) climbing = false;

        if (climbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(h * moveSpeed * 0.5f, v * climbSpeed);

            if (jumpPressed)
            {
                climbing = false;
                rb.gravityScale = defaultGravity;
                rb.linearVelocity = new Vector2(h * moveSpeed, jumpForce);
                if (jumpSound != null) sfx.PlayOneShot(jumpSound);
            }
        }
        else
        {
            rb.gravityScale = defaultGravity;
            rb.linearVelocity = new Vector2(h * moveSpeed, rb.linearVelocity.y);

            if (jumpPressed && IsGrounded())
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                if (jumpSound != null) sfx.PlayOneShot(jumpSound);
            }
        }

        if (debugMovement && h != 0f)
            Debug.Log($"[Player] h={h}  velocityX={rb.linearVelocity.x:F2}  grounded={IsGrounded()}");

        if (HasDagger && attackPressed)
            Attack();
    }

    // Called by the Play button: lifts the player so they fall into place.
    public void DropIn()
    {
        Vector3 above = startPos + Vector3.up * dropHeight;
        transform.position = above;
        rb.position = above;
        rb.linearVelocity = Vector2.zero;
    }

    bool IsGrounded()
    {
        int count = col.Cast(Vector2.down, groundFilter, hits, 0.1f);
        return count > 0;
    }

    void Attack()
    {
        Collider2D[] found = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (Collider2D c in found)
        {
            if (c.CompareTag("BreakableWall"))
            {
                Destroy(c.gameObject);
                Debug.Log("Wall destroyed!");
                if (breakSound != null) sfx.PlayOneShot(breakSound);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Player touched: " + other.name);

        if (other.CompareTag("Ladder"))
            ladderCount++;

        if (other.CompareTag("CheckPoint"))
        {
            respawnPoint = other.transform;
            savedCheckpointPosition = other.transform.position;
            hasCheckpoint = true;
        }

        if (other.CompareTag("Dagger"))
        {
            hasDagger = true;
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Trap"))
            TakeDamage(1);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Poison") && Time.time >= nextPoisonTick)
        {
            nextPoisonTick = Time.time + poisonInterval;
            TakeDamage(1);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            ladderCount = Mathf.Max(0, ladderCount - 1);
            if (ladderCount == 0)
            {
                if (climbing && rb.linearVelocity.y > 0.1f)
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 3f);
                climbing = false;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (Time.time < invincibleUntil) return;

        health -= amount;
        invincibleUntil = Time.time + invincibleTime;
        ShowLives();
        StartCoroutine(FlashRed());

        if (hurtSound != null) sfx.PlayOneShot(hurtSound);

        if (health <= 0) Die();
    }

    public void FallIntoDeathZone()
    {
        health = 0;
        Die();
    }

    void Die()
    {
        health = maxHealth;
        ladderCount = 0;
        climbing = false;

        transform.position = hasCheckpoint
            ? savedCheckpointPosition
            : startPos;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravity;

        ShowLives();
        if (teleportSound != null) sfx.PlayOneShot(teleportSound);
    }

    void ShowLives()
    {
        if (livesText != null) livesText.text = "Lives: " + health;
    }

    IEnumerator FlashRed()
    {
        for (int i = 0; i < parts.Length; i++)
            parts[i].color = new Color(1f, 0.2f, 0.2f, normalColors[i].a);

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < parts.Length; i++)
            parts[i].color = normalColors[i];
    }
}