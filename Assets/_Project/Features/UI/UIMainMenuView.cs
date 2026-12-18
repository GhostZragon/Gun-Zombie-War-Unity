using System;
using UnityEngine;
using UnityEngine.UI;

public class UIMainMenuView : UIViewBase
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    public event Action OnPlayClicked;
    public event Action OnSettingsClicked;
    public event Action OnQuitClicked;

    protected override void Awake()
    {
        base.Awake();
        if (playButton != null) playButton.onClick.AddListener(HandlePlay);
        if (settingsButton != null) settingsButton.onClick.AddListener(HandleSettings);
        if (quitButton != null) quitButton.onClick.AddListener(HandleQuit);
    }

    private void HandlePlay() => EventDispatcher.Publish(OnPlayClicked);
    private void HandleSettings() => EventDispatcher.Publish(OnSettingsClicked);
    private void HandleQuit() => EventDispatcher.Publish(OnQuitClicked);

    protected override void OnDestroy()
    {
        if (playButton != null) playButton.onClick.RemoveListener(HandlePlay);
        if (settingsButton != null) settingsButton.onClick.RemoveListener(HandleSettings);
        if (quitButton != null) quitButton.onClick.RemoveListener(HandleQuit);
        base.OnDestroy();
    }
}

