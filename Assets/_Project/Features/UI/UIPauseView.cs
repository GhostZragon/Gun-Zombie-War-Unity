using System;
using UnityEngine;
using UnityEngine.UI;

public class UIPauseView : UIViewBase
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button menuButton;

    public event Action OnResumeClicked;
    public event Action OnSettingsClicked;
    public event Action OnMenuClicked;

    protected override void Awake()
    {
        base.Awake();
        resumeButton.onClick.AddListener(HandleResume);
        settingsButton.onClick.AddListener(HandleSettings);
        menuButton.onClick.AddListener(HandleMenu);
    }

    private void HandleResume() => EventDispatcher.Publish(OnResumeClicked);
    private void HandleSettings() => EventDispatcher.Publish(OnSettingsClicked);
    private void HandleMenu() => EventDispatcher.Publish(OnMenuClicked);

    protected override void OnDestroy()
    {
        if (resumeButton) resumeButton.onClick.RemoveListener(HandleResume);
        if (settingsButton) settingsButton.onClick.RemoveListener(HandleSettings);
        if (menuButton) menuButton.onClick.RemoveListener(HandleMenu);
        base.OnDestroy();
    }
}
