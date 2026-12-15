using UnityEngine;

public static class TrapTimer
{
    // One cycle = hidden for hiddenTime, then visible for visibleTime
    public static float hiddenTime = 2f;
    public static float visibleTime = 1.5f;

    public static float Cycle => hiddenTime + visibleTime;

    // True while traps should be showing
    public static bool IsVisible
    {
        get
        {
            float t = Time.time % Cycle;
            return t >= hiddenTime;
        }
    }
}
