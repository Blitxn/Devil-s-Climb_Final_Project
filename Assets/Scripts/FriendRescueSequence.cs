using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class FriendRescueSequence : MonoBehaviour
{
    [Header("Rescue Settings")]
    public int requiredCoins = 15;
    public string playerTag = "Player";

    [Header("Characters")]
    public Transform friendSpeaker;
    public Transform[] friends;
    public bool centerOverAllFriends = false;

    [Header("Player")]
    public PlayerController playerController;

    [Header("Dialogue")]
    public FriendDialogue friendDialogue;

    public string[] lines =
    {
        "Thank you for saving us!",
        "It's okay now. Let's get out of here!"
    };

    [Header("Walking Settings")]
    public float walkSpeed = 2f;
    public Vector3 exitPosition = new Vector3(10f, 0f, 0f);

    [Header("Win Settings")]
    public GameObject youWonScreen;
    public bool pauseOnWin = true;
    public UnityEvent onSequenceEnd;

    private bool rescueStarted = false;

    private Rigidbody2D playerRb;
    private Collider2D[] playerColliders;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        if (friendDialogue == null)
        {
            friendDialogue = GetComponent<FriendDialogue>();

            if (friendDialogue == null)
                friendDialogue = gameObject.AddComponent<FriendDialogue>();
        }

        if (playerController == null)
        {
            playerController =
                FindFirstObjectByType<PlayerController>();
        }

        if (youWonScreen != null)
        {
            youWonScreen.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryStartRescue(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryStartRescue(other);
    }

    private void TryStartRescue(Collider2D other)
    {
        if (rescueStarted)
            return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        if (!player.CompareTag(playerTag) &&
            !player.transform.root.CompareTag(playerTag))
            return;

        // Find the player's inventory.
        PlayerInventory inventory =
            player.GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            inventory =
                player.GetComponentInChildren<PlayerInventory>();
        }

        if (inventory == null)
        {
            Debug.LogError("PlayerInventory not found!");
            return;
        }

        // The player must have the key.
        if (!inventory.hasKey)
        {
            Debug.Log(
                "You need to get the key from the board first!"
            );
            return;
        }

        // Start rescue.
        playerController = player;
        rescueStarted = true;

        Debug.Log("Key found! Starting friend rescue!");

        StartCoroutine(RescueSequence());
    }

    private IEnumerator RescueSequence()
    {
        Debug.Log("Friend rescue started!");

        if (playerController == null)
            yield break;

        playerRb =
            playerController.GetComponent<Rigidbody2D>();

        // Disable player movement.
        playerController.enabled = false;

        // Get all player colliders, including child colliders.
        playerColliders =
            playerController.GetComponentsInChildren<Collider2D>();

        // Disable collisions during the cutscene.
        foreach (Collider2D playerCollider in playerColliders)
        {
            playerCollider.enabled = false;
        }

        // Stop physics.
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.gravityScale = 0f;
            playerRb.bodyType = RigidbodyType2D.Kinematic;
        }

        // Friend dialogue.
        if (lines != null && lines.Length > 0)
        {
            Transform speaker = friendSpeaker;

            if (centerOverAllFriends &&
                friends != null &&
                friends.Length > 0)
            {
                speaker = GetFriendsCenter();
            }

            if (speaker != null)
            {
                yield return StartCoroutine(
                    friendDialogue.ShowDialogue(
                        speaker,
                        lines[0]
                    )
                );
            }
        }

        // Player dialogue.
        if (lines != null && lines.Length > 1)
        {
            yield return StartCoroutine(
                friendDialogue.ShowDialogue(
                    playerController.transform,
                    lines[1]
                )
            );
        }

        // Face everyone toward the exit.
        FaceRight(playerController.transform);

        if (friends != null)
        {
            foreach (Transform friend in friends)
            {
                if (friend != null)
                    FaceRight(friend);
            }
        }

        // Walk together.
        yield return StartCoroutine(WalkTogether());

        Debug.Log("Player and friends reached the exit!");

        // Show winning screen.
        if (youWonScreen != null)
        {
            youWonScreen.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "You Won Screen is not assigned!"
            );
        }

        onSequenceEnd?.Invoke();

        if (pauseOnWin)
        {
            Time.timeScale = 0f;
        }

        Debug.Log("Friend rescue completed!");
    }

    private Transform GetFriendsCenter()
    {
        Vector3 center = Vector3.zero;
        int count = 0;

        foreach (Transform friend in friends)
        {
            if (friend == null)
                continue;

            center += friend.position;
            count++;
        }

        if (count == 0)
            return friendSpeaker;

        GameObject centerObject =
            new GameObject("FriendsDialoguePosition");

        centerObject.transform.position =
            center / count;

        return centerObject.transform;
    }

    private void FaceRight(Transform character)
    {
        if (character == null)
            return;

        Vector3 scale = character.localScale;

        scale.x = Mathf.Abs(scale.x);

        character.localScale = scale;
    }

    private IEnumerator WalkTogether()
    {
        Transform player = playerController.transform;

        Vector3 startPosition = player.position;

        // Remember each friend's position relative to the player.
        Vector3[] friendOffsets =
            new Vector3[friends != null ? friends.Length : 0];

        if (friends != null)
        {
            for (int i = 0; i < friends.Length; i++)
            {
                if (friends[i] != null)
                {
                    friendOffsets[i] =
                        friends[i].position - startPosition;
                }
            }
        }

        float distance =
            Vector3.Distance(startPosition, exitPosition);

        float duration =
            distance / Mathf.Max(walkSpeed, 0.01f);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            Vector3 newPosition = Vector3.Lerp(
                startPosition,
                exitPosition,
                progress
            );

            // Move player.
            if (playerRb != null)
            {
                playerRb.position = newPosition;
            }
            else
            {
                player.position = newPosition;
            }

            // Move all friends with the player.
            if (friends != null)
            {
                for (int i = 0; i < friends.Length; i++)
                {
                    if (friends[i] != null)
                    {
                        friends[i].position =
                            newPosition + friendOffsets[i];
                    }
                }
            }

            yield return null;
        }

        // Ensure everyone reaches the final position.
        if (playerRb != null)
        {
            playerRb.position = exitPosition;
            playerRb.linearVelocity = Vector2.zero;
        }
        else
        {
            player.position = exitPosition;
        }

        if (friends != null)
        {
            for (int i = 0; i < friends.Length; i++)
            {
                if (friends[i] != null)
                {
                    friends[i].position =
                        exitPosition + friendOffsets[i];
                }
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
