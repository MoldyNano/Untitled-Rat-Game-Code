using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        if (sceneName == "TutorialRatGame")
        {
            PlayerPrefs.SetString("CollectedCheeseIDs", "");
            PlayerPrefs.Save();
        }
        StartCoroutine(GameObject.FindAnyObjectByType<SceneFader>().FadeAndLoadScene(SceneFader.FadeDirection.In, sceneName));
    }

    public void RestartLevel()
    {
        UnityEngine.Debug.Log("meow");
        LoadScene(SceneManager.GetActiveScene().name);
        // deathScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // Time.timeScale = 1f; // unfreeze if you froze it
    }
}
