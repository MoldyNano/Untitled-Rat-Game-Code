using UnityEngine;

/// <summary>
/// Abstract class representing any holdable item.
/// The collider attached to this gameObject determines the range in which
/// the player is able to pick up the item when they hover their mouse over it.
/// </summary>
public abstract class HoldableItem : MonoBehaviour
{
    [Header("Pickup Settings")]
    public GameObject pickupPrompt;

    protected bool playerInRange;
    protected RatArmController playerArmController;

    protected virtual void Awake()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null && player.TryGetComponent<RatArmController>(out var armController))
        {
            playerArmController = armController;
        }

        if (pickupPrompt != null)
            pickupPrompt.SetActive(false);
    }

    protected virtual void Update()
    {
        if (playerInRange)
        {
            pickupPrompt.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                TryPickUp();
            }
        }
        else
        {
            pickupPrompt.SetActive(false);
        }
    }

    protected virtual void OnTriggerEnter(Collider col)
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

    public virtual void TryPickUp()
    {
        // temporary
        Destroy(gameObject);
    }
}
