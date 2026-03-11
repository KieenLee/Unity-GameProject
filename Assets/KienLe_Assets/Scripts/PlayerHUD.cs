using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerHUD : MonoBehaviour
{
    [Header("Stats Reference")]
    public PlayerStats playerStats;

    [Header("UI Elements")]
    public Slider healthSlider;
    public Slider staminaSlider;
    public GameObject interactionPrompt; // "Nhấn E để sử dụng"

    [Header("Inventory UI Settings")]
    public GameObject inventoryPanel; // The full inventory UI
    public GameObject slotPrefab;     // Prefab for a single item slot
    public Transform slotContainer;   // Parenting object (e.g., with GridLayoutGroup)
    public Text resourceText;        // Fallback or legacy text

    private List<InventorySlot> spawnedSlots = new List<InventorySlot>();

    void Awake()
    {
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
    }

    void Start()
    {
        if (playerStats == null)
        {
            playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        }

        // Register inventory event here (after all Awake() calls have run)
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.onInventoryChanged += UpdateInventoryUI;
            Debug.Log("[PlayerHUD] Subscribed to InventoryManager.onInventoryChanged");
        }
        else
        {
            Debug.LogError("[PlayerHUD] InventoryManager.Instance is NULL in Start! Make sure InventoryManager exists in the scene.");
        }
    }

    void Update()
    {
        if (playerStats != null)
        {
            UpdateBars();
        }

        HandleInventoryToggle();
    }

    void HandleInventoryToggle()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (inventoryPanel != null)
            {
                bool isOpen = !inventoryPanel.activeSelf;
                inventoryPanel.SetActive(isOpen);
                
                if (isOpen) UpdateInventoryUI();
                
                Debug.Log($"Inventory toggled: {isOpen}");
            }
        }
    }

    private void OnEnable()
    {
        // Intentionally empty: registration happens in Start() after all Awake() calls complete.
        // This avoids a race condition where InventoryManager.Instance is not yet set.
    }

    private void OnDisable()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.onInventoryChanged -= UpdateInventoryUI;
        }
    }

    public void UpdateInventoryUI()
    {
        if (InventoryManager.Instance == null) return;

        // Legacy text update
        if (resourceText != null)
        {
            string content = "--- INVENTORY ---\n";
            foreach (var pair in InventoryManager.Instance.GetAllResources())
            {
                content += $"{pair.Key}: {pair.Value}\n";
            }
            resourceText.text = content;
        }

        // Task 5: Graphical UI Update
        if (slotPrefab == null)
        {
            Debug.LogError("[PlayerHUD] slotPrefab is NULL! Please assign SlotItem prefab in Inspector.");
            return;
        }
        if (slotContainer == null)
        {
            Debug.LogError("[PlayerHUD] slotContainer is NULL! Please assign the Grid/Container Transform in Inspector.");
            return;
        }

        // Xóa sạch tất cả các ô cũ (bao gồm cả ô mẫu nếu còn sót lại)
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }
        spawnedSlots.Clear();

        foreach (var pair in InventoryManager.Instance.GetAllResources())
        {
            // Set `worldPositionStays` to false so it correctly matches the parent's RectTransform scale and rotation
            GameObject slotObj = Instantiate(slotPrefab, slotContainer, false);
            
            // Ensure local position Z is zeroed out to prevent Z-fighting or clipping in canvas
            slotObj.transform.localPosition = new Vector3(slotObj.transform.localPosition.x, slotObj.transform.localPosition.y, 0f);
            slotObj.transform.localScale = slotPrefab.transform.localScale; // Giữ nguyên scale của prefab thay vì force 1.0

            InventorySlot slot = slotObj.GetComponent<InventorySlot>();
            if (slot != null)
            {
                Sprite icon = InventoryManager.Instance.GetItemIcon(pair.Key);
                slot.SetItem(pair.Key, icon, pair.Value);
                spawnedSlots.Add(slot);
            }
        }
        
        Debug.Log("Graphical Inventory Updated");
    }

    void UpdateBars()
    {
        if (healthSlider != null)
        {
            healthSlider.value = playerStats.currentHP / playerStats.maxHP;
        }

        if (staminaSlider != null)
        {
            staminaSlider.value = playerStats.currentStamina / playerStats.maxStamina;
        }
    }
    public void ToggleInteractionPrompt(bool active)
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(active);
        }
    } 
}