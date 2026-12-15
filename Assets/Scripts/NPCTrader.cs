using UnityEngine;

// Put on the NPC standing on the chest.
public class NPCTrader : Interactable
{
    public int coinsRequired = 15;
    bool traded;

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

        if (inv.coins >= coinsRequired)
        {
            inv.RemoveCoins(coinsRequired);   // NPC takes all the coins
            inv.hasKey = true;                // ...and gives the key
            traded = true;
            Say("Great, you got all the coins! Here is the key. Open the chest!");
        }
        else
        {
            int left = coinsRequired - inv.coins;
            Say($"Go collect more coins! You need {coinsRequired}. ({inv.coins}/{coinsRequired}, {left} left)");
        }
    }
}