using UnityEngine;

// Put on the breakable wall (with a trigger Collider2D bigger than the wall + a solid collider on a child or the same object).
public class BreakableWall : Interactable
{
    public GameObject friendsToFree;   // optional: friends hidden/locked behind the wall
    public GameObject breakEffect;     // optional particle prefab

    protected override void Interact(PlayerInventory inv)
    {
        if (!inv.hasDagger)
        {
            Say("This wall looks weak, but you need something sharp.");
            return;
        }

        if (breakEffect) Instantiate(breakEffect, transform.position, Quaternion.identity);
        if (friendsToFree) friendsToFree.SetActive(true);
        Destroy(gameObject);
    }
}