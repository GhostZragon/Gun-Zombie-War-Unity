using UnityEngine;


[DefaultExecutionOrder(-1000)]
public sealed class GameTimeShaderDriver : MonoBehaviour
{
    private static readonly int gameTimeId = Shader.PropertyToID("_GameTime");

    private double elapsed;

    private void OnEnable()
    {
        Shader.EnableKeyword("GAME_TIME_ON");
        Shader.SetGlobalFloat(gameTimeId, (float)elapsed);
    }

    private void OnDisable()
    {
        Shader.DisableKeyword("GAME_TIME_ON");
    }

    private void Update()
    {
        elapsed += GameTime.DeltaTime;
        Shader.SetGlobalFloat(gameTimeId, (float)elapsed);
    }
}