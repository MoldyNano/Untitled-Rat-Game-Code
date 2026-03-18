using System.Linq;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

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

    public string[] GetCollectedCheeseIDs()
    {
        string combinedIDs = PlayerPrefs.GetString("CollectedCheeseIDs", string.Empty);
        Debug.Log(combinedIDs);

        if (string.IsNullOrEmpty(combinedIDs))
            return new string[0];

        return combinedIDs.Split(',');
    }

    public void SaveCheeseIDs(string[] cheeseIDs)
    {
        string combinedIDs = string.Join(",", cheeseIDs);
        PlayerPrefs.SetString("CollectedCheeseIDs", combinedIDs);
        PlayerPrefs.Save();
        Debug.Log("GameStateManager saved Cheese IDs: " + combinedIDs);
    }
}
