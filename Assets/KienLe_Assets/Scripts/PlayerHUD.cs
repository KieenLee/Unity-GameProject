using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Stats Reference")]
    public PlayerStats playerStats;

    [Header("UI Elements")]
    public Slider healthSlider;
    public Slider staminaSlider;
    public GameObject interactionPrompt; // "Nhấn E để sử dụng"

    void Awake()
    {
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
    }

    void Start()
    {
        if (playerStats == null)
        {
            playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        }
    }

    void Update()
    {
        if (playerStats != null)
        {
            UpdateBars();
        }
    }

    void UpdateBars()
    {
        if (healthSlider != null)
        {
            healthSlider.value = playerStats.currentHP / playerStats.maxHP;
        }

        if (staminaSlider != null)
        {
            staminaSlider.value = playerStats.currentStamina / playerStats.maxStamina;
        }
    }
    public void ToggleInteractionPrompt(bool active)
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(active);
        }
    } 
}