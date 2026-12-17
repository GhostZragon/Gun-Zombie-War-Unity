using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private AnimationCurve maxAliveCurve;
    [SerializeField] private int baseLimitEnemyAlive = 5;
    [SerializeField] private int maxLimitEnemyAlive = 50;
    [SerializeField] private int limitEnemyAlive = 0;
    [SerializeField] private float timeToReachMaxAlive = 10;
    [SerializeField] private float maxAliveTimer;
    [Header("References")]
    [SerializeField] private Transform enemyHolder;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private Transform player;
    [SerializeField, Min(0.1f)] private float spawnTime = 1;

    [SerializeField, Min(0f)] private float despawnDistance;

    private readonly Stack<EnemyController> available = new();
    private float timeUntilSpawn;

    public EnemySearcher Searcher { get; private set; }
    public Transform EnemyHolder => enemyHolder;

    public event Action OnEnemyDefeated;

    private void Awake()
    {
        Searcher = GetComponent<EnemySearcher>();
        timeUntilSpawn = spawnTime;
    }

    private void Update()
    {
        float deltaTime = GameTime.DeltaTime;
        if (CanSpawnEnemy())
        {
            UpdateSpawnTimer(deltaTime);
        }

        UpdateEnemyLimit(deltaTime);
    }

    private bool CanSpawnEnemy()
    {
        if(enemyHolder == null)
        {
            Debug.Log("Cannot count enemies");
            return false;
        }

        int enemyCount = enemyHolder.childCount - available.Count;
        return enemyCount < limitEnemyAlive;
    }

    private void UpdateEnemyLimit(float deltaTime)
    {
        maxAliveTimer += deltaTime;

        float delta = maxAliveCurve.Evaluate(maxAliveTimer / timeToReachMaxAlive);

        limitEnemyAlive = Mathf.FloorToInt(Mathf.Lerp(baseLimitEnemyAlive, maxLimitEnemyAlive, delta));
    }

    private void UpdateSpawnTimer(float deltaTime)
    {
        timeUntilSpawn -= deltaTime;
        if (timeUntilSpawn > 0f)
        {
            return;
        }

        timeUntilSpawn += spawnTime;
        CreateEnemy();
    }

    private void CreateEnemy()
    {
        if (startPoint == null || endPoint == null || enemyPrefab == null || player == null)
        {
            return;
        }

        var position = Vector3.Lerp(startPoint.position, endPoint.position, UnityEngine.Random.value);
        if (!available.TryPop(out var enemy))
        {
            var instance = Instantiate(enemyPrefab, position, Quaternion.identity, enemyHolder);
            enemy = instance.GetComponent<EnemyController>();
        }

        enemy.OnKilled += EnemyKilledHandler;
        enemy.transform.position = position;
        enemy.Init(player, despawnDistance);
        enemy.gameObject.SetActive(true);
    }

    private void OnDrawGizmosSelected()
    {
        if (startPoint != null && endPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(startPoint.position, endPoint.position);
        }
    }

    private void EnemyKilledHandler(EnemyController enemy)
    {
        enemy.OnKilled -= EnemyKilledHandler;
        available.Push(enemy);
        if (enemy.WasDefeated)
        {
            EventDispatcher.Publish(OnEnemyDefeated);
        }
    }
}
