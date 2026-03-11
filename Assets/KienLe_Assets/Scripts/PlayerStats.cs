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


    public float baseDamage = 10f;
    public float currentDamage = 10f;

    [Header("States")]
    public bool isExhausted = false;
    private Animator animator;

    private const string PLAYER_HP_KEY = "PlayerHP";
    private const string PLAYER_STAMINA_KEY = "PlayerStamina";
    private const string GAME_SAVED_KEY = "GameSaved";

    void Start()
    {
        LoadPlayerStats();
        animator = GetComponent<Animator>();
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
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerHurt();
        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player has died!");
        if (animator != null) animator.SetTrigger("isDead");
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerDeath();

        if (InGameUiManager.Instance != null)
        {
            InGameUiManager.Instance.ShowLose();
        }
        else
        {
            Debug.LogWarning("InGameUiManager.Instance is null. Lose UI will not show.");
        }
    }

    public void AddHP(float amount)
    {
        currentHP = Mathf.Min(currentHP + amount, maxHP);
    }

    public void AddStamina(float amount)
    {
        currentStamina = Mathf.Min(currentStamina + amount, maxStamina);
    }

    void LoadPlayerStats()
    {
        if (PlayerPrefs.HasKey(PLAYER_HP_KEY) && PlayerPrefs.HasKey(PLAYER_STAMINA_KEY))
        {
            currentHP = PlayerPrefs.GetFloat(PLAYER_HP_KEY);
            currentStamina = PlayerPrefs.GetFloat(PLAYER_STAMINA_KEY);
            Debug.Log("Player stats loaded - HP: " + currentHP + ", Stamina: " + currentStamina);
        }
        else
        {
            currentHP = maxHP;
            currentStamina = maxStamina;
            Debug.Log("No saved stats found, using max values");
        }
    }

    public void SavePlayerStats()
    {
        PlayerPrefs.SetFloat(PLAYER_HP_KEY, currentHP);
        PlayerPrefs.SetFloat(PLAYER_STAMINA_KEY, currentStamina);
        PlayerPrefs.SetInt(GAME_SAVED_KEY, 1);
        PlayerPrefs.Save();
        Debug.Log("Player stats saved - HP: " + currentHP + ", Stamina: " + currentStamina);
    }

    void OnApplicationQuit()
    {
        SavePlayerStats();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SavePlayerStats();
        }
    }


    // --- CHÈN THÊM ĐOẠN NÀY VÀO CUỐI FILE ---
    public System.Collections.IEnumerator BuffDamage(float amount, float duration)
    {
        currentDamage += amount;
        Debug.Log("Damage đã tăng lên: " + currentDamage);

        yield return new WaitForSeconds(duration); // Chờ hết thời gian (duration)

        currentDamage -= amount;
        Debug.Log("Hết thời gian buff, Damage trở lại: " + currentDamage);
    }
}