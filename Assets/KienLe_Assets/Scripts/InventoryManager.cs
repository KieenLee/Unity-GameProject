using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [System.Serializable]
    public struct ItemData
    {
        public string itemName;
        public Sprite icon;
    }

    [Header("Inventory Data")]
    public List<ItemData> itemDatabase = new List<ItemData>();
    private Dictionary<string, int> resources = new Dictionary<string, int>();

    // Event or reference to update UI
    public delegate void OnInventoryChanged();
    public event OnInventoryChanged onInventoryChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public Sprite GetItemIcon(string name)
    {
        foreach (var item in itemDatabase)
        {
            if (item.itemName == name) return item.icon;
        }
        return null;
    }

    public void AddResource(string name, int amount)
    {
        if (resources.ContainsKey(name))
        {
            resources[name] += amount;
        }
        else
        {
            resources.Add(name, amount);
        }

        Debug.Log($"Inventory: {name} = {resources[name]}");
        onInventoryChanged?.Invoke();

        // Notify QuestManager realtime
        if (QuestManager.Instance != null)
            QuestManager.Instance.OnResourceCollected(name, resources[name]);
    }

    public int GetResourceAmount(string name)
    {
        if (resources.ContainsKey(name))
        {
            return resources[name];
        }
        return 0;
    }

    public void RemoveResource(string name, int amount)
    {
        if (resources.ContainsKey(name))
        {
            resources[name] -= amount;
            if (resources[name] <= 0)
            {
                resources.Remove(name);
            }
            onInventoryChanged?.Invoke();
        }
    }

    public void UseItem(string name)
    {
        if (GetResourceAmount(name) <= 0) return;

        if (name == "BeeTroot")
        {
            PlayerStats stats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.AddStamina(10f);
                RemoveResource(name, 1);
                Debug.Log("Used BeeTroot: +10 Stamina");
            }
        }
        else
        {
            Debug.Log($"Item {name} is not usable.");
        }
    }

    public Dictionary<string, int> GetAllResources()
    {
        return new Dictionary<string, int>(resources);
    }
    
    public void ClearInventory()
    {
        resources.Clear();
        onInventoryChanged?.Invoke();
    }
    
    public void SetResource(string name, int amount)
    {
        if (resources.ContainsKey(name))
        {
            resources[name] = amount;
        }
        else
        {
            resources.Add(name, amount);
        }
        onInventoryChanged?.Invoke();
    }
}
