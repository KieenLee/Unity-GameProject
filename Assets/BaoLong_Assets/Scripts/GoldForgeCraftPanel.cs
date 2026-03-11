using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// UI panel for Gold Forge: e.g. 2 Ore + 1 Coal -> 1 Gold.
/// Similar to FurnaceCraftPanel but conditions are customizable.
/// </summary>
public class GoldForgeCraftPanel : MonoBehaviour
{
    public static GoldForgeCraftPanel Instance { get; private set; }

    [Header("Panel")]
    public GameObject panel;

    [Header("Crafting Requirements")]
    [Tooltip("Tên tài nguyên 1 (ví dụ: 'Ore ' hoặc 'Stone')")]
    public string input1Name = "Ore ";
    public int input1Cost = 2;
    
    [Tooltip("Tên tài nguyên 2 (ví dụ: 'Coal')")]
    public string input2Name = "Coal";
    public int input2Cost = 1;

    [Header("Crafting Output")]
    [Tooltip("Tên tài nguyên nhận được (ví dụ: 'Gold')")]
    public string outputName = "Gold";
    public int outputAmount = 1;

    [Header("UI References")]
    public TextMeshProUGUI input1OwnedText;
    public TextMeshProUGUI input2OwnedText;
    public TextMeshProUGUI input1CostText;
    public TextMeshProUGUI input2CostText;
    public TextMeshProUGUI outputAmountText;
    public Button craftButton;
    public Button closeButton;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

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
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGoldForge();
    }

    public void HidePanel()
    {
        if (panel != null) panel.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.StopBuildingLoop();
    }

    private void RefreshUI()
    {
        if (InventoryManager.Instance == null) return;

        int input1Owned = InventoryManager.Instance.GetResourceAmount(input1Name);
        int input2Owned = InventoryManager.Instance.GetResourceAmount(input2Name);

        bool canCraft = input1Owned >= input1Cost && input2Owned >= input2Cost;

        if (input1OwnedText != null)
        {
            input1OwnedText.text = input1Owned.ToString();
            input1OwnedText.color = input1Owned >= input1Cost ? Color.white : Color.red;
        }

        if (input2OwnedText != null)
        {
            input2OwnedText.text = input2Owned.ToString();
            input2OwnedText.color = input2Owned >= input2Cost ? Color.white : Color.red;
        }

        if (input1CostText != null) input1CostText.text = input1Cost.ToString();
        if (input2CostText != null) input2CostText.text = input2Cost.ToString();
        if (outputAmountText != null) outputAmountText.text = outputAmount.ToString();

        if (craftButton != null)
            craftButton.interactable = canCraft;
    }

    private void OnCraftClicked()
    {
        if (InventoryManager.Instance == null) return;

        int input1Owned = InventoryManager.Instance.GetResourceAmount(input1Name);
        int input2Owned = InventoryManager.Instance.GetResourceAmount(input2Name);

        if (input1Owned >= input1Cost && input2Owned >= input2Cost)
        {
            InventoryManager.Instance.RemoveResource(input1Name, input1Cost);
            InventoryManager.Instance.RemoveResource(input2Name, input2Cost);
            InventoryManager.Instance.AddResource(outputName, outputAmount);
            Debug.Log($"Crafted {outputAmount} {outputName} from {input1Cost} {input1Name} and {input2Cost} {input2Name}.");
            RefreshUI();
        }
    }
}
