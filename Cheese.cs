using UnityEngine;

/// <summary>
/// A holdable and collectible cheese item with a unique ID so that the
/// game can track which cheeses on the map have been collected and
/// returned to the rat hole.
/// </summary>
public class Cheese : HoldableItem
{
    [SerializeField] private string _cheeseID;

    public override void TryPickUp()
    {
        bool hasPickedUp = false;

        if (playerArmController != null)
            hasPickedUp = playerArmController.PickUpCheese(this);

        if (hasPickedUp)
            base.TryPickUp();
    }

    public string GetCheeseID()
    {
        return _cheeseID;
    }
}
