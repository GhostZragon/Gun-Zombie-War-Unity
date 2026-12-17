using UnityEngine;

public sealed class PlayerRotator : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private SoldierVisual soldierVisual;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField, Min(0f)] private float turnSpeed = 720f;
    [SerializeField, Min(0f)] private float searchRange = 15f;
    [SerializeField, Min(0f)] private float searchInterval = 0.1f;
    [SerializeField] private bool drawGizmos = true;
    [SerializeField] private Color rangeColor = Color.yellow;
    [SerializeField] private Color targetColor = Color.red;

    private float searchTimer;
    private string lastSearchIssue;
    public Transform CurrentTarget { get; private set; }
    public bool HasTarget => CurrentTarget && CurrentTarget.gameObject.activeInHierarchy;

    public void Rotate(Vector3 moveDirection, float dt)
    {
        if (!isActiveAndEnabled || dt <= 0f) return;

        UpdateTarget(dt);
        bool aim = HasTarget;
        soldierVisual.SetCombat(aim);
        Vector3 direction = aim ? CurrentTarget.position - transform.position : moveDirection;
        direction.y = 0f;
        if (direction.sqrMagnitude <= 0.0001f) return;

        visual.rotation = Quaternion.RotateTowards(
            visual.rotation, Quaternion.LookRotation(direction), turnSpeed * dt);
    }

    private void UpdateTarget(float dt)
    {
        string issue = !enemySpawner ? "EnemySpawner is not assigned."
            : !enemySpawner.isActiveAndEnabled ? "EnemySpawner is inactive."
            : !enemySpawner.Searcher ? "EnemySearcher is missing on EnemySpawner."
            : null;
        if (issue != lastSearchIssue)
        {
            lastSearchIssue = issue;
            if (issue != null)
                Debug.LogWarning($"[PlayerRotator] Enemy search skipped: {issue}", this);
        }

        if (issue != null)
        {
            CurrentTarget = null;
            searchTimer = 0f;
            return;
        }

        Vector3 origin = transform.position;
        searchTimer -= dt;
        if (CurrentTarget && (!HasTarget ||
            (CurrentTarget.position - origin).sqrMagnitude > searchRange * searchRange))
            searchTimer = 0f;

        if (searchTimer > 0f) return;

        searchTimer = searchInterval;
        GameObject enemy = enemySpawner.Searcher.FindNearest(origin, searchRange);
        CurrentTarget = enemy ? enemy.transform : null;
    }

    private void OnDisable()
    {
        lastSearchIssue = null;
        CurrentTarget = null;
        searchTimer = 0f;
        if (soldierVisual) soldierVisual.SetCombat(false);
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;
        Gizmos.color = rangeColor;
        Gizmos.DrawWireSphere(transform.position, searchRange);
        if (!HasTarget) return;
        Gizmos.color = targetColor;
        Gizmos.DrawLine(transform.position, CurrentTarget.position);
    }
}
