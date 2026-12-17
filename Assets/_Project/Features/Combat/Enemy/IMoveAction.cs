using UnityEngine;

public interface IEnemyMover
{
    void Init(float speed);
    void MoveTo(Vector3 destination);
    void MoveBy(Vector3 offset);
    void Stop();
    bool HasArrived { get; }
    Vector3 Velocity { get; }
}
