using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float interactionRange = 3f;
    public LayerMask targetLayers; // Layers 7, 8, 9

    [Header("References")]
    public PlayerHUD playerHUD;
    public Transform playerTransform;

    private GameObject currentTarget;
    private GameObject currentGroundTracker;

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
            float distance = Vector3.Distance(playerTransform.position, hit.point);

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

        // 3. Kích hoạt GroundTracker
        Transform tracker = obj.transform.Find("GroundTracker");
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

        currentTarget = null;
    }

    void HandleInput()
    {
        if (currentTarget == null) return;

        // 5. Xử lý Click chuột (Resource - Layer 7, 8)
        if (Input.GetMouseButtonDown(0))
        {
            if (currentTarget.layer == 7 || currentTarget.layer == 8)
            {
                PlayerStats stats = GetComponent<PlayerStats>();
                if (stats != null && !stats.isExhausted)
                {
                    stats.SpendStamina(5f); // Tiêu tốn 5 stamina mỗi lần chặt/đào
                    Debug.Log("Harvesting Resource: " + currentTarget.name + " (Stamina -5)");
                }
            }
        }

        // 6. Xử lý Phím E (Building - Layer 9)
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentTarget.layer == 9)
            {
                Debug.Log("Opening Building UI: " + currentTarget.name);
            }
        }
    }
}
