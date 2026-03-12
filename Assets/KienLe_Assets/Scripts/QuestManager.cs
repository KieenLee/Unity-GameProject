using UnityEngine;
using System.Collections.Generic;

public enum QuestType { Collect, Kill, Build }
public enum QuestStatus { Active, Completed, Claimed }

[System.Serializable]
public class Quest
{
    public string questId;
    public string questName;
    public string description;
    public QuestType type;
    public string targetId;   // resource name or enemy tag
    public int targetAmount;
    public int currentAmount;
    public int goldReward;
    public QuestStatus status;

    public float Progress => targetAmount > 0 ? (float)currentAmount / targetAmount : 0f;
    public bool IsComplete => currentAmount >= targetAmount && status == QuestStatus.Active;
}

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    public List<Quest> quests = new List<Quest>();

    public delegate void OnQuestUpdated();
    public event OnQuestUpdated onQuestUpdated;

    public delegate void OnQuestCompleted(Quest quest);
    public event OnQuestCompleted onQuestCompleted;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        InitQuests();
    }

    void InitQuests()
    {
        quests = new List<Quest>
        {
            new Quest
            {
                questId = "collect_wood",
                questName = "Người Khai Hoang",
                description = "Thu thập 10 Wood",
                type = QuestType.Collect,
                targetId = "Wood",
                targetAmount = 10,
                goldReward = 50,
                status = QuestStatus.Active
            },
            new Quest
            {
                questId = "collect_stone",
                questName = "Thợ Mỏ",
                description = "Thu thập 5 Stone",
                type = QuestType.Collect,
                targetId = "Stone",
                targetAmount = 5,
                goldReward = 30,
                status = QuestStatus.Active
            },
            new Quest
            {
                questId = "kill_enemy",
                questName = "Người Bảo Vệ",
                description = "Tiêu diệt 5 kẻ địch",
                type = QuestType.Kill,
                targetId = "Enemy",
                targetAmount = 5,
                goldReward = 80,
                status = QuestStatus.Active
            },
            new Quest
            {
                questId = "collect_gold",
                questName = "Nhà Giàu",
                description = "Thu thập 20 Gold",
                type = QuestType.Collect,
                targetId = "Gold",
                targetAmount = 20,
                goldReward = 60,
                status = QuestStatus.Active
            }
        };
    }

    // Called by InventoryManager when resource changes
    public void OnResourceCollected(string resourceName, int totalAmount)
    {
        bool changed = false;
        foreach (var quest in quests)
        {
            if (quest.status != QuestStatus.Active) continue;
            if (quest.type == QuestType.Collect && quest.targetId == resourceName)
            {
                int oldAmount = quest.currentAmount;
                quest.currentAmount = Mathf.Min(totalAmount, quest.targetAmount);
                if (oldAmount != quest.currentAmount) changed = true;

                if (quest.IsComplete && oldAmount < quest.targetAmount)
                {
                    onQuestCompleted?.Invoke(quest);
                }
            }
        }
        if (changed) onQuestUpdated?.Invoke();
    }

    // Called by EnemyBase when enemy dies
    public void OnEnemyKilled()
    {
        bool changed = false;
        foreach (var quest in quests)
        {
            if (quest.status != QuestStatus.Active) continue;
            if (quest.type == QuestType.Kill && quest.targetId == "Enemy")
            {
                if (quest.currentAmount < quest.targetAmount)
                {
                    int oldAmount = quest.currentAmount;
                    quest.currentAmount++;
                    changed = true;

                    if (quest.IsComplete && oldAmount < quest.targetAmount)
                    {
                        onQuestCompleted?.Invoke(quest);
                    }
                }
            }
        }
        if (changed) onQuestUpdated?.Invoke();
    }

    // Claim reward for a completed quest
    public bool ClaimReward(string questId)
    {
        Quest quest = quests.Find(q => q.questId == questId);
        if (quest == null || !quest.IsComplete) return false;

        quest.status = QuestStatus.Claimed;
        InventoryManager.Instance.AddResource("Gold", quest.goldReward);
        Debug.Log($"[Quest] Claimed: {quest.questName} — +{quest.goldReward} Gold");
        onQuestUpdated?.Invoke();
        return true;
    }
}
