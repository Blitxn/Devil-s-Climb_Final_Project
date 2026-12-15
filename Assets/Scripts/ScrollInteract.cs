using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ScrollInteract : MonoBehaviour
{
    [TextArea(3, 8)] public string message = "You found a scroll!";
    public GameObject messagePanel;
    public TMP_Text messageText;
    public GameObject pressEHint;

    bool playerNear;
    bool opened;

    void Start()
    {
        if (messagePanel != null) messagePanel.SetActive(false);
        if (pressEHint != null) pressEHint.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed. Player near scroll: " + playerNear);

            if (!playerNear) return;

            opened = !opened;
            if (messageText != null) messageText.text = message;
            if (messagePanel != null) messagePanel.SetActive(opened);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered the scroll: " + other.name);
        if (other.GetComponentInParent<PlayerController>() == null) return;
        playerNear = true;
        if (pressEHint != null) pressEHint.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        playerNear = false;
        opened = false;
        if (messagePanel != null) messagePanel.SetActive(false);
        if (pressEHint != null) pressEHint.SetActive(false);
    }
}