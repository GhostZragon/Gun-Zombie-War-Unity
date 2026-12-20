using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;

public class MyCustomJoystick : SinglePointerControl, IDragHandler
{
    [SerializeField] RectTransform background;
    [SerializeField] RectTransform knob;
    [SerializeField] float radius = 100f;
    [SerializeField, Range(0f, 0.5f)] float deadzone = 0.1f;
    [SerializeField] bool ignoreOutsideOnDown = false;

    [InputControl(layout = "Vector2")]
    [SerializeField] string m_ControlPath;

    protected override string controlPathInternal
    {
        get => m_ControlPath;
        set => m_ControlPath = value;
    }

    protected override bool TryGetPosition(PointerEventData e, out Vector2 position)
    {
        position = ConvertScreenPointToLocal(e);
        return !ignoreOutsideOnDown || position.magnitude <= radius;
    }

    public void OnDrag(PointerEventData e)
    {
        if (Owns(e)) Press(ConvertScreenPointToLocal(e));
    }

    protected override void Release()
    {
        if (knob) knob.anchoredPosition = Vector2.zero;
        SendValueToControl(Vector2.zero);
    }

    Vector2 ConvertScreenPointToLocal(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, e.position, e.pressEventCamera, out Vector2 local);
        return local;
    }

    protected override void Press(Vector2 local)
    {
        Vector2 clamped = Vector2.ClampMagnitude(local, radius);
        knob.anchoredPosition = clamped;

        Vector2 v = clamped / radius;
        if (v.magnitude < deadzone)
        {
            v = Vector2.zero;
        }
        SendValueToControl(v);
    }
}
