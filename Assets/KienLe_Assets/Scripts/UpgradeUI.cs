using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button openButton;

    [Header("Upgrade Cards — theo thứ tự: Speed, HP, Damage, Energy")]
    [SerializeField] private UpgradeCardUI[] upgradeCards;

    [Header("Gold Display")]
    [SerializeField] private TMP_Text goldAmountText;

    private bool isPanelOpen = false;

    void Awake()
    {
        // Auto-setup: check children first if on Root, otherwise self
        if (upgradePanel == null) upgradePanel = transform.Find("UpgradePanel")?.gameObject ?? gameObject;
        if (goldAmountText == null) goldAmountText = upgradePanel.transform.Find("GoldDisplay")?.GetComponent<TMP_Text>();
        if (openButton == null) openButton = transform.Find("UpgradeBtn")?.GetComponent<Button>() ?? transform.parent?.Find("UpgradeBtn")?.GetComponent<Button>();
        if (upgradeCards == null || upgradeCards.Length == 0) upgradeCards = upgradePanel.GetComponentsInChildren<UpgradeCardUI>(true);
    }

    void Start()
    {
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (openButton != null) openButton.onClick.AddListener(TogglePanel);

        // Setup từng card
        UpgradeType[] types = { UpgradeType.MoveSpeed, UpgradeType.MaxHP, UpgradeType.Damage, UpgradeType.MaxEnergy };
        for (int i = 0; i < upgradeCards.Length && i < types.Length; i++)
            upgradeCards[i].Setup(types[i], this);

        // Subscribe for gold changes
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.onInventoryChanged += RefreshGold;

        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.onUpgradeChanged += RefreshAllCards;
    }

    void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.onInventoryChanged -= RefreshGold;
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.onUpgradeChanged -= RefreshAllCards;
    }

    public void TogglePanel()
    {
        isPanelOpen = !isPanelOpen;
        upgradePanel.SetActive(isPanelOpen);
        if (isPanelOpen) { RefreshGold(); RefreshAllCards(); }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
    }

    public void RefreshGold()
    {
        if (goldAmountText != null && InventoryManager.Instance != null)
            goldAmountText.text = $"🪙 {InventoryManager.Instance.GetResourceAmount("Gold")} Gold";
    }

    public void RefreshAllCards()
    {
        foreach (var card in upgradeCards) card.Refresh();
        RefreshGold();
    }
}
