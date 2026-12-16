using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public sealed class GameFlowView : UIViewBase
{
    [FormerlySerializedAs("TextStatus")]
    [SerializeField, BoxGroup("Screen References"), Required]
    private Text textStatus;

    [FormerlySerializedAs("ButtonPlay")]
    [SerializeField, BoxGroup("Button References"), Required]
    private Button buttonPlay;

    [FormerlySerializedAs("ButtonPause")]
    [SerializeField, BoxGroup("Button References"), Required]
    private Button buttonPause;

    [FormerlySerializedAs("ButtonComplete")]
    [SerializeField, BoxGroup("Button References"), Required]
    private Button buttonComplete;

    [FormerlySerializedAs("ButtonMenu")]
    [SerializeField, BoxGroup("Button References"), Required]
    private Button buttonMenu;

    private UIButton playControl;
    private UIButton pauseControl;
    private UIButton completeControl;
    private UIButton menuControl;
    private bool hasInitializedControls;

    protected override void Awake()
    {
        base.Awake();
        InitializeControls();
    }

    private void InitializeControls()
    {
        if (hasInitializedControls)
        {
            return;
        }

        playControl = UIButton.GetOrCreate(buttonPlay);
        pauseControl = UIButton.GetOrCreate(buttonPause);
        completeControl = UIButton.GetOrCreate(buttonComplete);
        menuControl = UIButton.GetOrCreate(buttonMenu);
        playControl.OnClicked += PlayClickedHandler;
        pauseControl.OnClicked += PauseClickedHandler;
        completeControl.OnClicked += CompleteClickedHandler;
        menuControl.OnClicked += MenuClickedHandler;
        hasInitializedControls = true;
    }

    protected override void OnDestroy()
    {
        if (hasInitializedControls)
        {
            playControl.OnClicked -= PlayClickedHandler;
            pauseControl.OnClicked -= PauseClickedHandler;
            completeControl.OnClicked -= CompleteClickedHandler;
            menuControl.OnClicked -= MenuClickedHandler;
        }
        base.OnDestroy();
    }

    public void Render(GameFlowState state)
    {
        InitializeControls();
        SetVisible(state != GameFlowState.Preloading && state != GameFlowState.Loading);
        textStatus.text = state.ToString();
        playControl.SetVisible(state == GameFlowState.Menu);
        pauseControl.SetVisible(state == GameFlowState.Playing || state == GameFlowState.Paused);
        buttonPause.GetComponentInChildren<Text>().text = state == GameFlowState.Paused ? "Resume" : "Pause";
        completeControl.SetVisible(state == GameFlowState.Playing);
        menuControl.SetVisible(state == GameFlowState.Playing || state == GameFlowState.Paused || state == GameFlowState.Completed || state == GameFlowState.Failed);
    }

    private void PlayClickedHandler()
    {
        GameFlowEvents.RequestPlay();
    }

    private void PauseClickedHandler()
    {
        GameFlowEvents.RequestPause();
    }

    private void CompleteClickedHandler()
    {
        GameFlowEvents.RequestComplete();
    }

    private void MenuClickedHandler()
    {
        GameFlowEvents.RequestMenu();
    }
}
