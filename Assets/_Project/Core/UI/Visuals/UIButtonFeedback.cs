using UnityEngine;

[RequireComponent(typeof(UIButton))]
public abstract class UIButtonFeedback : MonoBehaviour
{
    private UIButton button;

    protected virtual void Awake()
    {
        button = GetComponent<UIButton>();
    }

    protected virtual void OnEnable()
    {
        button.OnClicked += ClickedHandler;
    }

    protected virtual void OnDisable()
    {
        button.OnClicked -= ClickedHandler;
        ResetVisuals();
    }

    private void ClickedHandler()
    {
        if (isActiveAndEnabled)
        {
            PlayFeedback();
        }
    }

    protected abstract void PlayFeedback();
    protected abstract void ResetVisuals();
}
