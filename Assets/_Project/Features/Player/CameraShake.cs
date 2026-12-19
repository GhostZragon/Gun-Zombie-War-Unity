using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Shake(float intensity)
    {
        impulseSource.GenerateImpulse(intensity);
    }

    public void Shake(Vector3 direction, float intensity)
    {
        impulseSource.GenerateImpulse(direction.normalized * intensity);
    }
}