using Cysharp.Threading.Tasks;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private UIMainMenuView mainMenuView;

    private void Start()
    {
        mainMenuView = UIManager.instance.Get<UIMainMenuView>();
        mainMenuView.OnPlayClicked += EnterGame;
        mainMenuView.OnQuitClicked += ExitGame;
        AudioController.Instance?.PlayMusic(SoundName.MS_MainMenu);
        mainMenuView.Show();
    }

    private void OnDestroy()
    {
        if (!mainMenuView)
            return;

        mainMenuView.OnPlayClicked -= EnterGame;
        mainMenuView.OnQuitClicked -= ExitGame;
    }

    private void EnterGame()
    {
        mainMenuView.Hide();
        LoadingService.Instance.LoadScene(SceneNames.GAMEPLAY).Forget();
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
