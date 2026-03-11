using UnityEngine;

/// <summary>
/// Debug tool to add resources for demo purposes.
/// Press 'M' to add 10 of each common resource.
/// </summary>
public class DebugResourceTool : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            AddDebugResources();
        }
    }

    private void AddDebugResources()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("[DebugResourceTool] InventoryManager.Instance not found!");
            return;
        }

        InventoryManager.Instance.AddResource("Wood", 10);
        InventoryManager.Instance.AddResource("Stone", 10);
        InventoryManager.Instance.AddResource("Coal", 10);
        InventoryManager.Instance.AddResource("Plank", 10);
        InventoryManager.Instance.AddResource("Gold", 10);

        Debug.Log("[DebugResourceTool] Added +10 to all common resources via 'M' key.");
    }
}
