using UnityEngine;
using TMPro;
public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory")]
    public int coins = 0;
    public bool hasKey = false;
    public bool hasDagger = false;

    [Header("Coin Settings")]
    public int coinsNeeded = 15;

    [Header("Optional UI")]
    public TMP_Text coinText;

    private void Start()
    {
        RefreshUI();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        coins += amount;

        RefreshUI();

        Debug.Log("Coins collected. Total: " + coins);
    }

    public void AddCoin()
    {
        AddCoins(1);
    }

    public bool RemoveCoins(int amount)
    {
        if (amount <= 0 || coins < amount)
        {
            Debug.Log("Not enough coins!");
            return false;
        }

        coins -= amount;

        RefreshUI();

        Debug.Log("Coins remaining: " + coins);

        return true;
    }

    // Called when the player interacts with the key board.
    public bool BuyKey()
    {
        if (hasKey)
        {
            Debug.Log("You already have the key!");
            return false;
        }

        if (coins < coinsNeeded)
        {
            Debug.Log("You need 15 coins to buy the key!");
            return false;
        }

        if (!RemoveCoins(coinsNeeded))
            return false;

        hasKey = true;

        RefreshUI();

        Debug.Log("Key purchased successfully!");

        return true;
    }

    public void RefreshUI()
    {
        if (coinText != null)
        {
            coinText.text = $"Coins: {coins}/{coinsNeeded}";
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateCoinCounter(coins);
        }
    }
}