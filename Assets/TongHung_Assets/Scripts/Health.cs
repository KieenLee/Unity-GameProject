using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] protected int maxHP = 100;
    protected int currentHP;

    protected virtual void Start()
    {
        currentHP = maxHP;
    }

    public virtual void TakeDamage(int damage)
    {
        currentHP -= damage;

        if (currentHP <= 0)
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
        return currentHP;
    }
}