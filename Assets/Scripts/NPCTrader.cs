using UnityEngine;

// Put on the NPC standing on the chest.
public class NPCTrader : Interactable
{
    public int coinsRequired = 15;
    private bool traded;

    protected override void OnPlayerEnter(PlayerInventory inv)
    {
        if (!traded) Say("Press E to talk");
    }

    protected override void Interact(PlayerInventory inv)
    {
        if (traded)
        {
            Say("The chest is open for you. Go on!");
            return;
        }

        if (inv.coins < coinsRequired)
        {
            int left = coinsRequired - inv.coins;
            Say($"Go collect more coins! You need {coinsRequired}. ({inv.coins}/{coinsRequired}, {left} left)");
            return;
        }

        // Spend from the same PlayerInventory balance used by coin pickups.
        if (!inv.RemoveCoins(coinsRequired))
        {
            Say("Not enough coins. Please collect more!");
            return;
        }

        inv.hasKey = true;
        traded = true;
        Say("Great, you got all the coins! Here is the key. Open the chest!");
    }
}