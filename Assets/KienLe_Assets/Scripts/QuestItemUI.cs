using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Gắn vào prefab của mỗi hàng quest trong danh sách
public class QuestItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text questNameText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Slider progressBar;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject completedBadge;  // Image "Done" hoặc checkmark

    private Quest quest;

    public void Setup(Quest q)
    {
        // Auto-setup children if null
        if (questNameText == null) questNameText = transform.Find("TitleText_Quest")?.GetComponent<TMP_Text>() ?? transform.Find("TitleText")?.GetComponent<TMP_Text>();
        if (progressText == null) progressText = transform.Find("ProgressText_Quest")?.GetComponent<TMP_Text>() ?? transform.Find("ProgressText")?.GetComponent<TMP_Text>();
        if (claimButton == null) claimButton = transform.Find("ClaimButton_Quest")?.GetComponent<Button>() ?? transform.Find("ClaimButton")?.GetComponent<Button>();

        quest = q;
        if (questNameText != null) questNameText.text = quest.questName;

        if (claimButton != null)
        {
            claimButton.onClick.RemoveAllListeners();
            claimButton.onClick.AddListener(OnClaimClicked);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (quest == null) return;

        // Update progress text
        if (progressText != null)
        {
            progressText.text = quest.status == QuestStatus.Claimed
                ? "✅ Đã nhận thưởng"
                : $"{quest.currentAmount}/{quest.targetAmount} — +{quest.goldReward} Gold";
        }

        // Update progress bar
        if (progressBar != null)
            progressBar.value = quest.Progress;

        // Show/hide claim button
        bool canClaim = quest.IsComplete;
        if (claimButton != null) claimButton.gameObject.SetActive(canClaim);
        if (completedBadge != null) completedBadge.SetActive(quest.status == QuestStatus.Claimed);
    }

    void OnClaimClicked()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.ClaimReward(quest.questId);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSound();
        }
    }
}
