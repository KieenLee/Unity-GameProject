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

    private GameObject currentTarget;
    private GameObject currentGroundTracker;
    private ResourceNode currentResourceNode;

    void Start()
    {
        if (playerTransform == null) playerTransform = transform;
        if (playerHUD == null) playerHUD = GetComponent<PlayerHUD>();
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

        // 5. Kiểm tra ResourceNode (Layer 7, 8)
        if (obj.layer == 7 || obj.layer == 8)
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
        if (currentTarget == null) return;

        // 6. Xử lý Click chuột (Resource - Layer 7, 8) - Chế độ nhấn từng lần
        if (Input.GetMouseButtonDown(0))
        {
            if (currentTarget.layer == 7 || currentTarget.layer == 8)
            {
                if (currentResourceNode == null) return;

                PlayerStats stats = GetComponent<PlayerStats>();
                if (stats != null && !stats.isExhausted)
                {
                    // Tiêu tốn stamina mỗi lần click
                    stats.SpendStamina(miningStaminaCostPerClick);

                    // Gây sát thương mỗi lần click
                    currentResourceNode.TakeDamage(miningDamagePerClick);

                    Debug.Log($"Mining {currentTarget.name}: HP {currentResourceNode.currentHealth:F1}, Stamina {stats.currentStamina:F1}");
                }
                else if (stats != null && stats.isExhausted)
                {
                    Debug.Log("Cannot mine: Player is exhausted!");
                }
            }
        }

        // 7. Xử lý Phím E (Building - Layer 9)
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentTarget.layer == 9)
            {
                Debug.Log("Opening Building UI: " + currentTarget.name);
            }
        }
    }
}
