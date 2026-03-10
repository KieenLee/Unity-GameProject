using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu bạn dùng TextMeshPro

public class InventorySlot : MonoBehaviour
{
    public Image iconImage;
    
    [Header("Dùng 1 trong 2 ô dưới đây")]
    public Text amountText;           // Cho UI Text (Legacy)
    public TMP_Text amountTextTMP;    // Cho TextMeshPro

    public void SetItem(Sprite icon, int amount)
    {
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

    public void Clear()
    {
        if (iconImage != null) iconImage.enabled = false;
        if (amountText != null) amountText.enabled = false;
        if (amountTextTMP != null) amountTextTMP.enabled = false;
    }
}
