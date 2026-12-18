using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private UIMainMenuView mainMenuView;
    private void Start()
    {
        mainMenuView = UIManager.instance.Get<UIMainMenuView>();
        mainMenuView.OnPlayClicked += EnterGame;
        AudioController.Instance?.PlayMusic(SoundName.MS_MainMenu);
        mainMenuView.Show();
    }

    private void OnDestroy()
    {
        if (!mainMenuView)
            return;

        mainMenuView.OnPlayClicked -= EnterGame;
    }

    private void EnterGame()
    {
        mainMenuView.Hide();
        LoadingService.Instance.LoadScene(SceneNames.GAMEPLAY).Forget();
    }
}
