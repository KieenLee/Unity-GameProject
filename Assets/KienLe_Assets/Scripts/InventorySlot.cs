using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public Image iconImage;
    
    [Header("Dùng 1 trong 2 ô dưới đây")]
    public Text amountText;           // Cho UI Text (Legacy)
    public TMP_Text amountTextTMP;    // Cho TextMeshPro

    private string currentItemName;

    public void SetItem(string itemName, Sprite icon, int amount)
    {
        currentItemName = itemName;
        
        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
        }

        string count = amount.ToString();
        bool show = amount > 0;

        // Cập nhật cho loại nào được gán
        if (amountText != null)
        {
            amountText.text = count;
            amountText.enabled = show;
        }

        if (amountTextTMP != null)
        {
            amountTextTMP.text = count;
            amountTextTMP.enabled = show;
        }
    }

    public void OnSlotClicked()
    {
        if (!string.IsNullOrEmpty(currentItemName))
        {
            InventoryManager.Instance.UseItem(currentItemName);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnSlotClicked();
    }

    public void Clear()
    {
        currentItemName = null;
        if (iconImage != null) iconImage.enabled = false;
        if (amountText != null) amountText.enabled = false;
        if (amountTextTMP != null) amountTextTMP.enabled = false;
    }
}
