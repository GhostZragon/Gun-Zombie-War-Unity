using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem.OnScreen;

public abstract class SinglePointerControl : OnScreenControl, IPointerDownHandler, IPointerUpHandler
{
    private int? pointerId;
    private TouchControl touch;
    private int touchId;

    protected bool Owns(PointerEventData e) => pointerId == e.pointerId;

    public void OnPointerDown(PointerEventData e)
    {
        if (pointerId.HasValue || e.button != PointerEventData.InputButton.Left) return;
        if (!TryGetPosition(e, out Vector2 position)) return;

        pointerId = e.pointerId;
        if (e is ExtendedPointerEventData pointer && pointer.device is Touchscreen screen)
        {
            touch = pointer.control?.parent as TouchControl ?? screen.primaryTouch;
            touchId = pointer.touchId;
        }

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

    protected void LateUpdate()
    {
        if (touch == null) return;

        // The touch slot can be reused if the UI missed PointerUp.
        if (!touch.device.added || !touch.press.isPressed || touch.touchId.ReadValue() != touchId)
            ResetPointer();
    }

    private void ResetPointer()
    {
        if (!pointerId.HasValue) return;
        pointerId = null;
        touch = null;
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
