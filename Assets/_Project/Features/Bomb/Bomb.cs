using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class Bomb : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField, Min(0.01f)] private float flightTime = 0.9f;
    [SerializeField, Min(0f)] private float spinForce = 12f;
    [SerializeField, Min(0.1f)] private float maxFlightTime = 4f;
    [SerializeField, Min(0f)] private float fuseAfterLanding = 0.5f;

    [Header("Explosion Settings")]
    [SerializeField] private float damage = 100f;
    [SerializeField] private float radius = 5f;
    [SerializeField] private float knockbackDistance = 3f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Damage Falloff")]
    [SerializeField] private bool useFalloff = true;
    [SerializeField] private AnimationCurve falloffCurve = AnimationCurve.Linear(0f, 1f, 1f, 0.2f);

    [Header("Effects")]
    [SerializeField] private GameObject explosionPrefab;

    [Header("Camera Shake")]
    [SerializeField] private CinemachineImpulseSource impulseSource;
    [SerializeField] private float impulseForce = 1.5f;
    [SerializeField] private float impulseRadius = 15f;
    [SerializeField] private AnimationCurve impulseFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);

    private float remaining = float.PositiveInfinity;
    private bool landed;
    private bool hasExploded;
    private GameObject currentPlayer;

    public void Launch(GameObject player, Vector3 destination)
    {
        currentPlayer = player;
        remaining = maxFlightTime;

        var body = GetComponent<Rigidbody>();
        var shape = GetComponent<SphereCollider>();
        foreach (var owner in player.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(shape, owner);

        // Aim the collider's center just above the landing point.
        Vector3 offset = destination + Vector3.up * shape.radius - body.worldCenterOfMass;
        Vector3 velocity = offset / flightTime - Physics.gravity * (0.5f * flightTime);
        body.AddForce(velocity, ForceMode.VelocityChange);
        body.AddTorque(Random.onUnitSphere * spinForce, ForceMode.VelocityChange);
    }

    private void Update()
    {
        if (hasExploded) return;
        remaining -= GameTime.DeltaTime;
        if (remaining <= 0f) Explode();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<EnemyController>()) Explode();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasExploded) return;
        if (collision.collider.GetComponentInParent<EnemyController>())
        {
            Explode();
            return;
        }

        if (landed) return;
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(SoundName.BombBounce, transform.position);

        if (collision.GetContact(0).normal.y < 0.5f) return;
        landed = true;
        remaining = fuseAfterLanding;
    }

    public void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        Vector3 origin = transform.position;
        Collider[] hits = Physics.OverlapSphere(origin, radius, targetLayer);
        HashSet<IDamageable> damagedTargets = new();

        foreach (Collider hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();

            if (target == null || !damagedTargets.Add(target)) continue;

            Vector3 direction = hit.bounds.center - origin;
            direction.y = 0f;

            float distance = Vector3.Distance(origin, hit.ClosestPoint(origin));
            float factor = CalculateFalloff(distance);

            DamageData damageData = DamageFactory.FromExplosion(damage * factor, direction, origin, knockbackDistance * factor);
            target.TryDealDamage(damageData);
        }

        var audio = AudioController.Instance;
        if (audio)
        {
            audio.PlaySound3D(SoundName.BombExplosion, origin);
            audio.PlaySound3D(SoundName.BombDebris, origin);
        }

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, origin, Quaternion.identity);

        if (currentPlayer)
        {
            PlayExplosionImpulse(currentPlayer.transform.position);
        }

        Destroy(gameObject);
    }

    private void PlayExplosionImpulse(Vector3 playerPosition)
    {
        if (impulseSource == null) return;

        float distance = Vector3.Distance(transform.position, playerPosition);

        if (distance >= impulseRadius) return;

        float normalizedDistance = Mathf.Clamp01(distance / impulseRadius);
        float factor = Mathf.Clamp01(impulseFalloff.Evaluate(normalizedDistance));
        float force = impulseForce * factor;

        impulseSource.GenerateImpulseWithForce(force);
    }

    private float CalculateFalloff(float distance)
    {
        if (!useFalloff) return 1f;

        float normalizedDistance = Mathf.Clamp01(distance / Mathf.Max(radius, 0.001f));
        return Mathf.Clamp01(falloffCurve.Evaluate(normalizedDistance));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}