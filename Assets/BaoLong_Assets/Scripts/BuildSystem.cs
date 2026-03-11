using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using TMPro;

public class BuildSystem : MonoBehaviour
{
    public static BuildSystem Instance;
    
    public GameObject housePrefab;
    public GameObject furnacePrefab;
    public GameObject turretPrefab;
    public GameObject goldForgePrefab;

    public GameObject buildMenuPanel;

    public LayerMask obstacleLayers;

    public Tilemap[] groundTilemaps;

    public GameObject trackingPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    // ===== UI =====
    public GameObject buildCostPanel;
    public TextMeshProUGUI buildCostText;

    private GameObject buildingToBuild;
    private GameObject previewObject;
    private GameObject trackingObject;

    // ===== Resources are read from InventoryManager =====
    // (No hardcoded fields — inventory is the single source of truth)

    // ===== Cost =====
    int woodCost;
    int stoneCost;
    int plankCost;
    int coalCost;

    void Update()
    {
        if (buildingToBuild == null) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        mousePos.x = Mathf.Round(mousePos.x);
        mousePos.y = Mathf.Round(mousePos.y);

        if (previewObject == null)
        {
            previewObject = Instantiate(buildingToBuild);
            SetPreview(previewObject);

            trackingObject = Instantiate(trackingPrefab);
        }

        previewObject.transform.position = mousePos;

        if (trackingObject != null)
            trackingObject.transform.position = mousePos;

        bool blocked = Physics2D.OverlapCircle(mousePos, 0.4f, obstacleLayers);
        bool hasGround = IsOnGround(mousePos);

        bool canBuild = !blocked && hasGround && HasEnoughResources();

        SetPreviewColor(canBuild);

        if (Input.GetMouseButtonDown(0) && canBuild && !EventSystem.current.IsPointerOverGameObject())
        {
            SpendResources();

            GameObject newBuilding = Instantiate(buildingToBuild, mousePos, Quaternion.identity);
            
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCraft();
            
            BuildingIdentifier identifier = newBuilding.GetComponent<BuildingIdentifier>();
            if (identifier == null) identifier = newBuilding.AddComponent<BuildingIdentifier>();
            
            if (buildingToBuild == housePrefab) identifier.buildingType = BuildingType.House;
            else if (buildingToBuild == furnacePrefab) identifier.buildingType = BuildingType.Furnace;
            else if (buildingToBuild == turretPrefab) identifier.buildingType = BuildingType.Turret;
            else if (buildingToBuild == goldForgePrefab) identifier.buildingType = BuildingType.GoldForge;

            Destroy(previewObject);
            Destroy(trackingObject);

            previewObject = null;
            trackingObject = null;
            buildingToBuild = null;

            HideCost();
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.B))
        {
            CancelBuild();
        }
    }

    bool IsOnGround(Vector3 pos)
    {
        foreach (Tilemap map in groundTilemaps)
        {
            Vector3Int cell = map.WorldToCell(pos);

            if (map.HasTile(cell))
                return true;
        }

        return false;
    }

public void SelectHouse()
    {
        woodCost  = 10;
        stoneCost = 0;
        plankCost = 0;
        coalCost  = 0;
        StartBuild(housePrefab);
    }

public void SelectFurnace()
    {
        woodCost  = 0;
        stoneCost = 10;
        plankCost = 0;
        coalCost  = 0;
        StartBuild(furnacePrefab);
    }

public void SelectTurret()
    {
        woodCost  = 10;
        stoneCost = 5;
        plankCost = 5;
        coalCost  = 0;
        StartBuild(turretPrefab);
    }

public void SelectGoldForge()
    {
        woodCost  = 0;
        stoneCost = 10;
        plankCost = 10;
        coalCost  = 10;
        StartBuild(goldForgePrefab);
    }

/// <summary>
    /// Gọi từ BuildButtonUI khi player click nút xây dựng.
    /// Nhận cost đúng từ Inspector của button đó, tránh sai lệch.
    /// </summary>
    public void SelectBuilding(GameObject prefab, int wood, int stone, int plank, int coal)
    {
        woodCost  = wood;
        stoneCost = stone;
        plankCost = plank;
        coalCost  = coal;
        StartBuild(prefab);
        Debug.Log($"[BuildSystem] Bắt đầu xây: Wood={woodCost}, Stone={stoneCost}, Plank={plankCost}, Coal={coalCost}");
    }


    void StartBuild(GameObject prefab)
    {
        buildingToBuild = prefab;

        if (buildMenuPanel != null)
            buildMenuPanel.SetActive(false);

        if (previewObject != null)
            Destroy(previewObject);

        if (trackingObject != null)
            Destroy(trackingObject);

        HideCost();
    }

bool HasEnoughResources()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("[BuildSystem] InventoryManager.Instance is NULL!");
            return false;
        }

        int wood  = InventoryManager.Instance.GetResourceAmount("Wood");
        int stone = InventoryManager.Instance.GetResourceAmount("Stone");
        int plank = InventoryManager.Instance.GetResourceAmount("Plank");
        int coal  = InventoryManager.Instance.GetResourceAmount("Coal");

        bool ok = wood >= woodCost && stone >= stoneCost && plank >= plankCost && coal >= coalCost;

        if (!ok)
        {
            Debug.Log($"[BuildSystem] Không đủ tài nguyên: Wood={wood}/{woodCost}, Stone={stone}/{stoneCost}, Plank={plank}/{plankCost}, Coal={coal}/{coalCost}");
        }

        return ok;
    }

    void SpendResources()
    {
        if (InventoryManager.Instance == null) return;

        if (woodCost  > 0) InventoryManager.Instance.RemoveResource("Wood",  woodCost);
        if (stoneCost > 0) InventoryManager.Instance.RemoveResource("Stone", stoneCost);
        if (plankCost > 0) InventoryManager.Instance.RemoveResource("Plank", plankCost);
        if (coalCost  > 0) InventoryManager.Instance.RemoveResource("Coal",  coalCost);
    }

    void CancelBuild()
    {
        buildingToBuild = null;

        if (previewObject != null)
            Destroy(previewObject);

        if (trackingObject != null)
            Destroy(trackingObject);

        if (buildMenuPanel != null)
            buildMenuPanel.SetActive(true);

        HideCost();
    }

    void SetPreview(GameObject obj)
    {
        Collider2D col = obj.GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
    }

    void SetPreviewColor(bool canBuild)
    {
        if (previewObject == null) return;

        SpriteRenderer sr = previewObject.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            if (canBuild)
                sr.color = new Color(0, 1, 0, 0.5f);
            else
                sr.color = new Color(1, 0, 0, 0.5f);
        }
    }

    void ShowCost(string name, int wood, int stone, int plank, int coal)
    {
        if (buildCostPanel != null)
            buildCostPanel.SetActive(true);

        string text = name + "\n";

        if (wood > 0)
            text += "Wood : " + wood + "\n";

        if (stone > 0)
            text += "Stone : " + stone + "\n";
            
        if (plank > 0)
            text += "Plank : " + plank + "\n";
            
        if (coal > 0)
            text += "Coal : " + coal;

        buildCostText.text = text;
    }

    void HideCost()
    {
        if (buildCostPanel != null)
            buildCostPanel.SetActive(false);
    }
}