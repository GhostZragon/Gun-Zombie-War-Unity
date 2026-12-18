using System;
using Unity.AI.Navigation;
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
    public NavMeshSurface navMeshSurface;

    public LevelService Current { get; private set; }
    public AreaManager Areas { get; private set; }

    public static int LevelIndex { get; private set; }
    public static void SetLevel(int index) => LevelIndex = index;

    public GameState CurrentGameState => gameState;
    public bool HasNextLevel => LevelIndex >= 0 && LevelIndex < levelConfig.LevelCount - 1;

    public bool TryNextLevel()
    {
        if (!HasNextLevel)
            return false;

        LevelIndex++;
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
        ChangeGameState(GameState.Playing);

        enemySpawner.SetSpawnPoints(Current.GetEnemySpawns(Areas.CurrentIndex));
        enemySpawner.ResetProgress();
        enemySpawner.AllowSpawned = true;

        // play combat music
    }

    private void Start()
    {
        ChangeGameState(GameState.Init);
        Create();
    }

    public void Create()
    {
        if(levelConfig == null)
        {
            Debug.LogError("Level Config is null");
            return;
        }

        // TODO: Add black screen and fade
        int index = LevelIndex;
#if UNITY_EDITOR
        if (overrideLevelIndex)
            index = levelIndexOverride;
#endif
        var levelPrefab = levelConfig.GetLevel(index);
        if(levelPrefab == null)
        {
            Debug.LogError("Level Prefab is null");
            return;
        }
        Current = Instantiate(levelPrefab);
        navMeshSurface.BuildNavMesh();

        Transform spawnPoint = Current.GetPlayerSpawnPoint();
        player.transform.position = spawnPoint.transform.position;
        player.transform.rotation = spawnPoint.transform.rotation;
        player.gameObject.SetActive(true);

        Areas = new AreaManager(Current, player.GetComponent<CharacterController>(), StartArea);
        StartArea();
        Debug.Log("[LevelManager] Start Game Level");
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
