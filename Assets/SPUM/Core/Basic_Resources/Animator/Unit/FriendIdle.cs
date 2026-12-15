using UnityEngine;

public class FriendIdle : MonoBehaviour
{
    private void Start()
    {
        var spum = GetComponent<SPUM_Prefabs>();
        if (!spum.allListsHaveItemsExist()) spum.PopulateAnimationLists();
        spum.OverrideControllerInit();
        spum.PlayAnimation(PlayerState.IDLE, 0);
    }
}
