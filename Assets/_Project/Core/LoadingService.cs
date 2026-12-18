using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingService : MonoSingleton<LoadingService>
{
    [SerializeField] private float fadeDuration = 0.25f;

    public bool IsLoading { get; private set; }

    public async UniTask LoadScene(string sceneName)
    {
        if (IsLoading) return;

        IsLoading = true;

        try
        {
            await TransitionService.Instance.FadeIn(fadeDuration);

            await SceneManager.LoadSceneAsync(sceneName);

            await UniTask.NextFrame();
        }
        finally
        {
            try
            {
                await TransitionService.Instance.FadeOut(fadeDuration);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }

    public UniTask ReloadScene()
    {
        return LoadScene(SceneManager.GetActiveScene().name);
    }
}