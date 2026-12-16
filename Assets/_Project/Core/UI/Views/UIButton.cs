using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButton : UIViewBase
{
    private Button button;

    [ShowInInspector, ReadOnly, BoxGroup("Button References")]
    private Button UnityButton => button != null ? button : GetComponent<Button>();

    [ShowInInspector, ReadOnly, FoldoutGroup("Button Runtime", false)]
    public bool CanClick => IsVisible && !IsTransitioning && isActiveAndEnabled && button != null && button.IsInteractable();
    public event Action OnClicked;

    protected override void Awake()
    {
        base.Awake();
        button = GetComponent<Button>();
        button.onClick.AddListener(ClickedHandler);
    }

    public static UIButton GetOrCreate(Button target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        UIButton control = target.GetComponent<UIButton>();
        if (control == null)
        {
            control = target.gameObject.AddComponent<UIButton>();
        }
        return control;
    }

    [Button("Set Interactable"), BoxGroup("Button Actions")]
    [EnableIf("@UnityEngine.Application.isPlaying && isActiveAndEnabled")]
    public void SetInteractable(bool canInteract)
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }
        button.interactable = canInteract;
    }

    protected virtual void ClickedHandler()
    {
        if (CanClick)
        {
            EventDispatcher.Publish(OnClicked);
        }
    }

    protected override void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(ClickedHandler);
        }
        base.OnDestroy();
    }
}
