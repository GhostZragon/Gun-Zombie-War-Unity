using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReader", menuName = "InputReader")]
public sealed class InputReader : ScriptableObject
{
    private InputSystem_Actions actions;

    public event UnityAction Attack;
    public event UnityAction Throw;
    public event UnityAction NextWeapon;
    public event UnityAction PreviousWeapon;
    public bool IsEnabled => actions != null && actions.Player.enabled;
    public Vector2 Direction => IsEnabled ? actions.Player.Move.ReadValue<Vector2>() : Vector2.zero;
    public bool IsAttacking => IsEnabled && actions.Player.Attack.IsPressed();

    public void SetInputEnable(bool enabled)
    {
        if (!enabled)
        {
            actions?.Player.Disable();
            return;
        }

        if (actions == null)
            Initialize();

        actions.Player.Enable();
    }

    private void Initialize()
    {
        actions = new InputSystem_Actions();
        var attack = actions.Player.Attack;
        // Only the on-screen button should trigger touch attacks.
        for (int i = 0; i < attack.bindings.Count; i++)
        {
            if (attack.bindings[i].path == "<Touchscreen>/primaryTouch/tap")
                attack.ApplyBindingOverride(i, string.Empty);
        }
        
        attack.performed += _ => Attack?.Invoke();
        actions.Player.Throw.performed += _ => Throw?.Invoke();
        actions.Player.Next.performed += _ => NextWeapon?.Invoke();
        actions.Player.Previous.performed += _ => PreviousWeapon?.Invoke();
    }

    private void OnDisable()
    {
        if (actions == null) return;

        actions.Player.Disable();
        actions.Dispose();
        actions = null;
    }
}
