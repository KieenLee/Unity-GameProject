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
    public float autoMineInterval = 1f; // Tốc độ lặp lại đập tự động (theo giây)
    
    [Header("Attack Settings")]
    public float attackRadius = 1.0f;
    public float attackOffset = 0.5f;
    public float attackStaminaCost = 2.0f;
    public LayerMask enemyLayers;

    private GameObject currentTarget;
    private GameObject currentGroundTracker;
    private ResourceNode currentResourceNode;
    private Animator animator;

    private PlayerController playerController;
    private bool isAutoMining = false;
    private float autoMineTimer = 0f;

    void Start()
    {
        if (playerTransform == null) playerTransform = transform;
        if (playerHUD == null) playerHUD = GetComponent<PlayerHUD>();
        animator = GetComponent<Animator>();

        // Đăng kí sự kiện để nhận biết khi Auto-Move bằng chuột phải hoàn tất
        playerController = GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.onReachedDestination += OnReachedAutoMoveDestination;
        }
    }

    void OnDestroy()
    {
        if (playerController != null)
        {
            playerController.onReachedDestination -= OnReachedAutoMoveDestination;
        }
    }

    void Update()
    {
        HandleRaycast();
        HandleInput();
        HandleAutoMining(); // Logic lặp lại việc đập cây/đá tự động
    }

    void HandleAutoMining()
    {
        // Kiểm tra xem đang manual di chuyển hay không (WASD hoặc Chuột phải lần 2) => Hủy Auto Mining
        float moveInputMag = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude;
        if (moveInputMag > 0 || (playerController != null && playerController.isAutoMoving))
        {
            isAutoMining = false;
            if (animator != null) animator.SetBool("isMining", false);
            return;
        }

        // Đang ở trạng thái Tự động khai thác
        if (isAutoMining && currentResourceNode != null)
        {
            autoMineTimer += Time.deltaTime;
            // Thực hiện chu kỳ khai thác
            if (autoMineTimer >= autoMineInterval)
            {
                autoMineTimer = 0f;
                // Nếu tài nguyên còn Health thì đập tiếp
                if (currentResourceNode.currentHealth > 0)
                {
                    MineResource(currentResourceNode);
                }
                else
                {
                    // Tài nguyên đã nát, tắt tự động cuốc
                    isAutoMining = false;
                    if (animator != null) animator.SetBool("isMining", false);
                }
            }
        }
        else if (isAutoMining && currentResourceNode == null)
        {
            // Trượt mục tiêu (VD: tài nguyên đã xoá) -> Thoát tự khóa
            isAutoMining = false;
            if (animator != null) animator.SetBool("isMining", false);
        }
    }

    // Được gọi khi Player đi tới cuối vị trí chuột phải click
    void OnReachedAutoMoveDestination()
    {
        // Quét Raycast vòng tròn quanh Player phạm vi InteractionRange
        Collider2D[] hits = Physics2D.OverlapCircleAll(playerTransform.position, interactionRange, targetLayers);
        
        foreach (var hit in hits)
        {
            // Khoét trúng Tài nguyên (Cây, Đá, v.v...)
            if (hit.gameObject.layer == 7 || hit.gameObject.layer == 8 || hit.gameObject.layer == 10)
            {
                ResourceNode node = hit.GetComponentInParent<ResourceNode>();
                if (node != null && node.currentHealth > 0)
                {
                    // Chuyển Focus HUD/Targeting vào cục này
                    ClearCurrentTarget();
                    SetNewTarget(hit.gameObject);
                    
                    // Bật Cờ chạy Automation và đánh nhịp đầu tiên
                    isAutoMining = true;
                    autoMineTimer = 0f;
                    MineResource(node);
                    return; // Đã tìm thấy một mục tiêu để đập -> Lập tức thoát
                }
            }
        }
    }

    // Hàm chung tái sử dụng logic đập tài nguyên
    public void MineResource(ResourceNode node)
    {
        PlayerStats stats = GetComponent<PlayerStats>();
        if (stats != null && !stats.isExhausted)
        {
            stats.SpendStamina(miningStaminaCostPerClick);
            node.TakeDamage(miningDamagePerClick);
            
            if (animator != null) animator.SetBool("isMining", true);
            
            if (AudioManager.Instance != null)
            {
                if (node.resourceType == ResourceType.Wood || node.resourceType == ResourceType.BeeTroot)
                    AudioManager.Instance.PlayPlayerCutDown();
                else
                    AudioManager.Instance.PlayPlayerMining();
            }
        }
        else if (stats != null && stats.isExhausted)
        {
            isAutoMining = false;
            if (animator != null) animator.SetBool("isMining", false);
        }
    }

    void HandleRaycast()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, targetLayers);

        if (hit.collider != null)
        {
            float distance = Vector2.Distance(playerTransform.position, hit.point);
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

        // Xóa focus UI mục tiêu nếu trượt chuột ra khỏi phạm vi.
        // NHƯNG nếu nhân vật ĐANG auto đập đá, thì bỏ qua không xoá target hiển thị mặt đất
        if (!isAutoMining) ClearCurrentTarget();
    }

    void SetNewTarget(GameObject obj)
    {
        currentTarget = obj;
        
        Transform tracker = obj.transform.Find("GroundTracker");
        if (tracker == null) tracker = obj.transform.parent?.Find("GroundTracker"); 

        if (tracker != null)
        {
            currentGroundTracker = tracker.gameObject;
            currentGroundTracker.SetActive(true);
        }

        if (obj.layer == 9 && playerHUD != null) playerHUD.ToggleInteractionPrompt(true);

        if (obj.layer == 7 || obj.layer == 8 || obj.layer == 10)
        {
            currentResourceNode = obj.GetComponentInParent<ResourceNode>();
            if (currentResourceNode != null) currentResourceNode.ShowHealthBar(true);
        }
    }

    void ClearCurrentTarget()
    {
        if (currentGroundTracker != null)
        {
            currentGroundTracker.SetActive(false);
            currentGroundTracker = null;
        }
        if (playerHUD != null) playerHUD.ToggleInteractionPrompt(false);
        if (currentResourceNode != null)
        {
            currentResourceNode.ShowHealthBar(false);
            currentResourceNode = null;
        }
        currentTarget = null;
    }

    void HandleInput()
    {
        // Khi người chơi thả nút bấm chuột Cũ
        if (Input.GetMouseButtonUp(0) && !isAutoMining)
        {
            if (animator != null) animator.SetBool("isMining", false);
        }

        // Bấm Click trái chủ động (Manual Mining / Attack)
        if (Input.GetMouseButtonDown(0))
        {
            isAutoMining = false; // Ngắt auto-mining ngay lập tức
            
            if (currentTarget != null && (currentTarget.layer == 7 || currentTarget.layer == 8 || currentTarget.layer == 10))
            {
                if (currentResourceNode != null) MineResource(currentResourceNode);
            }
            else 
            {
                PlayerStats stats = GetComponent<PlayerStats>();
                if (stats != null && !stats.isExhausted)
                {
                    stats.SpendStamina(attackStaminaCost);
                    if (animator != null)
                    {
                        animator.SetTrigger("isAttacking");
                        AudioManager.Instance.PlayPlayerAttack();
                    }
                    PerformAttack(stats.currentDamage);
                }
            }
        }

        if (currentTarget == null) return;

        // Cơ chế toong tác phím E (Cho các Buildings - Lớp 9)
        if (Input.GetKeyDown(KeyCode.E) && currentTarget.layer == 9)
        {
            HouseInteract houseInteract = currentTarget.GetComponent<HouseInteract>();
            if (houseInteract == null) houseInteract = currentTarget.GetComponentInParent<HouseInteract>();

            if (houseInteract != null && HouseCraftPanel.Instance != null)
            {
                if (HouseCraftPanel.Instance.IsPanelActive()) HouseCraftPanel.Instance.HidePanel();
                else HouseCraftPanel.Instance.ShowPanel();
            }
            else
            {
                FurnaceInteract furnaceInteract = currentTarget.GetComponent<FurnaceInteract>();
                if (furnaceInteract == null) furnaceInteract = currentTarget.GetComponentInParent<FurnaceInteract>();

                if (furnaceInteract != null && FurnaceCraftPanel.Instance != null)
                {
                    if (FurnaceCraftPanel.Instance.IsPanelActive()) FurnaceCraftPanel.Instance.HidePanel();
                    else FurnaceCraftPanel.Instance.ShowPanel();
                }
                else
                {
                    GoldForgeInteract goldForgeInteract = currentTarget.GetComponent<GoldForgeInteract>();
                    if (goldForgeInteract == null) goldForgeInteract = currentTarget.GetComponentInParent<GoldForgeInteract>();

                    if (goldForgeInteract != null && GoldForgeCraftPanel.Instance != null)
                    {
                        if (GoldForgeCraftPanel.Instance.IsPanelActive()) GoldForgeCraftPanel.Instance.HidePanel();
                        else GoldForgeCraftPanel.Instance.ShowPanel();
                    }
                }
            }
        }
    }

    void PerformAttack(float damage)
    {
        Vector2 attackPos = (Vector2)transform.position;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) attackPos.x += sr.flipX ? -attackOffset : attackOffset;

        Collider2D[] results = Physics2D.OverlapCircleAll(attackPos, attackRadius, enemyLayers);
        foreach (var res in results)
        {
            EnemyBase enemy = res.GetComponent<EnemyBase>();
            if (enemy == null) enemy = res.GetComponentInParent<EnemyBase>();
            if (enemy != null) enemy.TakeDamage((int)damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector2 attackPos = (Vector2)transform.position;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) attackPos.x += sr.flipX ? -attackOffset : attackOffset;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPos, attackRadius);
    }
}
