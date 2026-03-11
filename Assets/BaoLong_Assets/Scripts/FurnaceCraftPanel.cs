using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// UI panel for Smelting: 1 Stone + 2 Wood -> 1 Coal.
/// Similar to HouseCraftPanel.
/// </summary>
public class FurnaceCraftPanel : MonoBehaviour
{
    public static FurnaceCraftPanel Instance { get; private set; }

    [Header("Panel")]
    public GameObject panel;

    [Header("Smelting Requirements")]
    public int stoneCost = 1;
    public int woodCost = 2;
    public int coalOutput = 1;

    [Header("UI References")]
    public TextMeshProUGUI stoneOwnedText;
    public TextMeshProUGUI woodOwnedText;
    public TextMeshProUGUI stoneCostText;
    public TextMeshProUGUI woodCostText;
    public TextMeshProUGUI coalOutputText;
    public Button smeltButton;
    public Button closeButton;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        if (smeltButton != null)
            smeltButton.onClick.AddListener(OnSmeltClicked);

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
        if (AudioManager.Instance != null) AudioManager.Instance.PlayFurnance();
    }

    public void HidePanel()
    {
        if (panel != null) panel.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.StopBuildingLoop();
    }

    private void RefreshUI()
    {
        if (InventoryManager.Instance == null) return;

        int stoneOwned = InventoryManager.Instance.GetResourceAmount("Stone");
        int woodOwned = InventoryManager.Instance.GetResourceAmount("Wood");

        bool canSmelt = stoneOwned >= stoneCost && woodOwned >= woodCost;

        if (stoneOwnedText != null)
        {
            stoneOwnedText.text = stoneOwned.ToString();
            stoneOwnedText.color = stoneOwned >= stoneCost ? Color.white : Color.red;
        }

        if (woodOwnedText != null)
        {
            woodOwnedText.text = woodOwned.ToString();
            woodOwnedText.color = woodOwned >= woodCost ? Color.white : Color.red;
        }

        if (stoneCostText != null) stoneCostText.text = stoneCost.ToString();
        if (woodCostText != null) woodCostText.text = woodCost.ToString();
        if (coalOutputText != null) coalOutputText.text = coalOutput.ToString();

        if (smeltButton != null)
            smeltButton.interactable = canSmelt;
    }

    private void OnSmeltClicked()
    {
        if (InventoryManager.Instance == null) return;

        int stoneOwned = InventoryManager.Instance.GetResourceAmount("Stone");
        int woodOwned = InventoryManager.Instance.GetResourceAmount("Wood");

        if (stoneOwned >= stoneCost && woodOwned >= woodCost)
        {
            InventoryManager.Instance.RemoveResource("Stone", stoneCost);
            InventoryManager.Instance.RemoveResource("Wood", woodCost);
            InventoryManager.Instance.AddResource("Coal", coalOutput);
            Debug.Log($"Smelted {coalOutput} Coal from {stoneCost} Stone and {woodCost} Wood.");
            RefreshUI();
        }
    }
}
