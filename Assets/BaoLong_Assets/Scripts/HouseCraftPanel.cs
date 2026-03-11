using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// UI panel gắn vào Canvas, hiển thị khi player tương tác với House.
/// Cho phép đổi Wood -> Plank theo tỉ lệ cài đặt sẵn.
/// </summary>
public class HouseCraftPanel : MonoBehaviour
{
    public static HouseCraftPanel Instance { get; private set; }

    [Header("Panel")]
    public GameObject panel;

    [Header("Wood -> Plank Craft")]
    [Tooltip("Số Wood cần để đổi 1 lần")]
    public int woodCostPerCraft = 3;
    [Tooltip("Số Plank nhận được mỗi lần")]
    public int plankPerCraft = 1;

    [Header("UI References")]
    public TextMeshProUGUI woodOwnedText;       // Wood bạn đang có
    public TextMeshProUGUI woodCostText;        // Số wood mỗi lần đổi
    public TextMeshProUGUI plankOutputText;     // Số plank nhận được
    public Button craftButton;                  // Nút Craft (đổi)
    public Button closeButton;                  // Nút đóng

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Ẩn panel ngay khi Awake, trước cả Start, tránh flash
        if (panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        if (craftButton != null)
            craftButton.onClick.AddListener(OnCraftClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(HidePanel);
    }

    public bool IsPanelActive()
    {
        return panel != null && panel.activeSelf;
    }

    public void ShowPanel()
    {
        RefreshUI();
        if (panel != null) panel.SetActive(true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHouse();
    }

    public void HidePanel()
    {
        if (panel != null) panel.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.StopBuildingLoop();
    }

    private void RefreshUI()
    {
        int woodOwned = InventoryManager.Instance != null
            ? InventoryManager.Instance.GetResourceAmount("Wood")
            : 0;

        bool canCraft = woodOwned >= woodCostPerCraft;

        if (woodOwnedText != null)
        {
            woodOwnedText.text  = woodOwned.ToString();
            woodOwnedText.color = canCraft ? Color.white : Color.red;
        }

        if (woodCostText != null)
            woodCostText.text = woodCostPerCraft.ToString();

        if (plankOutputText != null)
            plankOutputText.text = plankPerCraft.ToString();

        if (craftButton != null)
            craftButton.interactable = canCraft;
    }

    private void OnCraftClicked()
    {
        if (InventoryManager.Instance == null) return;

        int woodOwned = InventoryManager.Instance.GetResourceAmount("Wood");

        if (woodOwned >= woodCostPerCraft)
        {
            InventoryManager.Instance.RemoveResource("Wood", woodCostPerCraft);
            InventoryManager.Instance.AddResource("Plank", plankPerCraft);
            Debug.Log($"Crafted {plankPerCraft} Plank from {woodCostPerCraft} Wood.");
            RefreshUI(); // cập nhật lại số vàng sau khi craft
        }
        else
        {
            Debug.Log("Không đủ Wood để craft.");
        }
    }
}
