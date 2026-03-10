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
            DontDestroyOnLoad(gameObject);
        }
        else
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
    }

    public int GetResourceAmount(string name)
    {
        if (resources.ContainsKey(name))
        {
            return resources[name];
        }
        return 0;
    }

    public Dictionary<string, int> GetAllResources()
    {
        return new Dictionary<string, int>(resources);
    }
}
