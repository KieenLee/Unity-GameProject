using UnityEngine;
using System.Collections.Generic;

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

    // --- Hàng đợi khai thác ---
    public List<ResourceNode> miningQueue = new List<ResourceNode>();

    void Start()
    {
        if (playerTransform == null) playerTransform = transform;
        if (playerHUD == null) playerHUD = GetComponent<PlayerHUD>();
        animator = GetComponent<Animator>();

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
        HandleQueueAndMovement();
        HandleAutoMining(); // Logic lặp lại việc đập cây/đá tự động
    }

    void HandleQueueAndMovement()
    {
        // 1. Kiểm tra nếu player hủy (bằng phím di chuyển tay WASD)
        float moveInputMag = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).magnitude;
        if (moveInputMag > 0)
        {
            CancelMiningQueue();
            return;
        }

        // 2. Nếu đang đi tới Node đích (trong hàng đợi)
        if (currentResourceNode != null && playerController != null && playerController.isAutoMoving && !isAutoMining)
        {
            float dist = Vector2.Distance(playerTransform.position, currentResourceNode.transform.position);
            // Vào tầm tương tác -> Dừng chạy và bắt đầu cuốc
            if (dist <= interactionRange)
            {
                playerController.CancelAutoMove();
                isAutoMining = true;
                autoMineTimer = 0f;
                MineResource(currentResourceNode);
            }
        }
    }

    void HandleAutoMining()
    {
        if (isAutoMining && currentResourceNode != null)
        {
            autoMineTimer += Time.deltaTime;
            // Thực hiện chu kỳ khai thác từng nhát
            if (autoMineTimer >= autoMineInterval)
            {
                autoMineTimer = 0f;
                // Nếu tài nguyên còn sống thì đập
                if (currentResourceNode.currentHealth > 0)
                {
                    MineResource(currentResourceNode);
                }
                
                // Nếu đập xong nhát đó mà tài nguyên vỡ:
                if (currentResourceNode.currentHealth <= 0)
                {
                    FinishCurrentResource();
                }
            }
        }
        else if (isAutoMining && currentResourceNode == null)
        {
            // Bị vỡ do nguyên nhân khác (ví dụ quái đánh, lỗi logic...)
            FinishCurrentResource();
        }
    }

    void FinishCurrentResource()
    {
        ClearCurrentTarget();
        isAutoMining = false;
        if (animator != null) animator.SetBool("isMining", false);
        
        // Cục cũ xong rồi, duyệt cục tiếp theo
        ProcessNextInQueue();
    }

    void ProcessNextInQueue()
    {
        // Dọn dẹp các mục rác (đã hỏng trước khi tới lượt)
        miningQueue.RemoveAll(n => n == null || n.currentHealth <= 0);

        if (miningQueue.Count > 0)
        {
            // Lấy khối tiếp theo
            currentResourceNode = miningQueue[0];
            miningQueue.RemoveAt(0);

            SetNewTarget(currentResourceNode.gameObject);
            
            // Ra lệnh chạy tới
            if (playerController != null)
            {
                playerController.MoveToDestination(currentResourceNode.transform.position);
            }
        }
        else
        {
            currentResourceNode = null;
        }
    }

    void CancelMiningQueue()
    {
        miningQueue.Clear();
        isAutoMining = false;
        if (animator != null) animator.SetBool("isMining", false);
    }

    void OnReachedAutoMoveDestination()
    {
        // Khi chạy tới nơi (chỉ áp dụng nếu click vô tình vào đất trống mà không thuộc hàng đợi)
        if (currentResourceNode == null && !isAutoMining)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(playerTransform.position, interactionRange, targetLayers);
            foreach (var hit in hits)
            {
                if (hit.gameObject.layer == 7 || hit.gameObject.layer == 8 || hit.gameObject.layer == 10)
                {
                    ResourceNode node = hit.GetComponentInParent<ResourceNode>();
                    if (node != null && node.currentHealth > 0)
                    {
                        ClearCurrentTarget();
                        SetNewTarget(hit.gameObject);
                        currentResourceNode = node;
                        isAutoMining = true;
                        autoMineTimer = 0f;
                        MineResource(node);
                        return; 
                    }
                }
            }
        }
    }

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
            CancelMiningQueue();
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

        // Không hiển thị target mặt đất nếu không trỏ chuột (TRỪ phi đang theo đuổi cục Node đó)
        if (!isAutoMining && currentResourceNode == null) ClearCurrentTarget();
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
            ResourceNode visualNode = obj.GetComponentInParent<ResourceNode>();
            if (visualNode != null) visualNode.ShowHealthBar(true);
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
        if (currentTarget != null)
        {
            ResourceNode visualNode = currentTarget.GetComponentInParent<ResourceNode>();
            if (visualNode != null) visualNode.ShowHealthBar(false);
        }
        currentTarget = null;
    }

    void HandleInput()
    {
        // Khi nhả chuột trái
        if (Input.GetMouseButtonUp(0) && !isAutoMining)
        {
            if (animator != null) animator.SetBool("isMining", false);
        }

        // CLICK TRÁI: Dừng toàn bộ auto và thực hiện tay (Mine hoặc Attack)
        if (Input.GetMouseButtonDown(0))
        {
            CancelMiningQueue();
            currentResourceNode = null;
            if (playerController != null) playerController.CancelAutoMove();
            
            if (currentTarget != null && (currentTarget.layer == 7 || currentTarget.layer == 8 || currentTarget.layer == 10))
            {
                ResourceNode node = currentTarget.GetComponentInParent<ResourceNode>();
                if (node != null) MineResource(node);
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

        // CLICK PHẢI: Thêm vào hàng đợi (Resource) hoặc Di chuyển (Ground)
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, targetLayers);
            
            bool hitResource = false;
            if (hit.collider != null && (hit.collider.gameObject.layer == 7 || hit.collider.gameObject.layer == 8 || hit.collider.gameObject.layer == 10))
            {
                ResourceNode node = hit.collider.GetComponentInParent<ResourceNode>();
                if (node != null && node.currentHealth > 0)
                {
                    hitResource = true;
                    // Chống spam trỏ đúng cục đang cuốc / đang có trong queue
                    if (!miningQueue.Contains(node) && currentResourceNode != node)
                    {
                        miningQueue.Add(node);
                        Debug.Log("Added to queue: " + node.gameObject.name + ". Total queued: " + miningQueue.Count);
                    }
                    
                    // Nếu đang rảnh rỗi (không cuốc, không chạy theo cục nào) thì bắt tay làm liền
                    if (currentResourceNode == null && !isAutoMining && (playerController == null || !playerController.isAutoMoving))
                    {
                        ProcessNextInQueue();
                    }
                }
            }

            if (!hitResource)
            {
                // Click ra đất trống: Dừng đào hàng đợi, chạy tới đó
                CancelMiningQueue();
                currentResourceNode = null; 
                ClearCurrentTarget();

                if (playerController != null)
                {
                    Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    playerController.MoveToDestination(mouseWorldPos);
                }
            }
        }

        if (currentTarget == null) return;

        // Phím E tương tác nhà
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

