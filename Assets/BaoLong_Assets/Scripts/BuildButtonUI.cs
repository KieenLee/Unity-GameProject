using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class BuildButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject panel;

    public GameObject woodRow;
    public GameObject stoneRow;
    public GameObject plankRow;
    public GameObject coalRow;

    public TextMeshProUGUI woodText;
    public TextMeshProUGUI stoneText;
    public TextMeshProUGUI plankText;
    public TextMeshProUGUI coalText;

    public int woodCost;
    public int stoneCost;
    public int plankCost;
    public int coalCost;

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
                    
                    // Dynamically calculate offset so panel sits purely to the left of the button
                    float buttonWidth = buttonRect.rect.width;
                    float panelWidth = panelRect.rect.width;
                    float xOffset = -(buttonWidth * buttonRect.pivot.x + panelWidth * (1f - panelRect.pivot.x) + 15f);
                    
                    panelRect.localPosition = localButtonPos + new Vector3(xOffset, 0f, 0f);
                }
                else
                {
                    panelRect.position = buttonRect.position + new Vector3(-250f, 0f, 0f);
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

        // PLANK
        if (plankCost > 0)
        {
            if (plankRow != null) plankRow.SetActive(true);

            if (plankText != null)
            {
                int current = buildSystem.plank;

                plankText.text = current + " / " + plankCost;
                plankText.color = current >= plankCost ? Color.white : Color.red;
            }
        }
        else
        {
            if (plankRow != null) plankRow.SetActive(false);
        }

        // COAL
        if (coalCost > 0)
        {
            if (coalRow != null) coalRow.SetActive(true);

            if (coalText != null)
            {
                int current = buildSystem.coal;

                coalText.text = current + " / " + coalCost;
                coalText.color = current >= coalCost ? Color.white : Color.red;
            }
        }
        else
        {
            if (coalRow != null) coalRow.SetActive(false);
        }
    }
}