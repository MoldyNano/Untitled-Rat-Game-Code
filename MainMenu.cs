using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    /*[SerializeField] private Button startButton;

    /*private void OnEnable()
    {
        startButton.onClick.AddListener(() => GameSceneManager.Instance.LoadScene("Intro Cutscene"));
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveAllListeners();
    }#1#*/

    public void BackToMenu()
    {
        GameSceneManager.Instance.LoadScene("Start Screen");
    }

    public void StartGame()
    {
        GameSceneManager.Instance.LoadScene("Intro Cutscene");
    }
}
