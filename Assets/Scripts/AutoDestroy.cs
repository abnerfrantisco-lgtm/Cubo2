using UnityEngine;

public class AutoDestroy : MonoBehaviour
{


    [Header("Auto Destroy Settings")]
    [Range(0f, 10f)]
    [SerializeField] private float destroyTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
        Destroy(gameObject, destroyTime);
    }


}
