using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class RatArmController : MonoBehaviour
{
    [Header("UI Settings")]
    public Image leftArmUI;
    public Image rightArmUI;
    public Sprite leftArmEmptySprite, rightArmEmptySprite;
    public Sprite leftArmCheeseSprite, rightArmCheeseSprite;

    [SerializeField]
    private float armUpY = 0f;
    [SerializeField]
    private float armDownY = -50f;
    [SerializeField]
    private float armTransitionDuration = 0.3f;

    private bool isLeftFull, isRightFull;
    private string leftArmCheeseID, rightArmCheeseID;

    // If the left hand is empty, assign cheese to it,
    // if not, assign cheese to the right hand, and return true for both cases.
    // If no hands are empty, return false.
    public bool PickUpCheese(Cheese cheese)
    {
        if (isLeftFull && isRightFull) {
            return false;
        }

        if (!isLeftFull)
        {
            leftArmUI.sprite = leftArmCheeseSprite;
            leftArmCheeseID = cheese.GetCheeseID();
            isLeftFull = true;
        }
        else if (!isRightFull)
        {
            rightArmUI.sprite = rightArmCheeseSprite;
            rightArmCheeseID = cheese.GetCheeseID();
            isRightFull = true;
        }

        return true;
    }

    public void ClearCheeseFromHands()
    {
        ClearCheeseIDs();
        ResetArmSprites();
    }

    private void ClearCheeseIDs()
    {
        leftArmCheeseID = string.Empty;
        rightArmCheeseID = string.Empty;
        isLeftFull = false;
        isRightFull = false;
    }

    private void ResetArmSprites()
    {
        leftArmUI.sprite = leftArmEmptySprite;
        rightArmUI.sprite = rightArmEmptySprite;
    }

    public string[] GetHeldCheeseIDs()
    {
        List<string> ids = new List<string>();

        if (!string.IsNullOrEmpty(leftArmCheeseID))
            ids.Add(leftArmCheeseID);

        if (!string.IsNullOrEmpty(rightArmCheeseID))
            ids.Add(rightArmCheeseID);

        return ids.ToArray();
    }
}
