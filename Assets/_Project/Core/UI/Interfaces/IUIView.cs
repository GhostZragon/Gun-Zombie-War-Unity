using System;

public interface IUIView
{
    bool IsVisible { get; }
    bool IsTransitioning { get; }

    event Action OnShown;
    event Action OnHidden;
    event Action OnReleased;

    void Show(bool immediate = false);
    void Hide(bool immediate = false);
    void SetVisible(bool shouldShow, bool immediate = false);
}
