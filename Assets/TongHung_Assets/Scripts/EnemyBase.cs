using UnityEngine;
using UnityEngine.AI;

public class EnemyBase : MonoBehaviour
{
    [Header("Combat")]
    public int damage = 10;
    public int maxHealth = 100;
    public int currentHealth = 100;
    public float attackRange = 1.5f;
    public float aggroRange = 6f;
    public float attackCooldown = 1f;
    public HealthBar healthBar;
    public Animator animator;

    protected float lastAttackTime;
    protected Vector3 lastPosition;

    protected NavMeshAgent agent;

    protected Transform player;
    public GuardianStatue guardian;
    bool isDead = false;
    
    [HideInInspector] public bool isLoadedFromSave = false;

    void Start()
    {
        guardian = GuardianStatue.Instance;
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        lastPosition = transform.position;

        if (!isLoadedFromSave)
        {
            currentHealth = maxHealth;
        }
        
        healthBar.Init(maxHealth);
        healthBar.UpdateHealthSlider(currentHealth);
    }

    void Update()
    {
        if (player == null || guardian == null || isDead) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Transform target = (distanceToPlayer <= aggroRange) ? player : guardian.transform;

        float distanceToTarget = Vector2.Distance(transform.position, target.position);

        if (distanceToTarget > attackRange && !(target == guardian.transform && distanceToTarget < 1f))
        {
            MoveToTarget(target);
        }
        else
        {
            AttackTarget(target);
        }
        
        UpdateFacingDirection();
    }

    void MoveToTarget(Transform target)
    {
        agent.isStopped = false;
        agent.SetDestination(target.position);

        animator.SetTrigger("walk");
        Debug.Log("move to target");
    }

    void AttackTarget(Transform target)
    {
        agent.isStopped = true;
        animator.ResetTrigger("walk");
        Debug.Log("attack target");

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            animator.SetTrigger("attack");
            AudioManager.Instance.PlayEnemyAttack();

            PlayerStats playerStats = target.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(damage);
            }
            Health guardianHealth = target.GetComponent<Health>();
            if (guardianHealth != null)
            {
                guardianHealth.TakeDamage(damage);
            }

            lastAttackTime = Time.time;
        }
    }
    
    void UpdateFacingDirection()
    {
        float moveX = transform.position.x - lastPosition.x;
        
        if (Mathf.Abs(moveX) > 0.01f)
        {
            Vector3 newScale = transform.localScale;
            newScale.x = moveX > 0 ? 1 : -1;
            animator.transform.localScale = newScale;
        }
        
        lastPosition = transform.position;
    }
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth < 0) currentHealth = 0;
        healthBar.UpdateHealthSlider(currentHealth);
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
        isDead = true;
        Debug.Log("Enemy Died");
        agent.isStopped = true;
        animator.SetTrigger("death");

        // Notify QuestManager
        if (QuestManager.Instance != null)
            QuestManager.Instance.OnEnemyKilled();

        Destroy(gameObject, 2f);
    }
}