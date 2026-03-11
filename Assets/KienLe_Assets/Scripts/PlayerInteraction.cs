using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float interactionRange = 3f;
    public LayerMask targetLayers; // Layers 7, 8, 9

    [Header("References")]
    public PlayerHUD playerHUD;
    public Transform playerTransform;

    [Header("Mining Settings")]
    public float miningDamagePerClick = 10f;
    public float miningStaminaCostPerClick = 1.25f;
    
    [Header("Attack Settings")]
    public float attackRadius = 1.0f;
    public float attackOffset = 0.5f;
    public float attackStaminaCost = 2.0f;
    public LayerMask enemyLayers;

    private GameObject currentTarget;
    private GameObject currentGroundTracker;
    private ResourceNode currentResourceNode;
    private Animator animator;

    void Start()
    {
        if (playerTransform == null) playerTransform = transform;
        if (playerHUD == null) playerHUD = GetComponent<PlayerHUD>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        HandleRaycast();
        HandleInput();
    }

    void HandleRaycast()
    {
        // 1. Raycast từ Camera theo hướng chuột
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, targetLayers);

        if (hit.collider != null)
        {
            float distance = Vector2.Distance(playerTransform.position, hit.point);

            // 2. Kiểm tra khoảng cách
            if (distance <= interactionRange)
            {
                if (currentTarget != hit.collider.gameObject)
                {
                    ClearCurrentTarget();
                    SetNewTarget(hit.collider.gameObject);
                }
                return;
            }
        }

        // Nếu không chạm gì hoặc quá xa -> Xóa trạng thái
        ClearCurrentTarget();
    }

    void SetNewTarget(GameObject obj)
    {
        currentTarget = obj;
        Debug.Log($"New Target: {obj.name} on Layer {obj.layer}");

        // 3. Kích hoạt GroundTracker
        Transform tracker = obj.transform.Find("GroundTracker");
        if (tracker == null) tracker = obj.transform.parent?.Find("GroundTracker"); // Check parent too

        if (tracker != null)
        {
            currentGroundTracker = tracker.gameObject;
            currentGroundTracker.SetActive(true);
        }

        // 4. Hiển thị gợi ý phím E nếu là Building (Layer 9)
        if (obj.layer == 9 && playerHUD != null)
        {
            playerHUD.ToggleInteractionPrompt(true);
        }

        // 5. Kiểm tra ResourceNode (Layer 7, 8, 10)
        if (obj.layer == 7 || obj.layer == 8 || obj.layer == 10)
        {
            currentResourceNode = obj.GetComponentInParent<ResourceNode>();
            if (currentResourceNode != null)
            {
                currentResourceNode.ShowHealthBar(true);
                Debug.Log($"ResourceNode found on {currentResourceNode.gameObject.name}");
            }
            else
            {
                Debug.LogWarning($"GameObject {obj.name} is on Layer {obj.layer} but no ResourceNode found in parent chain!");
            }
        }
    }

    void ClearCurrentTarget()
    {
        if (currentGroundTracker != null)
        {
            currentGroundTracker.SetActive(false);
            currentGroundTracker = null;
        }

        if (playerHUD != null)
        {
            playerHUD.ToggleInteractionPrompt(false);
        }

        if (currentResourceNode != null)
        {
            currentResourceNode.ShowHealthBar(false);
            currentResourceNode = null;
        }

        currentTarget = null;
    }

    void HandleInput()
    {
        // 1. Detect mouse release always
        if (Input.GetMouseButtonUp(0))
        {
            if (animator != null) animator.SetBool("isMining", false);
        }

        // 2. Detect click for Attack/Mining
        if (Input.GetMouseButtonDown(0))
        {
            // If we have a target and it's interactable (Layer 7, 8, 10)
            if (currentTarget != null && (currentTarget.layer == 7 || currentTarget.layer == 8 || currentTarget.layer == 10))
            {
                if (currentResourceNode != null)
                {
                    PlayerStats stats = GetComponent<PlayerStats>();
                    if (stats != null && !stats.isExhausted)
                    {
                        stats.SpendStamina(miningStaminaCostPerClick);
                        currentResourceNode.TakeDamage(miningDamagePerClick);
                        if (animator != null) animator.SetBool("isMining", true);
                        
                        if (AudioManager.Instance != null)
                        {
                            if (currentResourceNode.resourceType == ResourceType.Wood || currentResourceNode.resourceType == ResourceType.BeeTroot)
                                AudioManager.Instance.PlayPlayerCutDown();
                            else
                                AudioManager.Instance.PlayPlayerMining();
                        }
                        
                        Debug.Log($"Mining {currentTarget.name}: HP {currentResourceNode.currentHealth:F1}");
                    }
                    else if (stats != null && stats.isExhausted)
                    {
                        if (animator != null) animator.SetBool("isMining", false);
                    }
                }
            }
            else // Generic Attack if no target or target is not a resource
            {
                PlayerStats stats = GetComponent<PlayerStats>();
                if (stats != null && !stats.isExhausted)
                {
                    stats.SpendStamina(attackStaminaCost);
                    if (animator != null)
                    {
                        animator.SetTrigger("isAttacking");
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerAttack();
                    }
                    
                    PerformAttack(stats.currentDamage);
                }
            }
        } // Closing brace for if (Input.GetMouseButtonDown(0))

        if (currentTarget == null) return;

        // 7. Xử lý Phím E (Building - Layer 9)
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentTarget.layer == 9)
            {
                // Kiểm tra xem có phải House không (có script HouseInteract)
                HouseInteract houseInteract = currentTarget.GetComponent<HouseInteract>();
                if (houseInteract == null)
                    houseInteract = currentTarget.GetComponentInParent<HouseInteract>();

                if (houseInteract != null && HouseCraftPanel.Instance != null)
                {
                    if (HouseCraftPanel.Instance.IsPanelActive())
                        HouseCraftPanel.Instance.HidePanel();
                    else
                        HouseCraftPanel.Instance.ShowPanel();
                }
                else
                {
                    // Kiểm tra xem có phải Furnace không (có script FurnaceInteract)
                    FurnaceInteract furnaceInteract = currentTarget.GetComponent<FurnaceInteract>();
                    if (furnaceInteract == null)
                        furnaceInteract = currentTarget.GetComponentInParent<FurnaceInteract>();

                    if (furnaceInteract != null && FurnaceCraftPanel.Instance != null)
                    {
                        if (FurnaceCraftPanel.Instance.IsPanelActive())
                            FurnaceCraftPanel.Instance.HidePanel();
                        else
                            FurnaceCraftPanel.Instance.ShowPanel();
                    }
                    else
                    {
                        // Kiểm tra xem có phải GoldForge không (có script GoldForgeInteract)
                        GoldForgeInteract goldForgeInteract = currentTarget.GetComponent<GoldForgeInteract>();
                        if (goldForgeInteract == null)
                            goldForgeInteract = currentTarget.GetComponentInParent<GoldForgeInteract>();

                        if (goldForgeInteract != null && GoldForgeCraftPanel.Instance != null)
                        {
                            if (GoldForgeCraftPanel.Instance.IsPanelActive())
                                GoldForgeCraftPanel.Instance.HidePanel();
                            else
                                GoldForgeCraftPanel.Instance.ShowPanel();
                        }
                        else
                        {
                            Debug.Log("Opening Building UI: " + currentTarget.name);
                        }
                    }
                }
            }
        }
    }

    void PerformAttack(float damage)
    {
        // Xác định vị trí tâm của vòng tròn tấn công (phía trước người chơi)
        Vector2 attackPos = (Vector2)transform.position;
        
        // Nếu dùng SpriteRenderer để flip, ta có thể check flipX
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            attackPos.x += sr.flipX ? -attackOffset : attackOffset;
        }

        // Tìm tất cả các đối tượng trong vùng tấn công
        Collider2D[] results = Physics2D.OverlapCircleAll(attackPos, attackRadius, enemyLayers);

        foreach (var res in results)
        {
            EnemyBase enemy = res.GetComponent<EnemyBase>();
            if (enemy == null) enemy = res.GetComponentInParent<EnemyBase>();

            if (enemy != null)
            {
                enemy.TakeDamage((int)damage);
                Debug.Log($"Hit enemy: {res.gameObject.name}, Damage: {damage}");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ vùng tấn công trong Editor để dễ debug
        Vector2 attackPos = (Vector2)transform.position;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            attackPos.x += sr.flipX ? -attackOffset : attackOffset;
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos, attackRadius);
    }
}
