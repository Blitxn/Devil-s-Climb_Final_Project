using System.Collections.Generic;
using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Base class: detects the player by DISTANCE (no trigger collider needed) and listens for the E key.
// The player object (or its collider child) must be tagged "Player".
// Messages are drawn on screen above this object's head (no extra setup needed).
public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction")]
    public float interactRange = 3f;      // select the object to see a yellow circle in the Scene view

    [Header("Speech text above head")]
    public float textHeight = 2f;         // how high above the object's position (world units)
    public int textSize = 22;             // font size in pixels

    [Header("Optional: use your own UI text instead")]
    public GameObject promptUI;
    public TMP_Text messageText;
    public float messageTime = 4f;

    static readonly List<Interactable> all = new List<Interactable>();
    void OnEnable() { all.Add(this); }
    void OnDisable() { all.Remove(this); }

    protected PlayerInventory player;
    Transform playerTransform;
    string currentMessage = "";
    GUIStyle style;

    protected abstract void Interact(PlayerInventory inv);
    protected virtual void OnPlayerEnter(PlayerInventory inv) { }

    void Update()
    {
        if (playerTransform == null)
        {
            var go = GameObject.FindWithTag("Player");
            if (go != null) playerTransform = go.transform;
        }

        bool inRange = false;
        if (playerTransform != null)
        {
            float d = DistanceToPlayer();
            inRange = d <= interactRange;

            // Only the CLOSEST interactable in range reacts (so chest and NPC don't overlap).
            if (inRange)
            {
                foreach (var other in all)
                {
                    if (other == this) continue;
                    float od = other.DistanceToPlayer();
                    if (od <= other.interactRange && od < d) { inRange = false; break; }
                }
            }
        }

        if (inRange && player == null)
        {
            var inv = playerTransform.GetComponentInParent<PlayerInventory>();
            if (inv == null) inv = playerTransform.GetComponentInChildren<PlayerInventory>();
            if (inv == null) inv = FindFirstObjectByType<PlayerInventory>();
            if (inv == null)
            {
                Debug.LogWarning("[Interactable] Player is near, but no PlayerInventory script found in the scene!");
                return;
            }
            player = inv;
            if (promptUI) promptUI.SetActive(true);
            OnPlayerEnter(inv);
        }
        else if (!inRange && player != null)
        {
            player = null;
            if (promptUI) promptUI.SetActive(false);
            CancelInvoke(nameof(ClearMessage));
            ClearMessage();
        }

        if (player != null && InteractPressed())
            Interact(player);
    }

    float DistanceToPlayer()
    {
        if (playerTransform == null) return float.MaxValue;
        return Vector2.Distance(playerTransform.position, transform.position);
    }

    bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    protected void Say(string msg)
    {
        Debug.Log(msg);
        currentMessage = msg;
        if (messageText) messageText.text = msg;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), messageTime);
    }

    void ClearMessage()
    {
        currentMessage = "";
        if (messageText) messageText.text = "";
    }

    // Draws the message on screen, just above the object's head.
    void OnGUI()
    {
        if (string.IsNullOrEmpty(currentMessage) || messageText != null) return;
        var cam = Camera.main;
        if (cam == null) return;

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.LowerCenter;
            style.wordWrap = true;
            style.fontStyle = FontStyle.Bold;
        }
        style.fontSize = textSize;

        Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up * textHeight);
        if (sp.z < 0) return;

        float w = 420f;
        float h = style.CalcHeight(new GUIContent(currentMessage), w);
        var rect = new Rect(sp.x - w / 2f, Screen.height - sp.y - h, w, h);

        // black outline so it is readable on any background
        style.normal.textColor = Color.black;
        for (int dx = -2; dx <= 2; dx += 2)
            for (int dy = -2; dy <= 2; dy += 2)
                if (dx != 0 || dy != 0)
                    GUI.Label(new Rect(rect.x + dx, rect.y + dy, rect.width, rect.height), currentMessage, style);

        style.normal.textColor = Color.white;
        GUI.Label(rect, currentMessage, style);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position + Vector3.up * textHeight, 0.08f);
    }
}