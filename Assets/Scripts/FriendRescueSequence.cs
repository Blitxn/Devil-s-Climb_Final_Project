using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Collider2D))]
public class FriendRescueSequence : MonoBehaviour
{
    [Header("Rescue Settings")]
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
    public float walkDistance = -2f; // negative = left, positive = right

    [Header("Win Settings")]
    public GameObject youWonScreen;
    public bool pauseOnWin = true;
    public UnityEvent onSequenceEnd;

    private bool rescueStarted = false;
    private PlayerController playerInRange;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        if (friendDialogue == null)
        {
            friendDialogue = GetComponent<FriendDialogue>();

            if (friendDialogue == null)
                friendDialogue = gameObject.AddComponent<FriendDialogue>();
        }

        if (youWonScreen != null)
            youWonScreen.SetActive(false);
    }

    private void Update()
    {
        if (rescueStarted || playerInRange == null || !EPressed())
            return;
        // Find the player's inventory.
        PlayerInventory inventory =
            playerInRange.GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            inventory = playerInRange.GetComponentInChildren<PlayerInventory>();
        }

        if (inventory == null)
        {
            Debug.LogError("PlayerInventory not found on player!");
            return;
        }

        // Check whether the player owns the key.
        if (!inventory.hasKey)
        {
            Debug.Log("You need to collect 15 coins and buy the key first!");
            return;
        }
        // Key is available. Start rescue.
        rescueStarted = true;
        playerController = playerInRange;
        Debug.Log("Key confirmed! Starting rescue!");
        StartCoroutine(RescueSequence());
    }

    private bool EPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        SetPlayerInRange(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        SetPlayerInRange(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            playerInRange = null;
    }

    private void SetPlayerInRange(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        if (player.CompareTag(playerTag) || player.transform.root.CompareTag(playerTag))
            playerInRange = player;
    }

    private IEnumerator RescueSequence()
    {
        Rigidbody2D playerRb = playerController.GetComponent<Rigidbody2D>();

        // Stop the player.
        playerController.enabled = false;

        foreach (Collider2D col in playerController.GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.bodyType = RigidbodyType2D.Kinematic;
        }

        // Friends talk, then the player answers.
        if (lines != null && lines.Length > 0)
        {
            Transform speaker = friendSpeaker;

            if (centerOverAllFriends && friends != null && friends.Length > 0)
                speaker = GetFriendsCenter();

            if (speaker != null)
                yield return StartCoroutine(friendDialogue.ShowDialogue(speaker, lines[0]));
        }

        if (lines != null && lines.Length > 1)
            yield return StartCoroutine(
                friendDialogue.ShowDialogue(playerController.transform, lines[1]));

        // Face the walking direction.
        Face(playerController.transform);

        if (friends != null)
        {
            foreach (Transform friend in friends)
                Face(friend);
        }

        yield return StartCoroutine(WalkTogether());

        if (youWonScreen != null)
            youWonScreen.SetActive(true);
        else
            Debug.LogWarning("You Won Screen is not assigned!");

        onSequenceEnd?.Invoke();

        if (pauseOnWin)
            Time.timeScale = 0f;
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

        GameObject centerObject = new GameObject("FriendsDialoguePosition");
        centerObject.transform.position = center / count;
        return centerObject.transform;
    }

    private void Face(Transform character)
    {
        if (character == null)
            return;

        Vector3 scale = character.localScale;
        scale.x = Mathf.Abs(scale.x) * (walkDistance < 0f ? -1f : 1f);
        character.localScale = scale;
    }

    private IEnumerator WalkTogether()
    {
        float remaining = Mathf.Abs(walkDistance);
        Vector3 direction = Vector3.right * Mathf.Sign(walkDistance);

        while (remaining > 0f)
        {
            float step = Mathf.Min(Mathf.Max(walkSpeed, 0.01f) * Time.deltaTime, remaining);
            remaining -= step;
            Vector3 move = direction * step;

            playerController.transform.position += move;

            // Moves the friends group.
            if (friendSpeaker != null)
                friendSpeaker.position += move;

            // Moves any friends that are not inside that group.
            if (friends != null)
            {
                foreach (Transform friend in friends)
                {
                    if (friend != null &&
                        (friendSpeaker == null || !friend.IsChildOf(friendSpeaker)))
                        friend.position += move;
                }
            }

            yield return null;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}