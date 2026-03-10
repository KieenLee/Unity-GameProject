using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class BuildButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject panel;

    public GameObject woodRow;
    public GameObject stoneRow;

    public TextMeshProUGUI woodText;
    public TextMeshProUGUI stoneText;

    public int woodCost;
    public int stoneCost;

    public BuildSystem buildSystem;

    RectTransform panelRect;

    void Start()
    {
        if (panel != null)
        {
            panelRect = panel.GetComponent<RectTransform>();
            panel.SetActive(false);
            panelRect.localScale = Vector3.one;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (panel == null || buildSystem == null) return;

        panel.SetActive(true);

        if (panelRect != null)
        {
            RectTransform buttonRect = GetComponent<RectTransform>();
            if (buttonRect != null)
            {
                RectTransform parentRect = panelRect.parent as RectTransform;
                if (parentRect != null)
                {
                    // Convert button's world position to panel parent's local space
                    Vector3 localButtonPos = parentRect.InverseTransformPoint(buttonRect.position);
                    // Adjust by -200 local units (Button width 250/2 + Panel width 120/2 + 15 padding)
                    panelRect.localPosition = localButtonPos + new Vector3(-200f, 0f, 0f);
                }
                else
                {
                    panelRect.position = buttonRect.position + new Vector3(-200f, 0f, 0f);
                }
            }
        }

        UpdateCostUI();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void UpdateCostUI()
    {
        // WOOD
        if (woodCost > 0)
        {
            if (woodRow != null) woodRow.SetActive(true);

            if (woodText != null)
            {
                int current = buildSystem.wood;

                woodText.text = current + " / " + woodCost;
                woodText.color = current >= woodCost ? Color.white : Color.red;
            }
        }
        else
        {
            if (woodRow != null) woodRow.SetActive(false);
        }

        // STONE
        if (stoneCost > 0)
        {
            if (stoneRow != null) stoneRow.SetActive(true);

            if (stoneText != null)
            {
                int current = buildSystem.stone;

                stoneText.text = current + " / " + stoneCost;
                stoneText.color = current >= stoneCost ? Color.white : Color.red;
            }
        }
        else
        {
            if (stoneRow != null) stoneRow.SetActive(false);
        }
    }
}