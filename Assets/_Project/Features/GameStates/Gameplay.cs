using Cysharp.Threading.Tasks;
using UnityEngine;

public class Gameplay : MonoBehaviour
{
    private LevelManager levelManager;
    private UIGameplayView gameplayView;
    private UIResultView resultView;
    private EnemySpawner spawner;
    private int levelKills;
    private bool loading;

    private void Start()
    {
        AudioController.Instance?.PlayMusic(SoundName.MS_Combat);
        levelManager = LevelManager.Instance;
        var ui = UIManager.instance;
        gameplayView = ui.Get<UIGameplayView>();
        resultView = ui.Get<UIResultView>();

        spawner = levelManager.enemySpawner;
        spawner.OnEnemyDefeated += OnEnemyDefeated;
        gameplayView.SetKills(levelKills);
        levelManager.GameStateChanged += OnGameStateChanged;
        resultView.OnPlayAgainClicked += HandlePlayAgain;
        resultView.OnNextClicked += HandleNext;
        resultView.OnMenuClicked += HandleMenu;

        OnGameStateChanged(levelManager.CurrentGameState);
    }

    private void OnDestroy()
    {
        if (AudioController.Instance) AudioController.Instance.StopResultSound();
        if (levelManager)
            levelManager.GameStateChanged -= OnGameStateChanged;
        if (spawner)
            spawner.OnEnemyDefeated -= OnEnemyDefeated;

        if (!resultView)
            return;

        resultView.OnPlayAgainClicked -= HandlePlayAgain;
        resultView.OnNextClicked -= HandleNext;
        resultView.OnMenuClicked -= HandleMenu;
    }

    private void OnEnemyDefeated()
    {
        levelKills++;
        gameplayView.SetKills(levelKills);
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
                gameplayView.SetWave(levelManager.Areas.CurrentIndex + 1, levelManager.Current.GetAreaCount());
                gameplayView.Show();
                break;
            case GameState.Complete:
            case GameState.Failed:
                gameplayView.Hide();
                bool victory = state == GameState.Complete;
                AudioController.Instance?.StopMusic();
                AudioController.Instance?.PlayResultSound(
                    victory ? SoundName.GP_Victory : SoundName.GP_Defeat);
                var config = UIManager.instance.Config;
                resultView.ShowResult(victory ? config.Victory : config.Defeat, victory && levelManager.HasNextLevel);
                break;
        }
    }

    private void HandlePlayAgain()
    {
        LoadScene(SceneNames.GAMEPLAY);
    }

    private void HandleNext()
    {
        if (!loading && !LoadingService.Instance.IsLoading && levelManager.TryNextLevel())
        {
            LoadScene(SceneNames.GAMEPLAY);
        }
    }

    private void HandleMenu()
    {
        LoadScene(SceneNames.MAIN_MENU);
    }
    private void LoadScene(string scene)
    {
        if (loading || LoadingService.Instance.IsLoading)
            return;

        loading = true;
        AudioController.Instance?.StopResultSound();
        HideViews();
        // Single-mode transitions also unload the current additive level and its NavMesh.
        LoadingService.Instance.LoadScene(scene).Forget();
    }

    private void HideViews()
    {
        gameplayView.Hide(true);
        resultView.Hide(true);
    }
}
