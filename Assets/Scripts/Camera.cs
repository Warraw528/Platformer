using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Настройки цели")]
    public Transform target;        // цель (игрок)
    
    [Header("Настройки позиции")]
    public Vector3 offset = new Vector3(0f, 2f, -5f); // смещение камеры
    public float distance = 5f;     // расстояние от игрока
    public float height = 2f;       // высота камеры
    
    [Header("Настройки вращения")]
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -30f;
    public float maxVerticalAngle = 60f;
    
    [Header("Настройки плавности")]
    public float smoothSpeed = 5f;  // скорость плавного следования
    public float rotationSmoothSpeed = 10f;
    
    [Header("Настройки коллизий")]
    public LayerMask obstacleLayer = -1;
    public float collisionRadius = 0.2f;
    
    private float currentX = 0f;
    private float currentY = 0f;
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        // Блокируем курсор
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Если цель не назначена, ищем игрока автоматически
        if (target == null)
        {
            FindPlayer();
        }
    }
    
    void FindPlayer()
    {
        // Ищем объект с тегом "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            Debug.Log("Камера автоматически найдена цель: " + player.name);
        }
        else
        {
            // Если не найден по тегу, ищем по имени
            player = GameObject.Find("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("Камера автоматически найдена цель по имени: " + player.name);
            }
            else
            {
                // Если все еще не найден, ищем объект с компонентом PlayerController
                PlayerController playerController = FindObjectOfType<PlayerController>();
                if (playerController != null)
                {
                    target = playerController.transform;
                    Debug.Log("Камера автоматически найдена цель по компоненту: " + playerController.name);
                }
                else
                {
                    Debug.LogWarning("Камера не может найти игрока! Назначьте цель вручную в инспекторе.");
                }
            }
        }
    }

    void LateUpdate()
    {
        // Если цель потеряна, пытаемся найти её снова
        if (target == null)
        {
            FindPlayer();
            if (target == null) return;
        }

        // Получаем ввод мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        currentX += mouseX;
        currentY -= mouseY;
        currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);

        // Вычисляем желаемую позицию камеры
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 direction = rotation * Vector3.back;
        Vector3 desiredPosition = target.position + direction * distance + Vector3.up * height;

        // Проверяем коллизии с препятствиями
        RaycastHit hit;
        Vector3 rayDirection = (desiredPosition - target.position).normalized;
        float rayDistance = Vector3.Distance(target.position, desiredPosition);
        
        if (Physics.SphereCast(target.position, collisionRadius, rayDirection, out hit, rayDistance, obstacleLayer))
        {
            desiredPosition = hit.point + hit.normal * collisionRadius;
        }

        // Плавно перемещаем камеру
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / smoothSpeed);
        
        // Плавно поворачиваем камеру к игроку
        Vector3 lookDirection = target.position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(lookDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSmoothSpeed * Time.deltaTime);
    }

    void OnDrawGizmosSelected()
    {
        if (target == null) return;
        
        // Рисуем линию от камеры к игроку
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, target.position);
        
        // Рисуем сферу коллизии
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, collisionRadius);
    }
    
    // Публичные методы для управления камерой
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        Debug.Log("Цель камеры изменена на: " + (newTarget != null ? newTarget.name : "null"));
    }
    
    public void ResetCamera()
    {
        currentX = 0f;
        currentY = 0f;
        Debug.Log("Камера сброшена");
    }
}