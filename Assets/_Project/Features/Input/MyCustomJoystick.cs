using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

public class MyCustomJoystick : OnScreenControl,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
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

    bool active;

    public void OnPointerDown(PointerEventData e)
    {
        Vector2 local = ConvertScreenPointToLocal(e);
        if (ignoreOutsideOnDown && local.magnitude > radius) return;

        active = true;
        UpdateVIsualStick(local);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!active) return;
        UpdateVIsualStick(ConvertScreenPointToLocal(e));
    }

    public void OnPointerUp(PointerEventData e)
    {
        active = false;
        knob.anchoredPosition = Vector2.zero;
        SendValueToControl(Vector2.zero);    
    }

    Vector2 ConvertScreenPointToLocal(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, e.position, e.pressEventCamera, out Vector2 local);
        return local;
    }

    void UpdateVIsualStick(Vector2 local)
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