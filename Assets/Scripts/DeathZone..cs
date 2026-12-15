using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// Put on an empty object with a Box Collider 2D (Is Trigger ticked), placed below a pit.
// When the player falls into it, they lose hearts and/or the level restarts.
public class DeathZone : MonoBehaviour
{
    [Header("Hearts")]
    public int heartsToLose = 3;                    // 3 = lose all three hearts
    public string damageMethodName = "TakeDamage";  // method on your player script that removes hearts

    [Header("Restart")]
    public bool restartLevel = true;                // reload the scene after the player dies
    public float restartDelay = 1f;

    public UnityEvent onPlayerFell;                 // or hook your own function here

    bool done;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done || !other.CompareTag("Player")) return;
        done = true;

        Debug.Log("[DeathZone] player fell");
        onPlayerFell?.Invoke();

        if (heartsToLose > 0 && !string.IsNullOrEmpty(damageMethodName))
            other.transform.root.BroadcastMessage(damageMethodName, heartsToLose, SendMessageOptions.DontRequireReceiver);

        if (restartLevel) StartCoroutine(Restart());
    }

    IEnumerator Restart()
    {
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDrawGizmos()
    {
        var c = GetComponent<BoxCollider2D>();
        if (c == null) return;
        Gizmos.color = new Color(1f, 0f, 0f, 0.35f);
        Gizmos.DrawCube(c.bounds.center, c.bounds.size);
    }
}
