using UnityEngine;

/// <summary>
/// Gắn vào prefab Turret. Tự động tìm quái gần nhất trong tầm và tấn công theo chu kỳ.
/// </summary>
public class TurretController : MonoBehaviour
{
    [Header("Attack Settings")]
    [Tooltip("Tầm phát hiện và tấn công quái (world units)")]
    public float attackRange = 5f;

    [Tooltip("Sát thương mỗi lần bắn")]
    public int damage = 20;

    [Tooltip("Số lần bắn mỗi giây")]
    public float fireRate = 1f;

    [Header("Bullet (tuỳ chọn)")]
    [Tooltip("Prefab đạn - để trống nếu muốn sát thương tức thì không có đạn")]
    public GameObject bulletPrefab;

    [Tooltip("Điểm bắn ra đạn (nếu dùng bulletPrefab)")]
    public Transform firePoint;

    [Header("Enemy Layer")]
    public LayerMask enemyLayer;

    private void Awake()
    {
        // Tự động tìm FirePoint nếu chưa gán trong Inspector
        if (firePoint == null)
        {
            firePoint = transform.Find("FirePoint");
        }
    }

    // ---- private ----
    private float fireCooldown = 0f;
    private EnemyBase currentTarget;

    void Update()
    {
        fireCooldown -= Time.deltaTime;

        // Cập nhật target mỗi frame
        FindClosestEnemy();

        if (currentTarget != null && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / fireRate;
        }
    }

    void FindClosestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        float minDist = Mathf.Infinity;
        EnemyBase closest = null;

        foreach (var hit in hits)
        {
            EnemyBase enemy = hit.GetComponent<EnemyBase>();
            if (enemy == null) enemy = hit.GetComponentInParent<EnemyBase>();

            if (enemy != null)
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    closest = enemy;
                }
            }
        }

        currentTarget = closest;
    }

    void Shoot()
    {
        if (currentTarget == null) return;

        if (bulletPrefab != null)
        {
            // Điểm bắn: Nếu không có firePoint thì dùng chính vị trí Turret
            Vector3 spawnPos = (firePoint != null) ? firePoint.position : transform.position;

            GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
            TurretBullet tb = bullet.GetComponent<TurretBullet>();
            
            if (tb != null)
            {
                tb.Init(currentTarget.transform, damage);
            }
            else
            {
                Debug.LogWarning("BulletPrefab is missing TurretBullet component! Dealing instant damage instead.");
                currentTarget.TakeDamage(damage);
            }
        }
        else
        {
            // --- Không có đạn: sát thương tức thì ---
            currentTarget.TakeDamage(damage);
            Debug.Log($"Turret hit {currentTarget.name} for {damage} damage (Instant).");
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayTurret();
    }

    // Vẽ tầm bắn trong Scene View để dễ debug
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
