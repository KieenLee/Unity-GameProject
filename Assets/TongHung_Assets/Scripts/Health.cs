using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] protected int maxHP = 100;
    protected int currentHealth;
    
    [HideInInspector] public bool isLoadedFromSave = false;

    protected virtual void Start()
    {
        if (!isLoadedFromSave)
        {
            currentHealth = maxHP;
        }
    }

    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    public int GetCurrentHP()
    {
        return currentHealth;
    }

    public int GetMaxHP()
    {
        return maxHP;
    }

    public void SetHealthValues(int current, int max)
    {
        isLoadedFromSave = true;
        maxHP = max;
        currentHealth = current;
    }
}