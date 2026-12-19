using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class WeaponRuntime : MonoBehaviour
{
    [SerializeField] private GameObject muzzle;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.055f;
    private Coroutine flash;
    [SerializeField] private LineRenderer tracerPrefab;
    [SerializeField, Min(0f)] private float tracerDuration;

    public Transform Muzzle => muzzle ? muzzle.transform : null;

    public void PlayShot(Vector3 origin, Vector3 end)
    {
        if (!isActiveAndEnabled) return;
        PlayMuzzleFlash();
        if (!tracerPrefab || tracerDuration <= 0f) return;

        CreateTracer(origin, end);
    }

    private void CreateTracer(Vector3 origin, Vector3 end)
    {
        var tracer = Instantiate(tracerPrefab, origin, Quaternion.identity);
        tracer.SetPosition(0, origin);
        tracer.SetPosition(1, end);
        tracer.enabled = true;
        Destroy(tracer.gameObject, tracerDuration);
    }

    private void PlayMuzzleFlash()
    {
        if (!isActiveAndEnabled || !muzzle) return;
        if (flash != null)
        {
            StopCoroutine(flash);

            muzzle.SetActive(false);
        }
        flash = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        muzzle.SetActive(true);
        yield return new WaitForSeconds(flashDuration);
        muzzle.SetActive(false);
        flash = null;
    }

    private void OnDisable()
    {
        if (flash != null) StopCoroutine(flash);
        flash = null;
        if (muzzle) muzzle.SetActive(false);
    }
}
