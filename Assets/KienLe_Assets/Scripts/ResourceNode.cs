using UnityEngine;

public enum ResourceType
{
    Wood,
    Stone,
    Coal,
    Gold
}

public class ResourceNode : MonoBehaviour
{
    [Header("Stats")]
    public ResourceType resourceType;
    public float maxHealth = 50f;
    public float currentHealth;

    [Header("Loot Settings")]
    public GameObject itemPrefab;
    public int minDropAmount = 1;
    public int maxDropAmount = 3;
    public float spreadForce = 2f;

    [Header("UI & Effects")]
    public HealthBar healthBar;
    public GameObject destructionParticles;

    private void Start()
    {
        currentHealth = maxHealth;
        
        if (healthBar != null)
        {
            healthBar.Init(maxHealth);
            healthBar.gameObject.SetActive(false); // Hide by default
            Debug.Log($"ResourceNode {name} initialized with HealthBar.");
        }
        else
        {
            Debug.LogWarning($"ResourceNode {name} is MISSING HealthBar reference!");
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        if (healthBar != null)
        {
            healthBar.UpdateHealthSlider(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ShowHealthBar(bool show)
    {
        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(show);
            Debug.Log($"ResourceNode {name} ShowHealthBar({show})");
        }
    }

    private void Die()
    {
        SpawnLoot();

        if (destructionParticles != null)
        {
            Instantiate(destructionParticles, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void SpawnLoot()
    {
        if (itemPrefab == null) return;

        int amount = Random.Range(minDropAmount, maxDropAmount + 1);
        for (int i = 0; i < amount; i++)
        {
            GameObject loot = Instantiate(itemPrefab, transform.position, Quaternion.identity);
            
            // Add a small random force if the loot has a Rigidbody2D
            Rigidbody2D rb = loot.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 randomDir = Random.insideUnitCircle.normalized;
                rb.AddForce(randomDir * spreadForce, ForceMode2D.Impulse);
            }
        }
    }
}
