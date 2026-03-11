using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyData
{
    public string prefabName;
    public float posX;
    public float posY;
    public int currentHealth;
    public int maxHealth;
}

[System.Serializable]
public class GuardianData
{
    public int currentHealth;
    public int maxHealth;
}

[System.Serializable]
public class TreasureData
{
    public int id;
    public bool isActive;
    public float posX;
    public float posY;
    public bool isShowingPhase;
}

[System.Serializable]
public class InventoryItemData
{
    public string itemName;
    public int amount;
}

[System.Serializable]
public class BuildingData
{
    public BuildingType buildingType;
    public float posX;
    public float posY;
}

[System.Serializable]
public class GameData
{
    public List<EnemyData> enemies = new List<EnemyData>();
    public GuardianData guardian;
    public List<TreasureData> treasures = new List<TreasureData>();
    
    public List<InventoryItemData> inventory = new List<InventoryItemData>();
    public List<BuildingData> buildings = new List<BuildingData>();
}
