using UnityEngine;
using UnityEngine.SceneManagement;

public class Gameplay : MonoBehaviour
{
    private LevelManager levelManager;
    private UIGameplayView gameplayView;
    private UIResultView resultView;
    private bool loading;

    private void Start()
    {
        levelManager = LevelManager.Instance;
        var ui = UIManager.instance;
        gameplayView = ui.Get<UIGameplayView>();
        resultView = ui.Get<UIResultView>();

        levelManager.GameStateChanged += OnGameStateChanged;
        resultView.OnPlayAgainClicked += HandlePlayAgain;
        resultView.OnNextClicked += HandleNext;
        resultView.OnMenuClicked += HandleMenu;

        OnGameStateChanged(levelManager.CurrentGameState);
    }

    private void OnDestroy()
    {
        if (levelManager)
            levelManager.GameStateChanged -= OnGameStateChanged;

        if (!resultView)
            return;

        resultView.OnPlayAgainClicked -= HandlePlayAgain;
        resultView.OnNextClicked -= HandleNext;
        resultView.OnMenuClicked -= HandleMenu;
    }

    private void OnGameStateChanged(GameState state)
    {
        if (loading)
            return;

        switch (state)
        {
            case GameState.Init:
                HideViews();
                break;
            case GameState.Idle:
            case GameState.Playing:
                resultView.Hide();
                gameplayView.Show();
                break;
            case GameState.Complete:
            case GameState.Failed:
                gameplayView.Hide();
                bool victory = state == GameState.Complete;
                var config = UIManager.instance.Config;
                resultView.ShowResult(victory ? config.Victory : config.Defeat, victory);
                break;
        }
    }

    private void HandlePlayAgain() => LoadScene(SceneManager.GetActiveScene().name);

    private void HandleNext()
    {
        if (!loading && levelManager.TryNextLevel())
            LoadScene(SceneNames.GAMEPLAY);
    }

    private void HandleMenu() => LoadScene(SceneNames.MAIN_MENU);

    private void LoadScene(string scene)
    {
        if (loading)
            return;

        loading = true;
        HideViews();
        SceneManager.LoadScene(scene);
    }

    private void HideViews()
    {
        gameplayView.Hide(true);
        resultView.Hide(true);
    }
}
