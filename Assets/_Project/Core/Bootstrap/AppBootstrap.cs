using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class AppBootstrap : MonoBehaviour
{
    private const string LOADING_PREFAB_PATH = "GameFlow/GameFlowLoading";
    private const string BOOTSTRAP_CONFIG_PATH = "Bootstrap/BootstrapConfig";

    [SerializeField, BoxGroup("Configuration", Order = -30), AssetsOnly]
    [InlineEditor(InlineEditorObjectFieldModes.Foldout)]
    [Tooltip("Uses Resources/Bootstrap/BootstrapConfig when no asset is assigned.")]
    private BootstrapConfig config;

    private GameFlowController controller;
    private GameFlowModel model;

    [ShowInInspector, ReadOnly, FoldoutGroup("Runtime References", false, Order = 20)]
    private SceneLoader sceneLoader;

    [ShowInInspector, ReadOnly, FoldoutGroup("Runtime References")]
    private SceneLoadingView loadingView;
    private CancellationTokenSource lifetime;
    private AsyncLazy initializationOperation;

    public UserController User { get; private set; }
    public GameManager Game { get; private set; }
    public UniTask Initialization => initializationOperation?.Task ?? UniTask.CompletedTask;
    public Exception InitializationError { get; private set; }

    [ShowInInspector, ReadOnly, FoldoutGroup("User Data", false, Order = 10)]
    public string UserSavePath { get; private set; }

    [ShowInInspector, ReadOnly, BoxGroup("Application State", Order = -20)]
    private GameFlowState CurrentState => Game?.State ?? GameFlowState.Preloading;

    [ShowInInspector, ReadOnly, BoxGroup("Application State")]
    private string ActiveScene => SceneManager.GetActiveScene().name;

    [ShowInInspector, ReadOnly, BoxGroup("Application State")]
    private bool IsSceneLoading => sceneLoader != null && sceneLoader.IsLoading;

    [ShowInInspector, ReadOnly, BoxGroup("Application State")]
    private bool IsInitializationRunning => initializationOperation != null && !Initialization.Status.IsCompleted();

    [ShowInInspector, ReadOnly, BoxGroup("Application State"), SuffixLabel("FPS", true)]
    private int AppliedFrameRate => Application.targetFrameRate;

    [ShowInInspector, ReadOnly, FoldoutGroup("User Data")]
    private bool IsUserInitialized => User != null && User.IsInitialized;

    [ShowInInspector, ReadOnly, FoldoutGroup("User Data")]
    private string UserId => User?.Model?.UserId ?? string.Empty;

    [ShowInInspector, ReadOnly, FoldoutGroup("User Data")]
    private int CompletedGames => User?.Model?.CompletedGames ?? 0;

    [ShowInInspector, ReadOnly, FoldoutGroup("Diagnostics", false, Order = 30)]
    private string InitializationMessage => InitializationError?.Message ?? string.Empty;

    public static AppBootstrap Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartApplication()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == SceneNames.PRELOAD || sceneName == SceneNames.MAIN_MENU || sceneName == SceneNames.GAMEPLAY)
        {
            EnsureInitialized();
        }
    }

    public static AppBootstrap EnsureInitialized()
    {
        if (Instance == null)
        {
            new GameObject("AppBootstrap").AddComponent<AppBootstrap>();
        }

        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (config == null)
        {
            config = Resources.Load<BootstrapConfig>(BOOTSTRAP_CONFIG_PATH);
        }
        ApplyFrameRate();
        model = new GameFlowModel();
        sceneLoader = gameObject.AddComponent<SceneLoader>();
        lifetime = new CancellationTokenSource();
        UserSavePath = Path.Combine(Application.persistentDataPath, "UserData", "user.json");
        User = new UserController(new JsonUserRepository(UserSavePath));
        Game = new GameManager(model, User);
        model.OnStateChanged += StateChangedHandler;
        controller = new GameFlowController(model, LoadScene, Game, lifetime.Token);
        Game.OnSaveFailed += SaveFailedHandler;

        SceneLoadingView prefab = config != null ? config.LoadingPrefab : null;
        if (prefab == null)
        {
            prefab = Resources.Load<SceneLoadingView>(LOADING_PREFAB_PATH);
        }
        if (prefab != null)
        {
            loadingView = Instantiate(prefab, transform);
            loadingView.Hide(true);
        }
        else
        {
            Debug.LogError("Loading prefab is missing from Resources: " + LOADING_PREFAB_PATH);
        }

        sceneLoader.OnLoadStarted += LoadStartedHandler;
        sceneLoader.OnProgressChanged += ProgressChangedHandler;
        sceneLoader.OnLoadCompleted += LoadCompletedHandler;
        sceneLoader.OnLoadFailed += LoadFailedHandler;
        SceneManager.sceneLoaded += SceneLoadedHandler;
        BindSceneView(SceneManager.GetActiveScene());
        InitializeAsync().Forget();
    }

    [Button("Apply Frame Rate"), BoxGroup("Runtime Actions", Order = 40)]
    [EnableIf("@UnityEngine.Application.isPlaying && isActiveAndEnabled")]
    private void ApplyFrameRate()
    {
        Application.targetFrameRate = config != null ? config.TargetFrameRate : BootstrapConfig.DEFAULT_TARGET_FRAME_RATE;
    }

    [Button("Retry Initialization"), BoxGroup("Runtime Actions")]
    [EnableIf("@UnityEngine.Application.isPlaying && isActiveAndEnabled && !IsUserInitialized && !IsInitializationRunning")]
    private void RetryInitialization()
    {
        InitializeAsync().Forget();
    }

    public void Bind(GameFlowView view)
    {
        controller.Bind(view);
    }

    public void Unbind(GameFlowView view)
    {
        controller.Unbind(view);
    }

    public UniTask InitializeAsync()
    {
        if (User.IsInitialized)
        {
            return Initialization;
        }

        if (initializationOperation == null || Initialization.Status.IsCompleted())
        {
            initializationOperation = new AsyncLazy(() => InitializeUserAsync(lifetime.Token));
        }

        return Initialization;
    }

    private async UniTask InitializeUserAsync(CancellationToken cancellation)
    {
        InitializationError = null;
        model.SetState(GameFlowState.Preloading);
        loadingView?.Show(0);
        try
        {
            await User.InitializeAsync(cancellation);
            cancellation.ThrowIfCancellationRequested();
            Debug.Log("User data initialized. Completed games: " + User.Model.CompletedGames);
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == SceneNames.PRELOAD)
            {
                LoadScene(SceneNames.MAIN_MENU);
            }
            else
            {
                ApplySceneState(sceneName);
                loadingView?.Hide();
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // The application owner is shutting down.
        }
        catch (Exception exception)
        {
            if (cancellation.IsCancellationRequested)
            {
                return;
            }

            InitializationError = exception;
            loadingView?.Hide();
            model.SetState(GameFlowState.Failed);
            Debug.LogException(exception);
        }
    }

    public void LoadScene(string sceneName)
    {
        if (!User.IsInitialized || model.State == GameFlowState.Saving)
        {
            return;
        }

        sceneLoader.LoadScene(sceneName);
    }

    private void SceneLoadedHandler(Scene scene, LoadSceneMode mode)
    {
        BindSceneView(scene);
        if (!sceneLoader.IsLoading && User.IsInitialized)
        {
            ApplySceneState(scene.name);
        }
    }

    private void BindSceneView(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            GameFlowView view = root.GetComponentInChildren<GameFlowView>(true);
            if (view != null)
            {
                controller.Bind(view);
                return;
            }
        }
    }

    private void ApplySceneState(string sceneName)
    {
        if (sceneName == SceneNames.PRELOAD)
        {
            LoadScene(SceneNames.MAIN_MENU);
            return;
        }

        if (sceneName == SceneNames.GAMEPLAY)
        {
            Game.BeginSession();
        }
        else
        {
            Game.EndSession();
        }
    }

    private void StateChangedHandler(GameFlowState state)
    {
        Time.timeScale = state == GameFlowState.Paused ? 0 : 1;
    }

    private void LoadStartedHandler()
    {
        model.SetState(GameFlowState.Loading);
    }

    private void ProgressChangedHandler(float progress)
    {
        loadingView?.Show(progress);
    }

    private void LoadCompletedHandler(string sceneName)
    {
        ApplySceneState(sceneName);
        loadingView?.Hide();
    }

    private void LoadFailedHandler()
    {
        loadingView?.Hide();
        model.SetState(GameFlowState.Failed);
    }

    private void SaveFailedHandler(Exception exception)
    {
        Debug.LogException(exception);
    }

    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        SceneManager.sceneLoaded -= SceneLoadedHandler;
        model.OnStateChanged -= StateChangedHandler;
        sceneLoader.OnLoadStarted -= LoadStartedHandler;
        sceneLoader.OnProgressChanged -= ProgressChangedHandler;
        sceneLoader.OnLoadCompleted -= LoadCompletedHandler;
        sceneLoader.OnLoadFailed -= LoadFailedHandler;
        Game.OnSaveFailed -= SaveFailedHandler;
        lifetime.Cancel();
        controller.Dispose();
        lifetime.Dispose();
        Time.timeScale = 1;
        Instance = null;
    }
}
