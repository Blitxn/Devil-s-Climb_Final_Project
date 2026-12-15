using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisappearingPlatformGroup2D : MonoBehaviour
{
    public enum GapMode
    {
        AllAssignedBricks,
        CenterAroundPlayer,
        FromStartIndex
    }

    [Header("Gap Size & Bricks")]
    [SerializeField] private GapMode gapMode = GapMode.AllAssignedBricks;
    [SerializeField, Min(1)] private int gapBrickCount = 2;
    [SerializeField, Min(0)] private int startIndex = 0;
    [SerializeField] private List<GameObject> brickObjects = new List<GameObject>();

    [Header("Timing")]
    [Tooltip("0 = disappears immediately on step. Small value like 0.05-0.15 = near-instant snap.")]
    [SerializeField] private float disappearDelay = 0.05f;
    [SerializeField] private bool respawnPlatform = true;
    [SerializeField] private float respawnDelay = 3.0f;

    [Header("Player Detection")]
    [SerializeField] private string playerTag = "Player";

    [Header("Optional Fall Death (Leave Off If Using DeathZone)")]
    [SerializeField] private bool killPlayerAfterFalling = false;
    [SerializeField] private float fallDeathDelay = 0.6f;

    private readonly List<GameObject> activeGapBricks = new List<GameObject>();
    private bool isTriggered;

    private void Awake()
    {
        if (brickObjects == null || brickObjects.Count == 0)
        {
            brickObjects = new List<GameObject>();
            foreach (Collider2D col in GetComponentsInChildren<Collider2D>(true))
            {
                if (col.gameObject != gameObject && !brickObjects.Contains(col.gameObject))
                {
                    brickObjects.Add(col.gameObject);
                }
            }

            brickObjects.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryTrigger(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryTrigger(collision.collider);
    }

    private void TryTrigger(Collider2D other)
    {
        if (isTriggered || brickObjects.Count == 0) return;

        bool isPlayer = other.CompareTag(playerTag) ||
                        (other.transform.parent != null && other.transform.parent.CompareTag(playerTag));
        if (!isPlayer) return;

        BuildGapList(other.transform.position.x);
        if (activeGapBricks.Count == 0) return;

        isTriggered = true;
        StartCoroutine(SuddenDisappearSequence(other.transform.root));
    }

    private void BuildGapList(float playerX)
    {
        activeGapBricks.Clear();

        List<GameObject> validBricks = new List<GameObject>();
        foreach (GameObject b in brickObjects)
        {
            if (b != null) validBricks.Add(b);
        }

        if (validBricks.Count == 0) return;

        if (gapMode == GapMode.AllAssignedBricks)
        {
            activeGapBricks.AddRange(validBricks);
            return;
        }

        int count = Mathf.Clamp(gapBrickCount, 1, validBricks.Count);

        if (gapMode == GapMode.FromStartIndex)
        {
            int clampedStart = Mathf.Clamp(startIndex, 0, Mathf.Max(0, validBricks.Count - count));
            for (int i = clampedStart; i < clampedStart + count; i++)
            {
                activeGapBricks.Add(validBricks[i]);
            }
            return;
        }

        int closestIndex = 0;
        float bestDist = Mathf.Abs(validBricks[0].transform.position.x - playerX);
        for (int i = 1; i < validBricks.Count; i++)
        {
            float d = Mathf.Abs(validBricks[i].transform.position.x - playerX);
            if (d < bestDist)
            {
                bestDist = d;
                closestIndex = i;
            }
        }

        int left = closestIndex;
        int right = closestIndex;
        activeGapBricks.Add(validBricks[closestIndex]);

        while (activeGapBricks.Count < count)
        {
            bool canLeft = left - 1 >= 0;
            bool canRight = right + 1 < validBricks.Count;

            if (!canLeft && !canRight) break;

            if (canLeft && canRight)
            {
                float leftDist = Mathf.Abs(validBricks[left - 1].transform.position.x - playerX);
                float rightDist = Mathf.Abs(validBricks[right + 1].transform.position.x - playerX);
                if (leftDist <= rightDist)
                {
                    left--;
                    activeGapBricks.Add(validBricks[left]);
                }
                else
                {
                    right++;
                    activeGapBricks.Add(validBricks[right]);
                }
            }
            else if (canLeft)
            {
                left--;
                activeGapBricks.Add(validBricks[left]);
            }
            else
            {
                right++;
                activeGapBricks.Add(validBricks[right]);
            }
        }
    }

    private IEnumerator SuddenDisappearSequence(Transform playerRoot)
    {
        if (disappearDelay > 0f)
        {
            yield return new WaitForSeconds(disappearDelay);
        }

        // Sudden disappearance: turn off colliders and renderers all at once
        foreach (GameObject brick in activeGapBricks)
        {
            SetBrickActive(brick, false);
        }

        if (killPlayerAfterFalling && playerRoot != null)
        {
            yield return new WaitForSeconds(fallDeathDelay);
            playerRoot.SendMessage("Die", SendMessageOptions.DontRequireReceiver);
            playerRoot.SendMessage("TakeDamage", 999, SendMessageOptions.DontRequireReceiver);
        }

        if (respawnPlatform && respawnDelay > 0f)
        {
            yield return new WaitForSeconds(respawnDelay);
            foreach (GameObject brick in activeGapBricks)
            {
                SetBrickActive(brick, true);
            }
        }

        activeGapBricks.Clear();
        isTriggered = false;
    }

    private void SetBrickActive(GameObject brick, bool active)
    {
        if (brick == null) return;

        foreach (Collider2D col in brick.GetComponentsInChildren<Collider2D>(true))
        {
            col.enabled = active;
        }

        foreach (SpriteRenderer sr in brick.GetComponentsInChildren<SpriteRenderer>(true))
        {
            sr.enabled = active;
        }
    }
}