using UnityEngine;

public class Bouncer : MonoBehaviour
{
    [SerializeField] private float bounceForce = 500f;

    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем наличие компонента игрока
        if (collision.gameObject.TryGetComponent<PlayerController>(out var player))
        {
            // Применяем силу вверх
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Vector3.up * bounceForce);
            }
        }
    }
}
