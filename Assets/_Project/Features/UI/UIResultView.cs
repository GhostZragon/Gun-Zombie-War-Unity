using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIResultView : UIViewBase
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text message;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button menuButton;

    [SerializeField] private ConfigUI config;

    public event Action OnPlayAgainClicked;
    public event Action OnNextClicked;
    public event Action OnMenuClicked;

    public void ShowResult(ConfigUI.ResultText result, bool showNext)
    {
        title.text = result.title;
        title.color = result.color;
        message.text = result.message;
        message.color = result.color;
        nextButton.gameObject.SetActive(showNext);
        Show();
    }

    protected override void Awake()
    {
        base.Awake();
        playAgainButton.onClick.AddListener(HandlePlayAgain);
        nextButton.onClick.AddListener(HandleNext);
        menuButton.onClick.AddListener(HandleMenu);
    }

    private void HandlePlayAgain() => EventDispatcher.Publish(OnPlayAgainClicked);
    private void HandleNext() => EventDispatcher.Publish(OnNextClicked);
    private void HandleMenu() => EventDispatcher.Publish(OnMenuClicked);

    protected override void OnDestroy()
    {
        if (playAgainButton) playAgainButton.onClick.RemoveListener(HandlePlayAgain);
        if (nextButton) nextButton.onClick.RemoveListener(HandleNext);
        if (menuButton) menuButton.onClick.RemoveListener(HandleMenu);
        base.OnDestroy();
    }
}
