using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Vector3 respawnPosition = new Vector3(0, 1, 0);
    private Quaternion playerStartRotation;
    
    [Header("Health System")]
    public int damageAmount = 1;
    public float respawnDelay = 0.5f;
    
    private HealthSystem playerHealth;
    private bool isRespawning = false;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerStartRotation = player.transform.rotation;
            playerHealth = player.GetComponent<HealthSystem>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isRespawning)
        {
            if (playerHealth != null)
            {
                // Отнимаем HP
                playerHealth.TakeDamage(damageAmount);
                
                // Если игрок жив, респавним его
                if (playerHealth.IsAlive())
                {
                    StartCoroutine(RespawnPlayer(other));
                }
                // Если игрок умер, HealthSystem сам обработает смерть
            }
            else
            {
                // Если нет системы здоровья, используем старую логику
                other.transform.position = respawnPosition;
                other.transform.rotation = playerStartRotation;
            }
        }
    }
    
    private System.Collections.IEnumerator RespawnPlayer(Collider player)
    {
        isRespawning = true;
        
        // Небольшая задержка перед респавном
        yield return new WaitForSeconds(respawnDelay);
        
        // Респавн игрока
        player.transform.position = respawnPosition;
        player.transform.rotation = playerStartRotation;
        
        // Сбрасываем скорость игрока
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        isRespawning = false;
    }
}