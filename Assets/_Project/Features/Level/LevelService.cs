using UnityEngine;

public class LevelService : MonoBehaviour
{
    [System.Serializable]
    private class Area
    {
        public Transform spawnPoints;
        public Transform itemSpawnPoints;
        public GameObject exitGate;
        public AreaTrigger entryTrigger;
    }

    [System.Serializable]
    public sealed class CombatSettings
    {
        [Min(1)] public int enemiesPerArea = 30;
        [Min(1)] public int initialLimit = 5;
        [Min(1)] public int laterAreaLimit = 6;
        [Min(1)] public int maxAlive = 10;
        [Min(0.1f)] public float rampSeconds = 45f;
        [Min(0.1f)] public float spawnInterval = 0.65f;
        [Min(0.1f)] public float bombCooldown = 15f;
    }

    [SerializeField] private CombatSettings combat = new CombatSettings();
    public CombatSettings Combat => combat;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Area[] areas;
    [SerializeField] private Transform bossSpawn;
    public int GetAreaCount() => areas.Length;
    public Transform BossSpawn => bossSpawn;

    private void Awake()
    {
        if (spawnPoint) spawnPoint.gameObject.SetActive(false);
        if (bossSpawn) bossSpawn.gameObject.SetActive(false);
        foreach (var area in areas)
        {
            area.spawnPoints.gameObject.SetActive(false);
            if (area.entryTrigger) area.entryTrigger.gameObject.SetActive(false);
        }
    }

    public Transform GetPlayerSpawnPoint() => spawnPoint;

    public Transform GetEnemySpawns(int areaIndex) => areas[areaIndex].spawnPoints;
    public Transform GetItemSpawns(int areaIndex) => areas[areaIndex].itemSpawnPoints;
    public GameObject GetExitGate(int areaIndex) => areas[areaIndex].exitGate;
    public AreaTrigger GetEntryTrigger(int areaIndex) => areas[areaIndex].entryTrigger;
}
