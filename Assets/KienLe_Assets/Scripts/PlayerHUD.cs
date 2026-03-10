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
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.onInventoryChanged += UpdateInventoryUI;
        }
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
        if (slotPrefab == null || slotContainer == null) return;

        // Xóa sạch tất cả các ô cũ (bao gồm cả ô mẫu nếu còn sót lại)
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }
        spawnedSlots.Clear();

        foreach (var pair in InventoryManager.Instance.GetAllResources())
        {
            GameObject slotObj = Instantiate(slotPrefab, slotContainer);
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