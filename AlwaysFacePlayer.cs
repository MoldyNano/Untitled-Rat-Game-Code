using UnityEngine;

/// <summary>
/// Objects with this script attached will always turn to face
/// towards the player. Intended for 2D sprites.
/// </summary>
public class AlwaysFacePlayer : MonoBehaviour
{
    [SerializeField] private bool lockY;
    private Transform _playerTransform;

    private void Awake()
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void FixedUpdate()
    {
        if (_playerTransform == null)
            return;

        Vector3 direction = _playerTransform.position - transform.position;
        if (lockY)
            direction.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        targetRotation *= Quaternion.Euler(0, 180f, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }
}
