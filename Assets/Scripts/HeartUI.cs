using UnityEngine;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{
    [Header("Heart Images")]
    public RawImage[] heartImages; // Массив из 3 RawImage компонентов сердец
    public Color fullHeartColor = Color.red;
    public Color emptyHeartColor = Color.gray;
    
    [Header("Health System")]
    public HealthSystem healthSystem;
    
    private void Start()
    {
        // Автоматически найти HealthSystem на игроке, если не назначен
        if (healthSystem == null)
        {
            healthSystem = FindObjectOfType<HealthSystem>();
        }
        
        // Подписаться на события изменения здоровья
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged.AddListener(UpdateHearts);
            UpdateHearts(); // Обновить отображение при старте
        }
    }
    
    private void OnDestroy()
    {
        // Отписаться от событий при уничтожении объекта
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged.RemoveListener(UpdateHearts);
        }
    }
    
    public void UpdateHearts()
    {
        if (healthSystem == null) return;
        
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                // Показать полное сердце, если текущее здоровье больше индекса
                if (i < healthSystem.currentHealth)
                {
                    heartImages[i].color = fullHeartColor;
                }
                else
                {
                    // Показать пустое сердце
                    heartImages[i].color = emptyHeartColor;
                }
            }
        }
    }
    
    // Метод для ручного обновления (можно вызвать из других скриптов)
    public void RefreshHearts()
    {
        UpdateHearts();
    }
}
