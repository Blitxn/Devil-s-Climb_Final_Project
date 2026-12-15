using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SawTrap2D : MonoBehaviour
{
    private enum TrapState
    {
        Idle,
        MovingToPlayer,
        MovingToScroll,
        PausedAtScroll,
        ReturningHome,
        Finished
    }

    [Header("Player & Scroll Stop Target")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform scrollTarget;
    [SerializeField] private string scrollObjectName = "scroll_0 (1)";
    [SerializeField] private float moveSpeed = 4.0f;
    [SerializeField] private float returnSpeed = 4.0f;
    [SerializeField] private float fastRushSpeed = 10.0f;
    [SerializeField] private float stopDistance = 0.08f;

    [Header("Scroll Pause & Return Behavior")]
    [SerializeField] private float pauseAtScrollDuration = 0.5f;
    [SerializeField] private bool returnToStartAfterScroll = true;
    [SerializeField] private bool allowRetriggerAfterReturn = false;

    [Header("Late-Reaction Fast Rush")]
    [SerializeField] private bool rushIfPlayerLate = true;
    [SerializeField] private float rushTriggerDistance = 4.5f;
    [SerializeField] private float rushDelay = 0.25f;

    [Header("Damage")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float hitCooldown = 0.75f;
    [SerializeField] private string playerTag = "Player";

    [Header("Optional Spin")]
    [SerializeField] private float spinSpeed = 720f;

    private TrapState currentState = TrapState.Idle;
    private Vector3 startPosition;
    private Vector3 lockedPlayerTarget;
    private float pauseTimer;
    private float rushTimer;
    private bool isRushing;
    private float nextHitTime;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
        startPosition = transform.position;
        ResolveReferences();
    }

    private void Start()
    {
        ResolveReferences();
    }

    private void OnValidate()
    {
        ResolveReferences();
    }

    private void ResolveReferences()
    {
        if (scrollTarget == null && !string.IsNullOrEmpty(scrollObjectName))
        {
            GameObject foundScroll = GameObject.Find(scrollObjectName);
            if (foundScroll != null)
            {
                scrollTarget = foundScroll.transform;
            }
        }

        if (playerTransform == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag(playerTag);
            if (foundPlayer != null)
            {
                playerTransform = foundPlayer.transform;
            }
        }
    }

    // Called by SawCoinRelay on the single trigger coin
    public void ActivateFromCoin()
    {
        if (currentState != TrapState.Idle && !(allowRetriggerAfterReturn && currentState == TrapState.Finished))
        {
            return;
        }

        ResolveReferences();

        if (playerTransform != null)
        {
            lockedPlayerTarget = playerTransform.position;
            currentState = TrapState.MovingToPlayer;
        }
        else if (scrollTarget != null)
        {
            currentState = TrapState.MovingToScroll;
        }

        rushTimer = 0f;
        isRushing = false;
    }

    private void Update()
    {
        if (spinSpeed != 0f)
        {
            transform.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);
        }

        if (currentState == TrapState.Idle || currentState == TrapState.Finished)
        {
            return;
        }

        EvaluateFastRush();

        switch (currentState)
        {
            case TrapState.MovingToPlayer:
                MoveToward(lockedPlayerTarget, isRushing ? fastRushSpeed : moveSpeed, () =>
                {
                    currentState = (scrollTarget != null) ? TrapState.MovingToScroll : TrapState.PausedAtScroll;
                });
                break;

            case TrapState.MovingToScroll:
                if (scrollTarget == null)
                {
                    currentState = TrapState.PausedAtScroll;
                    break;
                }

                MoveToward(scrollTarget.position, isRushing ? fastRushSpeed : moveSpeed, () =>
                {
                    transform.position = scrollTarget.position;
                    pauseTimer = 0f;
                    isRushing = false;
                    currentState = TrapState.PausedAtScroll;
                });
                break;

            case TrapState.PausedAtScroll:
                pauseTimer += Time.deltaTime;
                if (pauseTimer >= pauseAtScrollDuration)
                {
                    if (returnToStartAfterScroll)
                    {
                        currentState = TrapState.ReturningHome;
                    }
                    else
                    {
                        currentState = TrapState.Finished;
                    }
                }
                break;

            case TrapState.ReturningHome:
                MoveToward(startPosition, returnSpeed, () =>
                {
                    transform.position = startPosition;
                    currentState = allowRetriggerAfterReturn ? TrapState.Idle : TrapState.Finished;
                });
                break;
        }
    }

    private void MoveToward(Vector3 destination, float speed, System.Action onArrived)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            destination,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, destination) <= stopDistance)
        {
            onArrived?.Invoke();
        }
    }

    private void EvaluateFastRush()
    {
        if (!rushIfPlayerLate || playerTransform == null) return;

        float distToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        if (distToPlayer <= rushTriggerDistance)
        {
            rushTimer += Time.deltaTime;
            if (rushTimer >= rushDelay)
            {
                isRushing = true;
            }
        }
        else
        {
            rushTimer = 0f;
            isRushing = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamagePlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamagePlayer(other);
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (Time.time < nextHitTime) return;

        bool matchesPlayer = other.CompareTag(playerTag) ||
                             (other.transform.parent != null && other.transform.parent.CompareTag(playerTag));
        if (!matchesPlayer) return;

        nextHitTime = Time.time + hitCooldown;

        Transform targetRoot = other.CompareTag(playerTag) ? other.transform : other.transform.root;
        targetRoot.SendMessage("TakeDamage", damageAmount, SendMessageOptions.DontRequireReceiver);
    }
}