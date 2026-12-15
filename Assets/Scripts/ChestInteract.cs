using UnityEngine;

// Put on the chest.
public class ChestInteract : Interactable
{
    public SpriteRenderer chestRenderer;
    public Sprite openedSprite;          // optional open-chest sprite
    public GameObject daggerPickupVisual; // optional dagger sprite that appears (can be left empty)
    bool opened;

    protected override void Interact(PlayerInventory inv)
    {
        if (opened) return;

        if (!inv.hasKey)
        {
            Say("The chest is locked. Maybe the guy knows something...");
            return;
        }

        opened = true;
        inv.hasKey = false;     // key is used up
        inv.hasDagger = true;

        if (chestRenderer && openedSprite) chestRenderer.sprite = openedSprite;
        if (daggerPickupVisual) daggerPickupVisual.SetActive(true);
        Say("You found a dagger! Use it on the cracked wall.");
    }
}