using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Gắn vào mỗi Card upgrade trong panel
public class UpgradeCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text bonusText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Image[] levelStars; // 3 ảnh ngôi sao, active = đã unlock

    private UpgradeType upgradeType;
    private UpgradeUI parentUI;

    public void Setup(UpgradeType type, UpgradeUI parent)
    {
        // Auto-setup children if null
        if (titleText == null) titleText = transform.Find("TitleText")?.GetComponent<TMP_Text>() ?? transform.Find("Title")?.GetComponent<TMP_Text>();
        if (bonusText == null) bonusText = transform.Find("BonusText")?.GetComponent<TMP_Text>() ?? transform.Find("Bonus")?.GetComponent<TMP_Text>();
        if (levelText == null) levelText = transform.Find("LevelText")?.GetComponent<TMP_Text>() ?? transform.Find("Level")?.GetComponent<TMP_Text>();
        if (costText == null) costText = transform.Find("CostText")?.GetComponent<TMP_Text>() ?? transform.Find("Cost")?.GetComponent<TMP_Text>();
        if (upgradeButton == null) upgradeButton = transform.Find("UpgradeBtnChild")?.GetComponent<Button>() ?? GetComponentInChildren<Button>();
        if (levelStars == null || levelStars.Length == 0) levelStars = transform.Find("Stars")?.GetComponentsInChildren<Image>(true) ?? GetComponentsInChildren<Image>(true);

        upgradeType = type;
        parentUI = parent;
        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }
        Refresh();
    }

    public void Refresh()
    {
        if (UpgradeManager.Instance == null) return;

        int level = UpgradeManager.Instance.GetLevel(upgradeType);
        int cost  = UpgradeManager.Instance.GetCost(upgradeType);
        bool isMax = level >= UpgradeManager.MAX_LEVEL;

        if (titleText != null) titleText.text = UpgradeManager.Instance.GetUpgradeName(upgradeType);
        if (bonusText != null) bonusText.text = UpgradeManager.Instance.GetBonusDescription(upgradeType);
        if (levelText != null) levelText.text = $"Lv {level}/{UpgradeManager.MAX_LEVEL}";

        int gold = InventoryManager.Instance != null
            ? InventoryManager.Instance.GetResourceAmount("Gold") : 0;

        if (costText != null)
        {
            if (isMax)
            {
                costText.text = "MAX";
                if (upgradeButton != null) upgradeButton.interactable = false;
            }
            else
            {
                costText.text = $"{cost} Gold";
                if (upgradeButton != null) upgradeButton.interactable = gold >= cost;
            }
        }
        else if (upgradeButton != null)
        {
            upgradeButton.interactable = !isMax && gold >= cost;
        }

        // Update star icons
        if (levelStars != null)
        {
            for (int i = 0; i < levelStars.Length; i++)
            {
                if (levelStars[i] != null)
                    levelStars[i].color = i < level ? Color.yellow : new Color(0.3f, 0.3f, 0.3f, 1f);
            }
        }
    }

    void OnUpgradeClicked()
    {
        if (UpgradeManager.Instance == null) return;
        bool success = UpgradeManager.Instance.TryUpgrade(upgradeType);
        if (success && AudioManager.Instance != null)
            AudioManager.Instance.PlayClickSound();
    }
}
