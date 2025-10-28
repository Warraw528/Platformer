using UnityEngine;

public class IcePlatform : MonoBehaviour
{
    [Header("Настройки ледяной платформы")]
    [Range(0f, 1f)]
    public float iceFriction = 0.1f;        // Трение льда (0 = очень скользко, 1 = нормально)
    [Range(0f, 1f)]
    public float iceBounciness = 0.1f;      // Отскок от льда
    public bool isSuperIce = false;         // Супер-лед (еще более скользкий)
    public bool hasIceEffect = true;       // Включить визуальные эффекты
    
    [Header("Звуковые эффекты")]
    public AudioClip iceStepSound;          // Звук шагов по льду
    public AudioClip iceSlideSound;        // Звук скольжения
    
    [Header("Визуальные эффекты")]
    public ParticleSystem iceParticles;    // Частицы льда
    public GameObject iceTrail;            // След от скольжения
    
    private AudioSource audioSource;
    private PlayerController playerController;
    private float originalFriction;
    private float originalBounciness;
    private bool playerOnIce = false;
    
    void Start()
    {
        // Получаем компонент AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Настраиваем физический материал для платформы
        SetupPhysicsMaterial();
    }
    
    void SetupPhysicsMaterial()
    {
        // Создаем или получаем физический материал
        PhysicsMaterial iceMaterial = new PhysicsMaterial("IceMaterial");
        iceMaterial.dynamicFriction = iceFriction;
        iceMaterial.staticFriction = iceFriction;
        iceMaterial.bounciness = iceBounciness;
        iceMaterial.frictionCombine = PhysicsMaterialCombine.Minimum;
        iceMaterial.bounceCombine = PhysicsMaterialCombine.Minimum;
        
        // Применяем материал к коллайдеру
        Collider platformCollider = GetComponent<Collider>();
        if (platformCollider != null)
        {
            platformCollider.material = iceMaterial;
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerController = collision.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                ApplyIceEffect(collision.gameObject);
                playerOnIce = true;
                
                // Воспроизводим звук шага по льду
                if (iceStepSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(iceStepSound);
                }
                
                // Запускаем визуальные эффекты
                if (hasIceEffect && iceParticles != null)
                {
                    iceParticles.Play();
                }
            }
        }
    }
    
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && playerOnIce)
        {
            // Продолжаем применять эффект льда
            ApplyIceEffect(collision.gameObject);
            
            // Проверяем, скользит ли игрок
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null && playerRb.linearVelocity.magnitude > 2f)
            {
                // Воспроизводим звук скольжения
                if (iceSlideSound != null && audioSource != null && !audioSource.isPlaying)
                {
                    audioSource.PlayOneShot(iceSlideSound);
                }
            }
        }
    }
    
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            RemoveIceEffect(collision.gameObject);
            playerOnIce = false;
            
            // Останавливаем визуальные эффекты
            if (iceParticles != null)
            {
                iceParticles.Stop();
            }
        }
    }
    
    private void ApplyIceEffect(GameObject player)
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Сохраняем оригинальные значения при первом контакте
            if (!playerOnIce)
            {
                originalFriction = rb.linearDamping;
                originalBounciness = rb.angularDamping;
            }
            
            // Применяем эффект льда
            float targetFriction = isSuperIce ? iceFriction * 0.5f : iceFriction;
            rb.linearDamping = targetFriction;
            
            // Уменьшаем угловое затухание для более реалистичного скольжения
            rb.angularDamping = 0.1f;
            
            // Добавляем небольшой импульс для более плавного скольжения
            if (rb.linearVelocity.magnitude > 0.1f)
            {
                Vector3 slideDirection = rb.linearVelocity.normalized;
                rb.AddForce(slideDirection * 0.5f, ForceMode.VelocityChange);
            }
        }
        
        // Уведомляем контроллер игрока о том, что он на льду
        if (playerController != null)
        {
            playerController.SetOnIce(true);
        }
    }
    
    private void RemoveIceEffect(GameObject player)
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Восстанавливаем оригинальные значения
            rb.linearDamping = originalFriction;
            rb.angularDamping = originalBounciness;
        }
        
        // Уведомляем контроллер игрока о том, что он больше не на льду
        if (playerController != null)
        {
            playerController.SetOnIce(false);
        }
    }
    
    // Метод для изменения настроек льда во время выполнения
    public void SetIceProperties(float newFriction, float newBounciness, bool superIce = false)
    {
        iceFriction = newFriction;
        iceBounciness = newBounciness;
        isSuperIce = superIce;
        SetupPhysicsMaterial();
    }
    
    // Метод для включения/выключения эффектов
    public void SetIceEffects(bool enable)
    {
        hasIceEffect = enable;
        if (!enable && iceParticles != null)
        {
            iceParticles.Stop();
        }
    }
}