using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class AreaTrigger : MonoBehaviour
{
    private CharacterController player;
    private Action entered;

    public void Init(CharacterController controller, Action onEntered)
    {
        player = controller;
        entered = onEntered;
        gameObject.SetActive(true);
    }

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other != player || entered == null) return;

        var callback = entered;
        entered = null;
        gameObject.SetActive(false);
        callback();
    }
}
