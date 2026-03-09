using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardianStatue : Health
{
    public static GuardianStatue Instance;
    public HealthBar healthBar;
    public GameObject nomalImage;   
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    protected override void Start()
    {
        base.Start();
        healthBar.Init(maxHP);
    }
    public override void TakeDamage(int damage)
    {
        currentHP -= damage;
        healthBar.UpdateHealthSlider(currentHP);
        if (currentHP <= 0)
        {
            Die();
        }
    }
    [ContextMenu("Take Damage")]
    public void testTakeDame()
    {
        TakeDamage(10);
    }
    protected override void Die()
    {
        Debug.Log("Shrine Destroyed - Game Over");
        nomalImage.SetActive(false);
        InGameUiManager.Instance.ShowLose();
    }
}
