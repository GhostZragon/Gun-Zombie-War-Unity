using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private AnimationCurve maxAliveCurve;
    [SerializeField] private int baseLimitEnemyAlive = 5;
    [SerializeField] private int maxLimitEnemyAlive = 50;
    [SerializeField] private int limitEnemyAlive;
    [SerializeField, Min(0.1f)] private float timeToReachMaxAlive = 10f;
    [SerializeField] private float maxAliveTimer;
    [SerializeField, Min(0.1f)] private float spawnTime = 1f;
    [SerializeField, Min(0f)] private float despawnDistance;

    [Header("Level Progress")]
    [SerializeField, Min(1)] private int totalEnemy = 100;
    [SerializeField] private int killCount;
    [SerializeField] private int aliveCount;
    [SerializeField] private bool isCompleted;

    [Header("References")]
    [SerializeField] private Transform enemyHolder;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;

    private readonly Stack<EnemyController> available = new();
    private float timeUntilSpawn;
    private Transform spawnPoints;

    public EnemySearcher Searcher { get; private set; }
    public Transform EnemyHolder => enemyHolder;

    public int TotalEnemy => totalEnemy;
    public int KillCount => killCount;
    public int AliveCount => aliveCount;
    public int RemainingEnemy => Mathf.Max(0, totalEnemy - killCount);
    public int RemainingToSpawn => Mathf.Max(0, totalEnemy - killCount - aliveCount);
    public float Progress => (float)killCount / totalEnemy;
    public bool IsCompleted => isCompleted;
    public bool AllowSpawned = false;
    public event Action OnEnemyDefeated;
    public event Action OnEnemyClearAll;

    private void Awake()
    {
        Searcher = GetComponent<EnemySearcher>();
        ResetProgress();
    }

    private void Update()
    {
        if (!AllowSpawned) return;
        if (isCompleted)
            return;

        float deltaTime = Time.deltaTime;

        UpdateEnemyLimit(deltaTime);

        if (CanSpawnEnemy())
        {
            UpdateSpawnTimer(deltaTime);
        }
    }

    public void StartArea(LevelService level, int areaIndex)
    {
        var settings = level.Combat;
        spawnPoints = level.GetEnemySpawns(areaIndex);
        totalEnemy = settings.enemiesPerArea;
        maxLimitEnemyAlive = settings.maxAlive;
        baseLimitEnemyAlive = Mathf.Min(maxLimitEnemyAlive,
            areaIndex == 0 ? settings.initialLimit : settings.laterAreaLimit);
        timeToReachMaxAlive = settings.rampSeconds;
        spawnTime = settings.spawnInterval;
        ResetProgress();
        AllowSpawned = true;
    }

    private bool CanSpawnEnemy()
    {
        if (isCompleted || !enemyHolder)
            return false;

        if (killCount + aliveCount >= totalEnemy)
            return false;

        return aliveCount < limitEnemyAlive;
    }

    private void UpdateEnemyLimit(float deltaTime)
    {
        maxAliveTimer += deltaTime;

        float normalizedTime = Mathf.Clamp01(maxAliveTimer / timeToReachMaxAlive);
        float delta = maxAliveCurve.Evaluate(normalizedTime);

        limitEnemyAlive = Mathf.FloorToInt(
            Mathf.Lerp(baseLimitEnemyAlive, maxLimitEnemyAlive, delta)
        );
    }

    private void UpdateSpawnTimer(float deltaTime)
    {
        timeUntilSpawn -= deltaTime;

        if (timeUntilSpawn > 0f)
            return;

        timeUntilSpawn += spawnTime;
        CreateEnemy();
    }

    private bool TryGetSpawnPosition(out Vector3 position)
    {
        // TODO: ADd checking spawn point for not get spawn point inside camera frustrum

        position = default;

        var points = spawnPoints;
        if (!points || points.childCount == 0)
            return false;

        position = points.GetChild(
            UnityEngine.Random.Range(0, points.childCount)
        ).position;

        return true;
    }

    private void CreateEnemy()
    {
        if (!enemyPrefab || !player || !TryGetSpawnPosition(out var position))
            return;

        if (!available.TryPop(out var enemy))
        {
            var instance = Instantiate(
                enemyPrefab, position, Quaternion.identity, enemyHolder
            );

            enemy = instance.GetComponent<EnemyController>();

            if (!enemy)
            {
                Destroy(instance);
                return;
            }
        }

        aliveCount++;

        enemy.OnKilled += EnemyKilledHandler;
        enemy.transform.position = position;
        enemy.Init(player, despawnDistance);
        enemy.gameObject.SetActive(true);
    }

    private void EnemyKilledHandler(EnemyController enemy)
    {
        enemy.OnKilled -= EnemyKilledHandler;

        aliveCount--;
        available.Push(enemy);

        if (!enemy.WasDefeated)
            return;

        killCount++;

        EventDispatcher.Publish(OnEnemyDefeated);

        CheckCompletion();
    }

    private void CheckCompletion()
    {
        if (isCompleted || killCount < totalEnemy)
            return;

        isCompleted = true;

        EventDispatcher.Publish(OnEnemyClearAll);
    }

    private void ResetProgress()
    {
        killCount = 0;
        aliveCount = 0;
        isCompleted = false;

        maxAliveTimer = 0f;
        timeUntilSpawn = spawnTime;
        limitEnemyAlive = baseLimitEnemyAlive;
    }
}
