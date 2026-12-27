using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HurtFlash : MonoBehaviour
{
    public string trapTag = "Trap";
    public float flashTime = 0.3f;
    public int lives = 3;
    public TMP_Text livesText;

    private SpriteRenderer[] parts;
    private Color[] normalColors;
    private float safeUntil;

    private void Start()
    {
        parts = GetComponentsInChildren<SpriteRenderer>(true);
        normalColors = new Color[parts.Length];

        for (int i = 0; i < parts.Length; i++)
            normalColors[i] = parts[i].color;

        ShowLives();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsTrap(other.transform)) Hurt();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsTrap(collision.collider.transform)) Hurt();
    }

    private bool IsTrap(Transform thing)
    {
        while (thing != null)
        {
            if (thing.CompareTag(trapTag)) return true;
            thing = thing.parent;
        }
        return false;
    }

    private void Hurt()
    {
        // 1 second of safety, so one trap takes only one life
        if (Time.time < safeUntil) return;
        safeUntil = Time.time + 1f;

        lives--;
        ShowLives();

        if (lives <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        StartCoroutine(FlashRed());
    }

    private void ShowLives()
    {
        if (livesText != null) livesText.text = "Lives: " + lives;
    }

    private IEnumerator FlashRed()
    {
        for (int i = 0; i < parts.Length; i++)
            parts[i].color = new Color(1f, 0.2f, 0.2f, normalColors[i].a);

        yield return new WaitForSeconds(flashTime);

        for (int i = 0; i < parts.Length; i++)
            parts[i].color = normalColors[i];
    }
}