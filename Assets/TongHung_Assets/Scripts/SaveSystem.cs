using System.IO;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private string saveFilePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

#if UNITY_EDITOR
        saveFilePath = Path.Combine(Application.dataPath, "TongHung_Assets", "gamesave.json");
#else
        saveFilePath = Path.Combine(Application.persistentDataPath, "gamesave.json");
#endif
        Debug.Log("Save file path: " + saveFilePath);
    }

    private void Start()
    {
        StartCoroutine(LoadGameDelayed());
    }

    private IEnumerator LoadGameDelayed()
    {
        yield return new WaitForSeconds(0.5f);

        if (HasSaveFile())
        {
            LoadGame();
        }
    }

    public void SaveGame()
    {
        GameData data = new GameData();

        EnemyBase[] enemies = FindObjectsOfType<EnemyBase>();
        foreach (var enemy in enemies)
        {
            EnemyData enemyData = new EnemyData
            {
                prefabName = enemy.gameObject.name.Replace("(Clone)", "").Trim(),
                posX = enemy.transform.position.x,
                posY = enemy.transform.position.y,
                currentHealth = enemy.currentHealth,
                maxHealth = enemy.maxHealth
            };
            data.enemies.Add(enemyData);
        }

        GuardianStatue guardian = GuardianStatue.Instance;
        if (guardian != null)
        {
            data.guardian = new GuardianData
            {
                currentHealth = guardian.GetCurrentHP(),
                maxHealth = guardian.GetMaxHP()
            };
        }

        Treasue[] treasures = FindObjectsOfType<Treasue>();
        foreach (var treasure in treasures)
        {
            TreasureState state = treasure.GetComponent<TreasureState>();
            if (state != null)
            {
                TreasureData treasureData = new TreasureData
                {
                    id = treasure.treasureId,
                    isActive = state.isActive,
                    posX = state.lastPosition.x,
                    posY = state.lastPosition.y,
                    isShowingPhase = state.isShowingPhase
                };
                data.treasures.Add(treasureData);
            }
        }

        // --- Save Inventory ---
        if (InventoryManager.Instance != null)
        {
            Dictionary<string, int> currentInv = InventoryManager.Instance.GetAllResources();
            foreach (var kvp in currentInv)
            {
                data.inventory.Add(new InventoryItemData { itemName = kvp.Key, amount = kvp.Value });
            }
        }

        // --- Save Buildings ---
        BuildingIdentifier[] buildings = FindObjectsOfType<BuildingIdentifier>();
        foreach (var building in buildings)
        {
            data.buildings.Add(new BuildingData
            {
                buildingType = building.buildingType,
                posX = building.transform.position.x,
                posY = building.transform.position.y
            });
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
        Debug.Log("Game saved to: " + saveFilePath);
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            Debug.Log("No save file found");
            return;
        }

        string json = File.ReadAllText(saveFilePath);
        GameData data = JsonUtility.FromJson<GameData>(json);

        EnemyBase[] existingEnemies = FindObjectsOfType<EnemyBase>();
        foreach (var enemy in existingEnemies)
        {
            Destroy(enemy.gameObject);
        }

        EnemyManager enemyManager = EnemyManager.instance;
        if (enemyManager != null)
        {
            foreach (var enemyData in data.enemies)
            {
                EnemyBase prefab = enemyManager.GetPrefabByName(enemyData.prefabName);
                if (prefab != null)
                {
                    Vector3 position = new Vector3(enemyData.posX, enemyData.posY, 0);
                    EnemyBase enemy = Instantiate(prefab, position, Quaternion.identity);
                    enemy.isLoadedFromSave = true;
                    enemy.currentHealth = enemyData.currentHealth;
                    enemy.maxHealth = enemyData.maxHealth;
                }
            }
        }

        GuardianStatue guardian = GuardianStatue.Instance;
        if (guardian != null && data.guardian != null)
        {
            guardian.SetHealthValues(data.guardian.currentHealth, data.guardian.maxHealth);
            if (guardian.healthBar != null)
            {
                guardian.healthBar.Init(data.guardian.maxHealth);
                guardian.healthBar.UpdateHealthSlider(data.guardian.currentHealth);
            }
        }

        Treasue[] treasures = FindObjectsOfType<Treasue>();
        foreach (var treasureData in data.treasures)
        {
            foreach (var treasure in treasures)
            {
                if (treasure.treasureId == treasureData.id)
                {
                    TreasureState state = treasure.GetComponent<TreasureState>();
                    if (state != null)
                    {
                        state.LoadState(treasureData);
                    }
                    break;
                }
            }
        }

        // --- Load Inventory ---
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.ClearInventory();
            foreach (var item in data.inventory)
            {
                InventoryManager.Instance.SetResource(item.itemName, item.amount);
            }
        }

        // --- Load Buildings ---
        BuildingIdentifier[] existingBuildings = FindObjectsOfType<BuildingIdentifier>();
        foreach (var building in existingBuildings)
        {
            Destroy(building.gameObject);
        }

        if (BuildSystem.Instance != null)
        {
            foreach (var bData in data.buildings)
            {
                GameObject prefabToSpawn = null;
                if (bData.buildingType == BuildingType.House) prefabToSpawn = BuildSystem.Instance.housePrefab;
                else if (bData.buildingType == BuildingType.Furnace) prefabToSpawn = BuildSystem.Instance.furnacePrefab;
                else if (bData.buildingType == BuildingType.Turret) prefabToSpawn = BuildSystem.Instance.turretPrefab;
                else if (bData.buildingType == BuildingType.GoldForge) prefabToSpawn = BuildSystem.Instance.goldForgePrefab;

                if (prefabToSpawn != null)
                {
                    GameObject b = Instantiate(prefabToSpawn, new Vector3(bData.posX, bData.posY, 0), Quaternion.identity);
                    BuildingIdentifier identifier = b.GetComponent<BuildingIdentifier>();
                    if (identifier == null) identifier = b.AddComponent<BuildingIdentifier>();
                    identifier.buildingType = bData.buildingType;
                }
            }
        }

        Debug.Log("Game loaded from: " + saveFilePath);
    }

    public bool HasSaveFile()
    {
        return File.Exists(saveFilePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("Save file deleted");
        }
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveGame();
        }
    }
}
