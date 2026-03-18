using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class RatHole : MonoBehaviour
{
    // Displays num collected cheese / total num cheeses
    public TextMeshProUGUI collectedText;
    public bool tutorial;

    // Should store all of the collectible cheeses in the scene here
    public Cheese[] inSceneCheeses;
    [Header("Deposit Settings")]
    public GameObject depositPrompt;
    [SerializeField] private PlayerMovement playerController;
    [SerializeField] private RatArmController rac;
    [SerializeField] private string nextScene;
    [SerializeField] private GameObject victoryScreen;

    private string[] inSceneCheeseIDs;

    // stores all cheese ids that are collected
    // shouldn't be saved until going back to rat hole
    private string[] collectedCheeseIDs;

    private bool playerInRange;

    private void Start()
    {
        HashSet<string> collectedCheeseSet = new HashSet<string>();
        if (GameStateManager.Instance != null)
        {
            collectedCheeseIDs = GameStateManager.Instance.GetCollectedCheeseIDs();
            collectedCheeseSet = new HashSet<string>(collectedCheeseIDs);
        }

        inSceneCheeseIDs = new string[inSceneCheeses.Length];
        for (int i = 0; i < inSceneCheeses.Length; i++)
        {
            if (collectedCheeseSet.Contains(inSceneCheeses[i].GetCheeseID()))
            {
                inSceneCheeses[i].gameObject.SetActive(false);
            }
        }

        collectedText.text = collectedCheeseIDs.Length.ToString() + "/" + inSceneCheeseIDs.Length.ToString();
    }

    private void Update()
    {
        if (playerInRange)
        {
            depositPrompt.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                DepositCheese();
            }
        }
        else
        {
            depositPrompt.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void DepositCheese()
    {
        collectedCheeseIDs = collectedCheeseIDs.Concat(rac.GetHeldCheeseIDs()).ToArray();
        GameStateManager.Instance.SaveCheeseIDs(collectedCheeseIDs);

        rac.ClearCheeseFromHands();
        Debug.Log("Rathole Collected Cheese IDs " + collectedCheeseIDs);

        collectedText.text = collectedCheeseIDs.Length.ToString() + "/" + inSceneCheeseIDs.Length.ToString();
        if (collectedCheeseIDs.Length == inSceneCheeseIDs.Length)
        {
            WinGame();
        }
    }


    // Should be called whenever all cheeses are collected
    private void WinGame()
    {
        playerController.LockControls();
        if (tutorial)
        {
            PlayerPrefs.SetString("CollectedCheeseIDs", "");
            PlayerPrefs.Save();
        } 
        else
        {
            // reset playerprefs
            PlayerPrefs.SetString("CollectedCheeseIDs", "");
            PlayerPrefs.Save();

            // transition to win screen
            //victoryScreen.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        GameSceneManager.Instance.LoadScene(nextScene);
    }
}
