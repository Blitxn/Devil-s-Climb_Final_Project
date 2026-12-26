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

    [Header("Items")]
    // Read-only view of the shared PlayerInventory coin balance.
    public int coins => inventory != null ? inventory.coins : 0;
    public bool hasDagger = false;
    public float attackRange = 2f;

    [Header("Debug")]
    public bool debugMovement = false;  // tick this to print movement info in the Console

    Rigidbody2D rb;
    Collider2D col;
    PlayerInventory inventory;           // single source of truth for coins and quest items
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

    // The dagger counts if it came from the chest (PlayerInventory) or was picked up directly.
    bool HasDagger => hasDagger || (inventory != null && inventory.hasDagger);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        inventory = GetComponent<PlayerInventory>();
        if (inventory == null)
            inventory = GetComponentInChildren<PlayerInventory>();

        if (inventory == null)
            Debug.LogError("PlayerInventory is missing from the Player. Add it to the Player GameObject.");

        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        defaultGravity = rb.gravityScale;
        startPos = transform.position;
        health = maxHealth;

        // Zero friction: the player never sticks to walls or catches on seams between floor tiles.
        col.sharedMaterial = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };

        groundFilter = new ContactFilter2D();
        groundFilter.useTriggers = false;   // ladders, coins, traps don't count as ground
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // ---------- Input ----------
        float h = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h = 1f;

        float v = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v = 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v = -1f;

        bool jumpPressed = kb.spaceKey.wasPressedThisFrame;
        bool attackPressed = kb.fKey.wasPressedThisFrame;

        // Face the direction of movement
        if (h > 0.01f) transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);
        if (h < -0.01f) transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1f);

        // ---------- Ladder climbing ----------
        if (onLadder && Mathf.Abs(v) > 0.01f) climbing = true;
        if (!onLadder) climbing = false;

        if (climbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(h * moveSpeed * 0.5f, v * climbSpeed);

            // Jump off the ladder
            if (jumpPressed)
            {
                climbing = false;
                rb.gravityScale = defaultGravity;
                rb.linearVelocity = new Vector2(h * moveSpeed, jumpForce);
            }
        }
        else
        {
            rb.gravityScale = defaultGravity;
            // Only set X, so springs and gravity keep control of Y
            rb.linearVelocity = new Vector2(h * moveSpeed, rb.linearVelocity.y);

            if (jumpPressed && IsGrounded())
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (debugMovement && h != 0f)
            Debug.Log($"[Player] h={h}  velocityX={rb.linearVelocity.x:F2}  grounded={IsGrounded()}");

        // ---------- Dagger attack ----------
        if (HasDagger && attackPressed)
            Attack();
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
            }
        }
    }

    // ---------- Triggers ----------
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

            Debug.Log("Checkpoint updated: " + other.name);
            Debug.Log("Saved position: " + savedCheckpointPosition);
        }

        if (other.CompareTag("Dagger"))
        {
            hasDagger = true;
            Debug.Log("Picked up the dagger!");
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

    // ---------- Health ----------
    public void TakeDamage(int amount)
    {
        if (Time.time < invincibleUntil) return;

        health -= amount;
        invincibleUntil = Time.time + invincibleTime;
        Debug.Log("Health: " + health);

        if (health <= 0) Die();
    }
    public void FallIntoDeathZone()
    {
        Debug.Log("[Player] Fell into DeathZone!");

        // Bypass temporary invincibility.
        health = 0;

        Die();
    }

    void Die()
    {
        health = maxHealth;
        ladderCount = 0;
        climbing = false;

        Debug.Log("Has checkpoint: " + hasCheckpoint);
        Debug.Log("Saved position: " + savedCheckpointPosition);

        transform.position = hasCheckpoint
            ? savedCheckpointPosition
            : startPos;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = defaultGravity;

        Debug.Log("Player respawned at checkpoint!");
    }
}