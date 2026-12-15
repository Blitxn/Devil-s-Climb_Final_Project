using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Serializable]
    public struct FloorBounds
    {
        public string floorName;
        public float minYTrigger; // not used by the closest-floor logic, kept so old data still loads
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;
    }

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0.5f, -10f);
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private float targetOrthographicSize = 1.25f;
    [SerializeField] private bool applyOrthographicSize = true;

    [Header("Floor Override")]
    [Tooltip("-1 = automatic (camera picks the floor the player is on). 0 = Floor 1, 1 = Floor 2, 2 = Floor 3.")]
    [SerializeField] private int forceFloorIndex = -1;

    [Header("Floors (Order from Lowest Floor to Highest Floor)")]
    [SerializeField] private FloorBounds[] floors = new FloorBounds[]
    {
        new FloorBounds
        {
            floorName = "First Floor",
            minYTrigger = -999f,
            minX = -10.6f,
            maxX = 11.0f,
            minY = -5.0f,
            maxY = -2.0f
        },
        new FloorBounds
        {
            floorName = "Second Floor",
            minYTrigger = -1.8f,
            minX = -10.6f,
            maxX = 11.0f,
            minY = -1.6f,
            maxY = 1.1f
        },
        new FloorBounds
        {
            floorName = "Third Floor",
            minYTrigger = 1.2f,
            minX = -10.6f,
            maxX = 11.0f,
            minY = 1.4f,
            maxY = 3.9f
        }
    };

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        ApplyCameraSize();
    }

    private void OnValidate()
    {
        if (cam == null)
        {
            cam = GetComponent<Camera>();
        }
        ApplyCameraSize();
    }

    private void Start()
    {
        // Snap straight to the correct position so the camera
        // doesn't slide in from outside the map on the first frame.
        if (target != null)
        {
            transform.position = GetDesiredPosition();
        }
    }

    private void ApplyCameraSize()
    {
        if (applyOrthographicSize && cam != null && cam.orthographic)
        {
            cam.orthographicSize = Mathf.Max(0.5f, targetOrthographicSize);
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        ApplyCameraSize();

        Vector3 desired = GetDesiredPosition();

        transform.position = Vector3.Lerp(
            transform.position,
            desired,
            1f - Mathf.Exp(-smoothSpeed * Time.deltaTime)
        );
    }

    private Vector3 GetDesiredPosition()
    {
        FloorBounds activeFloor = GetActiveFloor(target.position.y);
        Vector3 desired = target.position + offset;

        if (cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            float effectiveMinX = activeFloor.minX + halfWidth;
            float effectiveMaxX = activeFloor.maxX - halfWidth;
            float effectiveMinY = activeFloor.minY + halfHeight;
            float effectiveMaxY = activeFloor.maxY - halfHeight;

            // If the floor is smaller than the camera view, center on the floor.
            desired.x = (effectiveMinX <= effectiveMaxX)
                ? Mathf.Clamp(desired.x, effectiveMinX, effectiveMaxX)
                : (activeFloor.minX + activeFloor.maxX) * 0.5f;

            desired.y = (effectiveMinY <= effectiveMaxY)
                ? Mathf.Clamp(desired.y, effectiveMinY, effectiveMaxY)
                : (activeFloor.minY + activeFloor.maxY) * 0.5f;
        }

        desired.z = offset.z;
        return desired;
    }

    private FloorBounds GetActiveFloor(float playerY)
    {
        if (floors == null || floors.Length == 0)
        {
            return new FloorBounds
            {
                floorName = "Default",
                minX = -11f,
                maxX = 11f,
                minY = -2.8f,
                maxY = 1.6f
            };
        }

        // Manual override: lock the camera to one floor (useful for testing floor 2).
        if (forceFloorIndex >= 0 && forceFloorIndex < floors.Length)
        {
            return floors[forceFloorIndex];
        }

        // Automatic: choose the floor whose Y range contains the player,
        // or the closest one if the player is between floors (e.g. on a ladder).
        FloorBounds chosen = floors[0];
        float best = float.MaxValue;

        for (int i = 0; i < floors.Length; i++)
        {
            FloorBounds f = floors[i];

            float distance = 0f;
            if (playerY < f.minY) distance = f.minY - playerY;
            else if (playerY > f.maxY) distance = playerY - f.maxY;

            if (distance < best)
            {
                best = distance;
                chosen = f;
            }
        }
        return chosen;
    }

    private void OnDrawGizmosSelected()
    {
        if (floors == null) return;

        for (int i = 0; i < floors.Length; i++)
        {
            FloorBounds f = floors[i];
            Gizmos.color = (i == 0) ? Color.cyan : (i == 1 ? Color.yellow : Color.green);
            Vector3 center = new Vector3((f.minX + f.maxX) * 0.5f, (f.minY + f.maxY) * 0.5f, 0f);
            Vector3 size = new Vector3(Mathf.Max(0f, f.maxX - f.minX), Mathf.Max(0f, f.maxY - f.minY), 0.1f);
            Gizmos.DrawWireCube(center, size);
        }
    }
}