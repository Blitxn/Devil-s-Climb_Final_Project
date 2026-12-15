using UnityEngine;

public class DartWall : MonoBehaviour
{
    public GameObject dartPrefab;
    public Vector2 shootDirection = Vector2.left;
    public float spawnOffset = 0.5f;

    [Header("When it shoots")]
    public bool onlyWhenClimbing = true;
    public float rangeX = 3f;
    public float rangeY = 3f;
    public float fireInterval = 1.5f;

    PlayerController player;
    float nextFire;
    float nextLog;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        if (player == null) Debug.LogError("DartWall: no PlayerController found in the scene!");
        if (dartPrefab == null) Debug.LogError("DartWall: Dart Prefab is empty!");
    }

    void Update()
    {
        if (player == null || dartPrefab == null) return;

        Vector2 d = player.transform.position - transform.position;
        bool inRange = Mathf.Abs(d.x) <= rangeX && Mathf.Abs(d.y) <= rangeY;
        bool climbing = player.IsClimbing;

        if (Time.time >= nextLog)
        {
            nextLog = Time.time + 1f;
            Debug.Log("DartWall: inRange=" + inRange + "  climbing=" + climbing);
        }

        if (!inRange) return;
        if (onlyWhenClimbing && !climbing) return;
        if (Time.time < nextFire) return;

        nextFire = Time.time + fireInterval;
        Vector2 dir = shootDirection.normalized;
        Vector3 pos = transform.position + (Vector3)(dir * spawnOffset);
        GameObject dart = Instantiate(dartPrefab, pos, Quaternion.identity);
        dart.GetComponent<Dart>().SetDirection(dir);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(rangeX * 2f, rangeY * 2f, 0f));
    }
}