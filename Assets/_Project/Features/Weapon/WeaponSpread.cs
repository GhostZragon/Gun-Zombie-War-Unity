using UnityEngine;

public class WeaponSpread
{
    private readonly float baseSpread;
    private readonly float maxSpread;
    private readonly float spreadPerShot;
    private readonly float recoverySpeed;
    private readonly float movementSpreadMultiplier;
    private float movementFactor;

    public float CurrentSpread { get; private set; }

    public float EffectiveSpread => CurrentSpread * Mathf.Lerp(1f, movementSpreadMultiplier, movementFactor);

    public WeaponSpread(float baseSpread, float maxSpread, float spreadPerShot, float recoverySpeed,
        float movementSpreadMultiplier)
    {
        this.baseSpread = baseSpread;
        this.maxSpread = maxSpread;
        this.spreadPerShot = spreadPerShot;
        this.recoverySpeed = recoverySpeed;
        this.movementSpreadMultiplier = movementSpreadMultiplier;

        CurrentSpread = baseSpread;
    }

    public void SetMovementFactor(float factor)
    {
        movementFactor = Mathf.Clamp01(factor);
    }

    public void Tick(float deltaTime)
    {
        CurrentSpread = Mathf.MoveTowards(CurrentSpread, baseSpread, recoverySpeed * deltaTime);
    }

    public void OnFire()
    {
        CurrentSpread = Mathf.Min(CurrentSpread + spreadPerShot, maxSpread);
    }

    private Vector3 GetDirection(Vector3 direction)
    {
        float angle = Random.Range(-EffectiveSpread, EffectiveSpread);
        return Quaternion.AngleAxis(angle, Vector3.up) * direction.normalized;
    }

    public Vector3 HandleSpread(Vector3 direction, int index, int count)
    {
        if (count <= 1)
            return GetDirection(direction);

        int hasCenter = count % 2;
        if (hasCenter == 1 && index == 0)
            return direction.normalized;

        int sideIndex = index - hasCenter;
        float spacing = 2f * EffectiveSpread / (count - 1);
        float offset = sideIndex / 2 + (hasCenter == 1 ? 1f : 0.5f);
        float angle = Mathf.Min(EffectiveSpread, (offset + Random.Range(-0.15f, 0.15f)) * spacing);
        return Quaternion.AngleAxis(sideIndex % 2 == 0 ? -angle : angle, Vector3.up) * direction.normalized;
    }

    public void Reset()
    {
        CurrentSpread = baseSpread;
    }
}