using UnityEngine;
using UnityEngine.InputSystem.Layouts;

public sealed class TouchFireButton : SinglePointerControl
{
    [InputControl(layout = "Button")]
    [SerializeField] private string m_ControlPath;
    protected override string controlPathInternal { get => m_ControlPath; set => m_ControlPath = value; }
    protected override void Press(Vector2 position) => SendValueToControl(1f);
    protected override void Release() => SendValueToControl(0f);
}