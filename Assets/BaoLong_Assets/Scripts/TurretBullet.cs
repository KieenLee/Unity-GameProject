using UnityEngine;

/// <summary>
/// Đạn bay của Turret. Tự di chuyển tới target và gây sát thương khi chạm.
/// </summary>
public class TurretBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 8f;
    public float maxLifetime = 4f;

    private Transform target;
    private int damage;
    private float lifetime;

    public void Init(Transform enemyTarget, int damageAmount)
    {
        target = enemyTarget;
        damage = damageAmount;
        lifetime = 0f;
    }

    void Update()
    {
        lifetime += Time.deltaTime;
        if (lifetime >= maxLifetime)
        {
            Destroy(gameObject);
            return;
        }

        if (target == null)
        {
            // Target chết rồi, tự huỷ
            Destroy(gameObject);
            return;
        }

        // Bay về phía target
        Vector2 dir = (target.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Khi tới nơi
        if (Vector2.Distance(transform.position, target.position) < 0.2f)
        {
            Hit();
        }
    }

    void Hit()
    {
        if (target != null)
        {
            EnemyBase enemy = target.GetComponent<EnemyBase>();
            if (enemy == null) enemy = target.GetComponentInParent<EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log($"TurretBullet hit {target.name} for {damage} damage.");
            }
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyBase enemy = other.GetComponent<EnemyBase>();
        if (enemy == null) enemy = other.GetComponentInParent<EnemyBase>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
