using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public ParticleSystem particleDestruction;
    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Obstacle"))
        {
            Instantiate(
                particleDestruction, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
