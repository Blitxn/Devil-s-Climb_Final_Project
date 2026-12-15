using System.Collections.Generic;
using UnityEngine;

public class FloorCheckpointManager : MonoBehaviour
{
    public static FloorCheckpointManager Instance { get; private set; }

    [System.Serializable]
    public class FloorSpawnEntry
    {
        public int floorNumber = 1;
        public Transform floorRespawnPoint;
    }

    [Header("Player & Default Door Spawn")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform doorRespawnPoint;
    [SerializeField] private string playerTag = "Player";

    [Header("Floor & Checkpoint State")]
    [Tooltip("Current floor the player is on (1, 2, 3, 4...).")]
    [SerializeField] private int currentFloor = 1;
    [Tooltip("True once the player reaches Floor 2's checkpoint flag.")]
    [SerializeField] private bool reachedFloor2Checkpoint = false;
    [Tooltip("Latest active checkpoint transform reached by the player.")]
    [SerializeField] private Transform activeCheckpointPoint;

    [Header("Per-Floor Spawn Points")]
    [SerializeField] private List<FloorSpawnEntry> floorSpawns = new List<FloorSpawnEntry>();

    private readonly Dictionary<int, Transform> floorSpawnMap = new Dictionary<int, Transform>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        RebuildFloorMap();

        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag(playerTag);
            if (p != null) playerTransform = p.transform;
        }
    }

    private void OnValidate()
    {
        RebuildFloorMap();
    }

    private void RebuildFloorMap()
    {
        floorSpawnMap.Clear();
        foreach (FloorSpawnEntry entry in floorSpawns)
        {
            if (entry != null && entry.floorRespawnPoint != null)
            {
                floorSpawnMap[entry.floorNumber] = entry.floorRespawnPoint;
            }
        }
    }

    public void SetCurrentFloor(int floor)
    {
        currentFloor = Mathf.Max(1, floor);
    }

    public void ReachCheckpoint(int checkpointFloor, Transform spawnPoint)
    {
        if (spawnPoint != null)
        {
            activeCheckpointPoint = spawnPoint;
        }

        if (checkpointFloor >= 2)
        {
            reachedFloor2Checkpoint = true;
        }

        if (checkpointFloor > currentFloor)
        {
            currentFloor = checkpointFloor;
        }
    }

    // Call this when the player dies (or hook it up to your player's death/respawn flow)
    public void RespawnPlayer()
    {
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag(playerTag);
            if (p != null) playerTransform = p.transform;
            if (playerTransform == null) return;
        }

        Transform targetPoint = ResolveRespawnPoint();
        if (targetPoint == null) return;

        // Zero velocity so the player doesn't carry falling momentum into the respawn point
        Rigidbody2D rb = playerTransform.GetComponentInChildren<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        playerTransform.position = targetPoint.position;
    }

    private Transform ResolveRespawnPoint()
    {
        // Floor 1 and Floor 2: respawn at the door unless already past/using a lower floor rule
        if (currentFloor <= 1)
        {
            return doorRespawnPoint;
        }

        if (currentFloor == 2)
        {
            if (reachedFloor2Checkpoint && activeCheckpointPoint != null)
            {
                return activeCheckpointPoint;
            }
            if (floorSpawnMap.TryGetValue(2, out Transform f2))
            {
                return f2;
            }
            return doorRespawnPoint;
        }

        // Floor 3 or higher: respawn 1 floor below
        int targetFloor = currentFloor - 1;

        if (targetFloor == 2)
        {
            if (reachedFloor2Checkpoint && activeCheckpointPoint != null)
            {
                return activeCheckpointPoint;
            }
            if (floorSpawnMap.TryGetValue(2, out Transform f2))
            {
                return f2;
            }
        }

        if (floorSpawnMap.TryGetValue(targetFloor, out Transform lowerFloorPoint))
        {
            return lowerFloorPoint;
        }

        return activeCheckpointPoint != null ? activeCheckpointPoint : doorRespawnPoint;
    }
}
