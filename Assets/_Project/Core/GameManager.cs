using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameManager : MonoSingleton<GameManager>
{
    public UserController User { get; private set; }
    public bool IsReady => User != null && User.IsInitialized;
    public event Action<Exception> OnSaveFailed;

    //[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == SceneNames.GAMEPLAY && Instance == null)
        {
            var root = new GameObject(nameof(GameManager));
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<GameManager>();
        }
    }

    protected override void OnSingletonAwake()
    {
        Application.targetFrameRate = 60;
        string path = Path.Combine(Application.persistentDataPath, "UserData", "user.json");
        User = new UserController(new JsonUserRepository(path));
        InitializeAsync(destroyCancellationToken).Forget();
    }

    private async UniTask InitializeAsync(CancellationToken cancellation)
    {
        try
        {
            await User.InitializeAsync(cancellation);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { return; }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }
}
