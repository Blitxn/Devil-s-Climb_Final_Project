using UnityEngine;
using TMPro;
public class PlayerInventory : MonoBehaviour
{
    public int coins;
    public bool hasKey;
    public bool hasDagger;

    [Header("Optional UI")]
    public TMP_Text coinText;      // e.g. "Coins: 3/15"
    public int coinsNeeded = 15;

    void Start() => RefreshUI();

    public void AddCoin()
    {
        coins++;
        RefreshUI();
    }

    public void RemoveCoins(int amount)
    {
        coins -= amount;
        RefreshUI();
    }

    void RefreshUI()
    {
        if (coinText != null) coinText.text = $"Coins: {coins}/{coinsNeeded}";
    }
}