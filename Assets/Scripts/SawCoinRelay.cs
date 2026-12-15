using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SawCoinRelay : MonoBehaviour
{
    [SerializeField] private SawTrap2D sawTrap;
    [SerializeField] private string playerTag = "Player";

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        bool isPlayer = other.CompareTag(playerTag) ||
                        (other.transform.parent != null && other.transform.parent.CompareTag(playerTag));
        if (!isPlayer || sawTrap == null) return;

        sawTrap.ActivateFromCoin();
    }
}