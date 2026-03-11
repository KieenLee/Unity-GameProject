using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuestUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private Transform questListParent;
    [SerializeField] private GameObject questItemPrefab;  // prefab chứa UI 1 quest row
    [SerializeField] private Button openButton;

    private bool isPanelOpen = false;
    private List<QuestItemUI> questItemUIs = new List<QuestItemUI>();

    void Awake()
    {
        // Auto-setup: check children first if on Root, otherwise self
        if (questPanel == null) questPanel = transform.Find("QuestPanel")?.gameObject ?? gameObject;
        if (questListParent == null) questListParent = questPanel.transform.Find("QuestListContent") ?? questPanel.transform;
        if (questItemPrefab == null) questItemPrefab = questPanel.transform.Find("QuestItemTemplate")?.gameObject;
        if (openButton == null) openButton = transform.Find("QuestBtn")?.GetComponent<Button>() ?? transform.parent?.Find("QuestBtn")?.GetComponent<Button>();
    }

    void Start()
    {
        if (questPanel != null) questPanel.SetActive(false);

        if (QuestManager.Instance != null)
            QuestManager.Instance.onQuestUpdated += RefreshUI;

        if (openButton != null) openButton.onClick.AddListener(TogglePanel);
        BuildQuestList();
    }

    void OnDestroy()
    {
        if (QuestManager.Instance != null)
            QuestManager.Instance.onQuestUpdated -= RefreshUI;
    }

    public void TogglePanel()
    {
        isPanelOpen = !isPanelOpen;
        questPanel.SetActive(isPanelOpen);
        if (isPanelOpen) RefreshUI();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
    }

    void BuildQuestList()
    {
        foreach (Transform child in questListParent)
            Destroy(child.gameObject);

        questItemUIs.Clear();

        if (QuestManager.Instance == null) return;

        foreach (var quest in QuestManager.Instance.quests)
        {
            GameObject item = Instantiate(questItemPrefab, questListParent);
            QuestItemUI ui = item.GetComponent<QuestItemUI>();
            if (ui != null)
            {
                ui.Setup(quest);
                questItemUIs.Add(ui);
            }
        }
    }

    void RefreshUI()
    {
        foreach (var ui in questItemUIs)
            ui.Refresh();
    }
}
