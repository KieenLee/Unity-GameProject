using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GateUnlockPanel : MonoBehaviour
{
    public static GateUnlockPanel Instance { get; private set; }

    [Header("UI References")]
    public GameObject panel;

    [Tooltip("Text hiện số vàng yêu cầu để mở cổng")]
    public TextMeshProUGUI requiredGoldText;

    [Tooltip("Icon vàng (Image) - tuỳ chọn")]
    public Image goldIcon;

    public Button unlockButton;
    public Button closeButton;

    private GateController currentGate;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // Ẩn panel ngay khi Awake, trước cả Start, tránh flash
        if (panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        if (unlockButton != null)
            unlockButton.onClick.AddListener(OnUnlockClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(HidePanel);
    }

    public bool IsPanelActive()
    {
        return panel != null && panel.activeSelf;
    }

    public void ShowPanel(GateController gate)
    {
        currentGate = gate;

        // Chỉ hiển thị số vàng yêu cầu của cổng này
        if (requiredGoldText != null)
            requiredGoldText.text = gate.requiredGold.ToString();

        if (panel != null)
            panel.SetActive(true);
    }

    public void HidePanel()
    {
        if (panel != null)
            panel.SetActive(false);
        currentGate = null;
    }

    private void OnUnlockClicked()
    {
        if (currentGate != null)
            currentGate.AttemptUnlock();
    }
}
