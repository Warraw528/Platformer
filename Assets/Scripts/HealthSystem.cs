using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;
    
    [Header("Events")]
    public UnityEvent OnHealthChanged;
    public UnityEvent OnPlayerDeath;
    public UnityEvent OnHealthRestored;
    
    private void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke();
    }
    
    public void TakeDamage(int damage = 1)
    {
        if (currentHealth <= 0) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        OnHealthChanged?.Invoke();
        
        if (currentHealth <= 0)
        {
            OnPlayerDeath?.Invoke();
        }
    }
    
    public void Heal(int healAmount = 1)
    {
        if (currentHealth >= maxHealth) return;
        
        currentHealth += healAmount;
        currentHealth = Mathf.Min(maxHealth, currentHealth);
        
        OnHealthChanged?.Invoke();
        OnHealthRestored?.Invoke();
    }
    
    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke();
        OnHealthRestored?.Invoke();
    }
    
    public bool IsAlive()
    {
        return currentHealth > 0;
    }
    
    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }
}
