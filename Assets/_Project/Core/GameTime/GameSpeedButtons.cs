using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// IMGUI (OnGUI) speed selector that drives <see cref="GameTime"/>.
/// Just add this component to any GameObject. No Canvas or setup needed.
/// </summary>
public sealed class GameSpeedButtons : MonoBehaviour
{
    [SerializeField] private float[] speeds = { 1f, 2f, 3f };
    [SerializeField] private Vector2 position = new Vector2(10f, 10f);
    [SerializeField] private Vector2 buttonSize = new Vector2(50f, 30f);

    [Button]
    private void SetTime(int time = 1)
    {
        GameTime.SetTimeScale(Mathf.Max(0.5f, time));
    }
}