using UnityEngine;

public class VehicleHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private VehicleData vehicleData;

    private float currentHealth;
    private bool isAlive = true;
    

    public float MaxHealth => vehicleData.MaxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsAlive => isAlive;
    public VehicleData Data => vehicleData;

    public event System.Action OnDied;
    public event System.Action<float, float> OnHealthChanged;
    private void Awake(){
        ResetHealth();
    }

    public void TakeDamage(float damageAmount, DamageType damageType)
    {
        if (!isAlive || damageAmount <= 0f)
        {
            return;
        }

        float finalDamage = damageAmount;

        switch (damageType)
        {
            case DamageType.Collision:
                break;

            case DamageType.Explosion:
                break;

            case DamageType.Projectile:
                break;

            case DamageType.Blade:
                break;

            default:
                return;
        }

        currentHealth = Mathf.Max(currentHealth - finalDamage, 0f);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void ResetHealth(){
        
        currentHealth = MaxHealth;
        isAlive = true;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Die()
    {
        isAlive = false;
        OnDied?.Invoke();
    }
}