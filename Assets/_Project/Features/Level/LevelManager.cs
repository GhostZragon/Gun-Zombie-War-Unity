using System;
using Cysharp.Threading.Tasks;
using Unity.AI.Navigation;
using UnityEngine.SceneManagement;
using UnityEngine;
public enum GameState
{
    Init,Idle,Playing,Complete,Failed
}
public class LevelManager : MonoSingleton<LevelManager>
{
    [SerializeField] private LevelConfig levelConfig;
#if UNITY_EDITOR
    [SerializeField] private bool overrideLevelIndex;
    [SerializeField, Min(0)] private int levelIndexOverride;
#endif
    private GameState gameState;
    public event Action<GameState> GameStateChanged;
    public PlayerController player;
    public EnemySpawner enemySpawner;

    public LevelService Current { get; private set; }
    public AreaManager Areas { get; private set; }

    public static int LevelIndex => selectedLevel ?? 0;
    private static int? selectedLevel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSelection()
    {
        selectedLevel = null;
    }

    public static void SetLevel(int index)
    {
        selectedLevel = index;
    }

    public GameState CurrentGameState => gameState;
    public bool HasNextLevel => levelConfig && LevelIndex >= 0 && LevelIndex < levelConfig.LevelCount - 1;

    public bool TryNextLevel()
    {
        if (!HasNextLevel)
            return false;

        SetLevel(LevelIndex + 1);
        return true;
    }

    protected override void OnSingletonAwake()
    {
        base.OnSingletonAwake();
        enemySpawner.OnEnemyClearAll += OnWinArea;
        GlobalEvent.Subscribe<PlayerDiedEvent>(OnLoseHandle);
    }

    protected override void OnSingletonDestroyed()
    {
        base.OnSingletonDestroyed();
        enemySpawner.OnEnemyClearAll -= OnWinArea;
        GlobalEvent.Unsubscribe<PlayerDiedEvent>(OnLoseHandle);
    }
    private void OnLoseHandle(PlayerDiedEvent evt)
    {
        Debug.Log("Player Death");
        ChangeGameState(GameState.Failed);
        // play lose music
    }

    private void OnWinArea()
    {
        enemySpawner.AllowSpawned = false;
        Areas.ClearCurrent();

        if(Areas.CurrentIndex >= Current.GetAreaCount() - 1)
        {
            Debug.Log($"[LevelManager] Game is complete");
            ChangeGameState(GameState.Complete);
            // play win music
            return;
        }

        ChangeGameState(GameState.Idle);
        // turn off music
    }

    private void StartArea()
    {
        enemySpawner.StartArea(Current, Areas.CurrentIndex);
        ChangeGameState(GameState.Playing);
    }

    private void Start()
    {
        enemySpawner.AllowSpawned = false;
        player.gameObject.SetActive(false);
#if UNITY_EDITOR
        if (overrideLevelIndex && !selectedLevel.HasValue)
            SetLevel(levelIndexOverride);
#endif
        LoadLevelAsync().Forget();
    }

    private async UniTask LoadLevelAsync()
    {
        try
        {
            if (!levelConfig)
                throw new InvalidOperationException("Missing LevelConfig.");

            string path = levelConfig.GetScenePath(LevelIndex);
            if (string.IsNullOrEmpty(path) || SceneUtility.GetBuildIndexByScenePath(path) < 0)
                throw new InvalidOperationException($"Level scene is missing from Build Settings: {path}");

            var scene = SceneManager.GetSceneByPath(path);
            if (!scene.isLoaded)
            {
                await SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);
                if (!this) return;
                scene = SceneManager.GetSceneByPath(path);
            }

            NavMeshSurface surface = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent<LevelService>(out var level))
                    Current = level;
                if (root.TryGetComponent<NavMeshSurface>(out var navMesh))
                    surface = navMesh;
            }

            if (!Current || !Current.GetPlayerSpawnPoint() || Current.GetAreaCount() == 0)
                throw new InvalidOperationException($"Invalid level or missing player spawn in {path}");
            if (!surface || !surface.isActiveAndEnabled || !surface.navMeshData)
                throw new InvalidOperationException($"Missing baked NavMeshSurface in {path}");

            var spawn = Current.GetPlayerSpawnPoint();
            player.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
            if (player.TryGetComponent<BombController>(out var bombs))
                bombs.SetCooldown(Current.Combat.bombCooldown);
            player.gameObject.SetActive(true);
            Areas = new AreaManager(Current, player.GetComponent<CharacterController>(), StartArea);
            StartArea();
        }
        catch (Exception error)
        {
            if (!this) return;
            Debug.LogException(error, this);
            ChangeGameState(GameState.Failed);
        }
    }

    private void ChangeGameState(GameState newGameState)
    {
        if(gameState == newGameState)
        {
            Debug.Log($"[LevelManager] same game state, cannot change");
            return;
        }
        gameState = newGameState;
        GameStateChanged?.Invoke(newGameState);
    }
}
