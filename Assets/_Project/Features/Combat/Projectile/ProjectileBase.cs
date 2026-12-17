using System;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class ProjectileBase : MonoBehaviour
{
    [SerializeField] private float damage = 1;
    [SerializeField] private float destroyDistance = 15;
    private float moveSpeed = 5;

    private Rigidbody body;
    private Vector3 startPosition;
    protected Vector3 MoveDirection { get; private set; }
    private Action<ProjectileBase> onFinished;
    private bool isInFlight;

    private float flightRange;
    protected float Damage { get; private set; }

    [Button]
    private void SetupRigidbody()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        body.interpolation = RigidbodyInterpolation.None;
        body.collisionDetectionMode = CollisionDetectionMode.Discrete;
    }

    public void Init(Vector3 direction, float speed, Action<ProjectileBase> onFinished = null,
        float? damageOverride = null, float? rangeOverride = null)
    {
        body = GetComponent<Rigidbody>();
        Damage = damageOverride ?? damage;
        flightRange = rangeOverride ?? destroyDistance;
        startPosition = transform.position;
        MoveDirection = direction.normalized;
        this.onFinished = onFinished;
        this.moveSpeed = speed;
        isInFlight = true;
    }

    private void FixedUpdate()
    {
        if (!isInFlight)
        {
            return;
        }

        var position = body.position;
        if ((position - startPosition).sqrMagnitude >= flightRange * flightRange)
        {
            FinishFlight();
            return;
        }
        float fixedDeltaTime = GameTime.FixedDeltaTime;
        body.MovePosition(position + MoveDirection * moveSpeed * fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isInFlight && isActiveAndEnabled && OnImpact(other))
        {
            FinishFlight();
        }
    }

    /// <summary>Returns true to finish the flight after this hit.</summary>
    protected abstract bool OnImpact(Collider other);

    private void FinishFlight()
    {
        isInFlight = false;
        var returnToPool = onFinished;
        onFinished = null;
        gameObject.SetActive(false);
        returnToPool?.Invoke(this);
    }
}
