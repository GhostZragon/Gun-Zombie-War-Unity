using UnityEngine;
using UnityEngine.AI;

public sealed class NavMeshEnemyMover : IEnemyMover
{
    private readonly NavMeshAgent agent;
    private float nextUpdate;

    public NavMeshEnemyMover(NavMeshAgent agent) => this.agent = agent;
    private bool Ready => agent.isActiveAndEnabled && agent.isOnNavMesh;
    public Vector3 Velocity => Ready && !agent.isStopped ? agent.velocity : Vector3.zero;
    public bool HasArrived => Ready && !agent.pathPending &&
        agent.pathStatus == NavMeshPathStatus.PathComplete && agent.remainingDistance <= 0.15f;

    public void Init(float speed)
    {
        agent.speed = speed;
        agent.stoppingDistance = 0.1f;
        Stop();
    }

    public void MoveTo(Vector3 destination)
    {
        if (!Ready || Time.time < nextUpdate) return;
        agent.isStopped = false;
        agent.SetDestination(destination);
        nextUpdate = Time.time + 0.15f;
    }

    public void MoveBy(Vector3 offset)
    {
        if (Ready) agent.Move(offset);
    }

    public void Stop()
    {
        nextUpdate = 0f;
        if (!Ready) return;
        agent.isStopped = true;
        agent.ResetPath();
    }
}

public sealed class LinearEnemyMover : IEnemyMover
{
    private readonly Transform body;
    private float speed;
    public Vector3 Velocity { get; private set; }
    public bool HasArrived { get; private set; }

    public LinearEnemyMover(Transform body) => this.body = body;
    public void Init(float speed) => this.speed = speed;
    public void MoveBy(Vector3 offset) => body.position += offset;
    public void Stop() => Velocity = Vector3.zero;

    public void MoveTo(Vector3 destination)
    {
        destination.y = body.position.y;
        Vector3 offset = destination - body.position;
        HasArrived = offset.sqrMagnitude <= 0.01f;
        if (HasArrived)
        {
            Stop();
            return;
        }
        Velocity = offset.normalized * speed;
        body.rotation = Quaternion.LookRotation(offset);
        body.position = Vector3.MoveTowards(body.position, destination, speed * Time.deltaTime);
    }
}