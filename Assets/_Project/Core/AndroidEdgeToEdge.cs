using UnityEngine;

public sealed class AndroidEdgeToEdge : MonoBehaviour
{
#if UNITY_ANDROID && !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        var host = new GameObject(nameof(AndroidEdgeToEdge));
        DontDestroyOnLoad(host);
        host.AddComponent<AndroidEdgeToEdge>();
        Enable();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused) Enable();
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused) Enable();
    }
#endif

    public static void Enable()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var bridge = new AndroidJavaClass("com.jigsawsolitaire.android.UnityEdgeToEdge");
            bridge.CallStatic("enable", activity);
        }
        catch (AndroidJavaException exception)
        {
            Debug.LogError($"Android edge-to-edge setup failed: {exception}");
        }
#endif
    }
}