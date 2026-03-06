using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public float maxhealth;
    public float currentHealth;
    public void Init(float _maxhealth)
    {
        maxhealth= _maxhealth;
        currentHealth = maxhealth;
        healthSlider.value = 1;
    }
    public void UpdateHealthSlider(float health)
    {
        if(health < 0) health = 0;
        currentHealth = health;
        healthSlider.value= currentHealth/maxhealth;
        Debug.Log($"Health Updated: {currentHealth}/{maxhealth} ({healthSlider.value * 100}%)");
    }
}
