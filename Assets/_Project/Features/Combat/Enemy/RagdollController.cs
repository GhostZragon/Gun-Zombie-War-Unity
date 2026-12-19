using Sirenix.OdinInspector;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RagdollController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform skeletonRoot;
    [SerializeField] private Collider mainCollider;

    [SerializeField] private Rigidbody[] rigidbodies;
    [SerializeField] private Collider[] colliders;

    [SerializeField, Min(0f)] private float forceMultiplier = 1f;
    [SerializeField, Min(0f)] private float maxVelocity = 15f;
    [SerializeField, Min(0f)] private float maxAngularVelocity = 20f;

    public bool IsRagdoll { get; private set; }

    private Vector3[] initialPositions;
    private Quaternion[] initialRotations;

    private void Awake()
    {
        CachePose();
        SetPhysics(false);
    }

    private void CachePose()
    {
        initialPositions = new Vector3[rigidbodies.Length];
        initialRotations = new Quaternion[rigidbodies.Length];

        for (int i = 0; i < rigidbodies.Length; i++)
        {
            Transform bone = rigidbodies[i].transform;
            initialPositions[i] = bone.localPosition;
            initialRotations[i] = bone.localRotation;
        }
    }

    private void SetPhysics(bool active)
    {
        foreach (Rigidbody rb in rigidbodies)
        {
            if (!active && !rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            rb.isKinematic = !active;
            rb.useGravity = active;
            rb.detectCollisions = active;
            rb.maxAngularVelocity = maxAngularVelocity;
            rb.maxLinearVelocity = maxVelocity;
        }

        foreach (Collider col in colliders)
            col.enabled = active;
    }

    public void EnableRagdoll(Vector3 inheritedVelocity = default)
    {
        if (IsRagdoll) return;

        IsRagdoll = true;

        if (animator) animator.enabled = false;
        if (mainCollider) mainCollider.enabled = false;

        SetPhysics(true);

        foreach (Rigidbody rb in rigidbodies)
        {
            rb.linearVelocity = inheritedVelocity;
            rb.WakeUp();
        }
    }

    public void AddImpact(Vector3 hitPoint, Vector3 impulse)
    {
        Debug.Log($"[RagdollController] ADd Impact: {impulse}");

        if (!IsRagdoll) return;

        Rigidbody body = GetClosestBody(hitPoint);
        if (!body) return;

        body.AddForceAtPosition(impulse * forceMultiplier, hitPoint, ForceMode.Impulse);
    }

    public void AddExplosion(Vector3 origin, float force, float radius, float upwardsModifier = 0.5f)
    {
        Debug.Log($"[RagdollController] Add Explosion");

        if (!IsRagdoll || radius <= 0f) return;

        foreach (Rigidbody rb in rigidbodies)
            rb.AddExplosionForce(force * forceMultiplier, origin, radius, upwardsModifier, ForceMode.Impulse);
    }

    private Rigidbody GetClosestBody(Vector3 point)
    {
        Rigidbody closest = null;
        float minDistance = float.MaxValue;

        foreach (Rigidbody rb in rigidbodies)
        {
            float distance = (rb.worldCenterOfMass - point).sqrMagnitude;
            if (distance >= minDistance) continue;

            minDistance = distance;
            closest = rb;
        }

        return closest;
    }

    public void ResetRagdoll()
    {
        Debug.Log($"[RagdollController] reset ragdoll");
        IsRagdoll = false;
        SetPhysics(false);

        for (int i = 0; i < rigidbodies.Length; i++)
        {
            Transform bone = rigidbodies[i].transform;
            bone.localPosition = initialPositions[i];
            bone.localRotation = initialRotations[i];
        }

        if (mainCollider) mainCollider.enabled = true;

        if (animator)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);
        }
    }

#if UNITY_EDITOR
    [Button]
    private void CollectComponents()
    {
        if (!skeletonRoot) return;

        UnityEditor.Undo.RecordObject(this, "Collect Ragdoll Components");

        rigidbodies = skeletonRoot.GetComponentsInChildren<Rigidbody>(true);
        colliders = skeletonRoot.GetComponentsInChildren<Collider>(true);

        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}