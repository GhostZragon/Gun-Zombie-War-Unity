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
