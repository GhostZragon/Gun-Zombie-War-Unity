using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.OnScreen;

public abstract class SinglePointerControl : OnScreenControl, IPointerDownHandler, IPointerUpHandler
{
    private int? owner;

    protected bool Owns(PointerEventData e) => owner == e.pointerId;

    public void OnPointerDown(PointerEventData e)
    {
        if (owner.HasValue || e.button != PointerEventData.InputButton.Left) return;
        if (!TryGetPosition(e, out Vector2 position)) return;

        owner = e.pointerId;
        Press(position);
    }

    protected virtual bool TryGetPosition(PointerEventData e, out Vector2 position)
    {
        position = e.position;
        return true;
    }

    protected abstract void Press(Vector2 position);
    protected abstract void Release();

    public void OnPointerUp(PointerEventData e)
    {
        if (Owns(e)) ResetPointer();
    }

    private void ResetPointer()
    {
        if (!owner.HasValue) return;
        owner = null;
        Release();
    }

    protected void OnApplicationFocus(bool focused)
    {
        if (!focused) ResetPointer();
    }

    protected void OnApplicationPause(bool paused)
    {
        if (paused) ResetPointer();
    }

    protected override void OnDisable()
    {
        ResetPointer();
        base.OnDisable();
    }
}
