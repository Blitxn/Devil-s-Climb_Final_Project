using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class FriendRescueSequence : MonoBehaviour
{
    [Serializable]
    public struct Line
    {
        public bool playerSpeaks;
        [TextArea(1, 3)] public string text;
    }
    [Header("Coin Requirement")]
    [SerializeField] private int requiredCoins = 15;

    [Header("Who is in the scene")]
    [Tooltip("The friend whose head the friend text appears above (e.g. the middle one).")]
    [SerializeField] private Transform friendSpeaker;
    [Tooltip("Drag ALL friend root objects here. They turn around and walk out with the player.")]
    [SerializeField] private Transform[] friends;
    [Tooltip("Tick to put the friend text in the middle of all friends, as if all three say it.")]
    [SerializeField] private bool centerOverAllFriends = true;
    [Tooltip("Drag your PlayerController here so it doesn't fight the walk-out.")]
    [SerializeField] private MonoBehaviour playerController;
    [SerializeField] private string playerTag = "Player";

    [Header("Dialogue")]
    [SerializeField] private Line[] lines = new Line[]
    {
        new Line { playerSpeaks = false, text = "Thank you for saving us!" },
        new Line { playerSpeaks = true,  text = "It's okay now. Let's get out of here!" }
    };
    [SerializeField] private float secondsPerLine = 2.5f;
    [Tooltip("Space or click skips to the next line.")]
    [SerializeField] private bool allowSkip = true;

    [Header("Bubble look")]
    [SerializeField] private float fontSize = 1.6f;
    [SerializeField] private float maxTextWidth = 3f;
    [SerializeField] private float padding = 0.15f;
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private Color bubbleColor = new Color(0f, 0f, 0f, 0.75f);
    [SerializeField] private Vector3 friendHeadOffset = new Vector3(0f, 1.4f, 0f);
    [SerializeField] private Vector3 playerHeadOffset = new Vector3(-0.2f, 0.6f, 0f);

    [Header("Walk out")]
    [Tooltip("-1 = walk left, 1 = walk right")]
    [SerializeField] private int walkDirection = -1;
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float walkDuration = 4f;
    [Tooltip("Tick if the player faces the wrong way after turning.")]
    [SerializeField] private bool invertPlayerFacing = false;
    [Tooltip("SPUM characters usually face LEFT at Scale X = 1. Untick if the friends face the wrong way.")]
    [SerializeField] private bool friendsFaceLeftByDefault = true;
    [SerializeField] private bool returnControlAtEnd = true;

    [Header("You Won screen")]
    [Tooltip("Drag your YouWon panel (inside the Canvas) here. It appears after everyone walks out.")]
    [SerializeField] private GameObject youWonScreen;
    [Tooltip("Freeze the game when the win screen appears.")]
    [SerializeField] private bool pauseOnWin = false;

    [Header("When everything is finished")]
    public UnityEvent onSequenceEnd;

    private class Bubble
    {
        public GameObject root;
        public TextMeshPro text;
        public SpriteRenderer bg;
        public Transform follow;
        public Vector3 offset;
    }

    private Bubble friendBubble;
    private Bubble playerBubble;
    private Rigidbody2D playerBody;
    private Transform friendsCenter;
    private bool started;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        friendBubble = CreateBubble("FriendBubble");
        playerBubble = CreateBubble("PlayerBubble");
        friendsCenter = new GameObject("FriendsCenter").transform;
        UpdateFriendsCenter();

        if (youWonScreen != null) youWonScreen.SetActive(false);
    }

    private void UpdateFriendsCenter()
    {
        Vector3 sum = Vector3.zero;
        int count = 0;
        foreach (Transform f in friends)
        {
            if (f == null) continue;
            sum += f.position;
            count++;
        }

        if (count > 0) friendsCenter.position = sum / count;
        else if (friendSpeaker != null) friendsCenter.position = friendSpeaker.position;
        else friendsCenter.position = transform.position;
    }

    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (started) return;

        bool isPlayer = other.CompareTag(playerTag) ||
                        (other.transform.parent != null &&
                        other.transform.parent.CompareTag(playerTag));

        if (!isPlayer) return;

        // Find PlayerController
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null) return;

        // Check coin requirement
        if (player.coins < requiredCoins)
        {
            Debug.Log("You need " + requiredCoins +
                    " coins to rescue your friends! You have " +
                    player.coins + " coins.");

            return;
        }

        playerBody = other.attachedRigidbody;

        if (playerBody == null)
            playerBody = other.GetComponentInParent<Rigidbody2D>();

        if (playerBody == null) return;

        Debug.Log("Enough coins! Starting friend rescue.");

        started = true;
        StartCoroutine(Run());
    }


    private void LateUpdate()
    {
        UpdateFriendsCenter();
        FollowTarget(friendBubble);
        FollowTarget(playerBubble);
    }

    private void FollowTarget(Bubble b)
    {
        if (b == null || b.root == null || b.follow == null)
            return;

        if (b.root.activeSelf)
        {
            b.root.transform.position = b.follow.position + b.offset;
        }
    }

    private IEnumerator Run()
    {
        // 1. Freeze the player
        if (playerController != null) playerController.enabled = false;
        playerBody.linearVelocity = Vector2.zero;

        // 2. Talk. Only the current speaker's bubble is visible.
        foreach (Line line in lines)
        {
            if (line.playerSpeaks)
            {
                friendBubble.root.SetActive(false);
                ShowBubble(playerBubble, playerBody.transform, playerHeadOffset, line.text);
            }
            else
            {
                playerBubble.root.SetActive(false);
                Transform friendTarget = centerOverAllFriends ? friendsCenter : (friendSpeaker != null ? friendSpeaker : friendsCenter);
                ShowBubble(friendBubble, friendTarget, friendHeadOffset, line.text);
            }

            yield return WaitOrSkip(secondsPerLine);
        }

        friendBubble.root.SetActive(false);
        playerBubble.root.SetActive(false);
        Debug.Log("FriendRescue: dialogue finished, turning around.");

        // 3. Turn around
        Face(playerBody.transform, walkDirection, !invertPlayerFacing);
        foreach (Transform f in friends)
        {
            if (f != null) Face(f, walkDirection, !friendsFaceLeftByDefault);
        }
        PlayFriendAnimation(true);

        // 4. Walk out together
        Debug.Log("FriendRescue: walking out.");
        float elapsed = 0f;
        while (elapsed < walkDuration)
        {
            float dx = walkDirection * walkSpeed;
            playerBody.linearVelocity = new Vector2(dx, playerBody.linearVelocity.y);

            foreach (Transform f in friends)
            {
                if (f != null) f.position += Vector3.right * dx * Time.deltaTime;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        playerBody.linearVelocity = new Vector2(0f, playerBody.linearVelocity.y);
        PlayFriendAnimation(false);

        // 5. You Won
        Debug.Log("FriendRescue: showing You Won screen.");
        if (youWonScreen == null) Debug.LogWarning("FriendRescue: You Won Screen is not assigned.");

        if (youWonScreen != null)
        {
            youWonScreen.SetActive(true);
            if (pauseOnWin) Time.timeScale = 0f;
        }
        else if (returnControlAtEnd && playerController != null)
        {
            playerController.enabled = true;
        }

        onSequenceEnd?.Invoke();
    }

    // Hook this to the Restart button's OnClick.
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator WaitOrSkip(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            if (allowSkip)
            {
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) yield break;
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) yield break;
            }
            t += Time.deltaTime;
            yield return null;
        }
    }

    private void Face(Transform t, int direction, bool facesRightAtPositiveScale)
    {
        float sign = facesRightAtPositiveScale ? direction : -direction;
        Vector3 s = t.localScale;
        s.x = Mathf.Abs(s.x) * sign;
        t.localScale = s;
    }

    private void PlayFriendAnimation(bool moving)
    {
        foreach (Transform f in friends)
        {
            if (f == null) continue;
            SPUM_Prefabs spum = f.GetComponent<SPUM_Prefabs>();
            if (spum != null)
            {
                try
                {
                    spum.PlayAnimation(moving ? PlayerState.MOVE : PlayerState.IDLE, 0);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("FriendRescue: friend animation failed: " + e.Message);
                }
            }
        }
    }

    private Bubble CreateBubble(string bubbleName)
    {
        Bubble b = new Bubble();
        b.root = new GameObject(bubbleName);

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(b.root.transform, false);
        b.bg = bgObj.AddComponent<SpriteRenderer>();
        Texture2D white = Texture2D.whiteTexture;
        b.bg.sprite = Sprite.Create(
            white,
            new Rect(0, 0, white.width, white.height),
            new Vector2(0.5f, 0.5f),
            white.width);
        b.bg.color = bubbleColor;
        b.bg.sortingOrder = 100;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(b.root.transform, false);
        b.text = textObj.AddComponent<TextMeshPro>();
        b.text.fontSize = fontSize;
        b.text.alignment = TextAlignmentOptions.Center;
        b.text.color = textColor;
        b.text.textWrappingMode = TextWrappingModes.Normal;
        b.text.rectTransform.sizeDelta = new Vector2(maxTextWidth, 1f);
        b.text.sortingOrder = 101;

        b.root.SetActive(false);
        return b;
    }

    private void ShowBubble(Bubble b, Transform target, Vector3 offset, string message)
    {
        b.follow = target;
        b.offset = offset;
        b.root.SetActive(true);

        b.text.text = message;
        b.text.ForceMeshUpdate();

        Bounds tb = b.text.textBounds;
        b.bg.transform.localPosition = tb.center;
        b.bg.transform.localScale = new Vector3(tb.size.x + padding * 2f, tb.size.y + padding * 2f, 1f);

        b.root.transform.position = target.position + offset;
    }
}