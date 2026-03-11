using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Gắn lên mỗi nút Building trong Build Menu.
/// - Hover: hiện tooltip chi phí với màu đỏ/trắng theo tài nguyên hiện có.
/// - Click: gọi BuildSystem.SelectBuilding() với cost từ Inspector của chính nút này.
///   KHÔNG cần thêm OnClick trong Inspector nữa — script tự hook trong Start().
/// </summary>
public class BuildButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Tooltip Panel")]
    public GameObject panel;

    public GameObject woodRow;
    public GameObject stoneRow;
    public GameObject plankRow;
    public GameObject coalRow;

    public TextMeshProUGUI woodText;
    public TextMeshProUGUI stoneText;
    public TextMeshProUGUI plankText;
    public TextMeshProUGUI coalText;

    [Header("Build System")]
    [Tooltip("Kéo GameObject 'GameManager' từ Hierarchy vào đây")]
    public BuildSystem buildSystem;
    [Tooltip("Kéo prefab tương ứng với nút này (House/Furnace/Turret/GoldForge)")]
    public GameObject buildingPrefab;

    [Header("Cost (đặt theo từng building)")]
    public int woodCost;
    public int stoneCost;
    public int plankCost;
    public int coalCost;

    RectTransform panelRect;
    Button myButton;

    void Start()
    {
        // --- Ẩn tooltip ---
        if (panel != null)
        {
            panelRect = panel.GetComponent<RectTransform>();
            panel.SetActive(false);
            panelRect.localScale = Vector3.one;
        }

        // --- Tự hook onClick — KHÔNG cần thêm trong Inspector ---
        myButton = GetComponent<Button>();
        if (myButton != null)
        {
            // Xóa listeners cũ để tránh gọi SelectHouse/SelectFurnace... 2 lần
            myButton.onClick.RemoveAllListeners();
            myButton.onClick.AddListener(OnBuildButtonClicked);
        }
        else
        {
            Debug.LogWarning($"[BuildButtonUI] Không tìm thấy Button component trên {gameObject.name}!");
        }
    }

    // ─── Hover vào: hiện tooltip ───────────────────────────────────────────────
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (panel == null) return;
        panel.SetActive(true);
        PositionPanel();
        UpdateCostUI();
    }

    // ─── Hover ra: ẩn tooltip ──────────────────────────────────────────────────
    public void OnPointerExit(PointerEventData eventData)
    {
        if (panel != null)
            panel.SetActive(false);
    }

    // ─── Click: truyền cost đúng vào BuildSystem ───────────────────────────────
    void OnBuildButtonClicked()
    {
        if (buildSystem == null)
        {
            Debug.LogWarning($"[BuildButtonUI] 'Build System' chưa gán trên {gameObject.name}! Kéo GameManager vào.");
            return;
        }
        if (buildingPrefab == null)
        {
            Debug.LogWarning($"[BuildButtonUI] 'Building Prefab' chưa gán trên {gameObject.name}!");
            return;
        }
        if (panel != null) panel.SetActive(false);
        buildSystem.SelectBuilding(buildingPrefab, woodCost, stoneCost, plankCost, coalCost);
    }

    // ─── Vị trí tooltip bên trái nút ──────────────────────────────────────────
    void PositionPanel()
    {
        if (panelRect == null) return;

        RectTransform buttonRect = GetComponent<RectTransform>();
        if (buttonRect == null) return;

        RectTransform parentRect = panelRect.parent as RectTransform;
        if (parentRect != null)
        {
            Vector3 localButtonPos = parentRect.InverseTransformPoint(buttonRect.position);
            float xOffset = -(buttonRect.rect.width * buttonRect.pivot.x
                            + panelRect.rect.width * (1f - panelRect.pivot.x) + 15f);
            panelRect.localPosition = localButtonPos + new Vector3(xOffset, 0f, 0f);
        }
        else
        {
            panelRect.position = GetComponent<RectTransform>().position + new Vector3(-250f, 0f, 0f);
        }
    }

    // ─── Cập nhật text + màu tooltip ──────────────────────────────────────────
    void UpdateCostUI()
    {
        InventoryManager inv = InventoryManager.Instance;

        SetRow(woodRow,  woodText,  inv, "Wood",  woodCost);
        SetRow(stoneRow, stoneText, inv, "Stone", stoneCost);
        SetRow(plankRow, plankText, inv, "Plank", plankCost);
        SetRow(coalRow,  coalText,  inv, "Coal",  coalCost);
    }

    void SetRow(GameObject row, TextMeshProUGUI label, InventoryManager inv, string resourceName, int cost)
    {
        if (cost > 0)
        {
            if (row != null) row.SetActive(true);
            if (label != null)
            {
                int current = inv != null ? inv.GetResourceAmount(resourceName) : 0;
                label.text  = current + " / " + cost;
                label.color = current >= cost ? Color.white : Color.red;
            }
        }
        else
        {
            if (row != null) row.SetActive(false);
        }
    }
}