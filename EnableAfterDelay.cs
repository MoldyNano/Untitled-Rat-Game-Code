using UnityEngine;

public class EnableAfterDelay : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private float delayTime = 2f;
    void Start()
    {
        Invoke(nameof(EnableObject), delayTime);
    }

    void EnableObject()
    {
        target.SetActive(true);
    }
}
