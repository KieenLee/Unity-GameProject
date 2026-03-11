using UnityEngine;

public enum ResourceType
{
    Wood,
    Stone,
    Coal,
    Gold,
    BeeTroot,
    Plank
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

    [HideInInspector] public ResourceSpawner spawner;
    [HideInInspector] public ResourceSpawner.Resource resourceData;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.Init(maxHealth);
            healthBar.gameObject.SetActive(false);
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
        }
    }

    void Die()
    {
        SpawnLoot();

        if (destructionParticles != null)
        {
            Instantiate(destructionParticles, transform.position, Quaternion.identity);
        }

        if (spawner != null)
        {
            spawner.ResourceDestroyed(resourceData);
        }

        Destroy(gameObject);
    }

    void SpawnLoot()
    {
        if (itemPrefab == null) return;

        int amount = Random.Range(minDropAmount, maxDropAmount + 1);

        for (int i = 0; i < amount; i++)
        {
            GameObject item = Instantiate(itemPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

            Rigidbody2D rb = item.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                Vector2 force = new Vector2(Random.Range(-1f, 1f), 2f);
                rb.AddForce(force * spreadForce, ForceMode2D.Impulse);
            }
        }
    }
}