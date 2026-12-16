using UnityEngine;

public static class GameTime
{
    private static float scale = 1f;
    public static float Scale => scale;
    private static float original = 0.08f;
    public static void ResetTimeScale() { scale = 1f; }
    public static void SetTimeScale(float scale)
    {
        GameTime.scale = scale;
        Time.fixedDeltaTime = original * (1f - scale);
    }


    public static float DeltaTime => Time.deltaTime * Scale;
    public static float FixedDeltaTime => Time.fixedDeltaTime * Scale;
}
