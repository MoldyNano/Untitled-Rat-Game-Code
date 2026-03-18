using UnityEngine;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private Button restartButton;

    private void OnEnable()
    {
        restartButton.onClick.AddListener(() => GameSceneManager.Instance.RestartLevel());
    }

    private void OnDisable()
    {
        restartButton.onClick.RemoveAllListeners();
    }
}
