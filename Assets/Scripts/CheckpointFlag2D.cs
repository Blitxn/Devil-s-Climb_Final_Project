using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CheckpointFlag2D : MonoBehaviour
{
    [SerializeField] private int checkpointFloor = 2;
    [SerializeField] private Transform customSpawnPoint;
    [SerializeField] private string playerTag = "Player";

    [Header("Optional Visual Feedback")]
    [SerializeField] private SpriteRenderer flagRenderer;
    [SerializeField] private Color activatedColor = Color.green;

    private bool activated;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (flagRenderer == null)
        {
            flagRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        bool isPlayer = other.CompareTag(playerTag) ||
                        (other.transform.parent != null && other.transform.parent.CompareTag(playerTag));
        if (!isPlayer) return;

        activated = true;
        if (flagRenderer != null)
        {
            flagRenderer.color = activatedColor;
        }

        Transform point = customSpawnPoint != null ? customSpawnPoint : transform;
        if (FloorCheckpointManager.Instance != null)
        {
            FloorCheckpointManager.Instance.ReachCheckpoint(checkpointFloor, point);
        }
    }
}
