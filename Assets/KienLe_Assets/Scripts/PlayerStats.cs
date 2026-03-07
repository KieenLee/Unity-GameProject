using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHP = 100f;
    public float currentHP;
    public float healthRegenRate = 1f;
    public float exhaustedDamageRate = 1f;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaRegenRate = 10f;
    public float idleStaminaDrain = 0.3f;
    public float walkStaminaDrain = 0.8f;
    public float sprintStaminaDrain = 1.5f;

    [Header("States")]
    public bool isExhausted = false;

    void Start()
    {
        currentHP = maxHP;
        currentStamina = maxStamina;
    }

    void Update()
    {
        CheckExhaustionRecovery();
        HandleHealthRegeneration();
        HandleExhaustedDamage();
    }

    void CheckExhaustionRecovery()
    {
        if (isExhausted && currentStamina > 5f)
        {
            isExhausted = false;
        }
    }

    void HandleHealthRegeneration()
    {
        if (currentStamina >= maxStamina && currentHP < maxHP)
        {
            currentHP += healthRegenRate * Time.deltaTime;
            currentHP = Mathf.Min(currentHP, maxHP);
        }
    }

    void HandleExhaustedDamage()
    {
        if (isExhausted && currentHP > 0)
        {
            currentHP -= exhaustedDamageRate * Time.deltaTime;
            if (currentHP <= 0)
            {
                currentHP = 0;
                Die();
            }
        }
    }

    public void SpendStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina <= 0)
        {
            currentStamina = 0;
            isExhausted = true;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHP -= amount;
        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player has died!");
        // Add death transition or respawn logic here
    }

    public void AddHP(float amount)
    {
        currentHP = Mathf.Min(currentHP + amount, maxHP);
    }

    public void AddStamina(float amount)
    {
        currentStamina = Mathf.Min(currentStamina + amount, maxStamina);
    }
}
