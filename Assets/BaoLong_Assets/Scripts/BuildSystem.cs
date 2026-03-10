using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using TMPro;

public class BuildSystem : MonoBehaviour
{
    public GameObject housePrefab;
    public GameObject furnacePrefab;
    public GameObject turretPrefab;
    public GameObject goldForgePrefab;

    public GameObject buildMenuPanel;

    public LayerMask obstacleLayers;

    public Tilemap[] groundTilemaps;

    public GameObject trackingPrefab;

    // ===== UI =====
    public GameObject buildCostPanel;
    public TextMeshProUGUI buildCostText;

    private GameObject buildingToBuild;
    private GameObject previewObject;
    private GameObject trackingObject;

    // ===== Resources =====
    public int wood = 20;
    public int stone = 20;
    public int plank = 0;
    public int coal = 0;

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

            Instantiate(buildingToBuild, mousePos, Quaternion.identity);

            Destroy(previewObject);
            Destroy(trackingObject);

            previewObject = null;
            trackingObject = null;
            buildingToBuild = null;

            HideCost();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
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
        StartBuild(housePrefab);

        woodCost = 10;
        stoneCost = 0;
        plankCost = 0;
        coalCost = 0;
    }

    public void SelectFurnace()
    {
        StartBuild(furnacePrefab);

        woodCost = 0;
        stoneCost = 10;
        plankCost = 0;
        coalCost = 0;
    }

    public void SelectTurret()
    {
        StartBuild(turretPrefab);

        woodCost = 10;
        stoneCost = 5;
        plankCost = 5;
        coalCost = 0;
    }

    public void SelectGoldForge()
    {
        StartBuild(goldForgePrefab);

        woodCost = 0;
        stoneCost = 10;
        plankCost = 10;
        coalCost = 10;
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
        if (wood < woodCost) return false;
        if (stone < stoneCost) return false;
        if (plank < plankCost) return false;
        if (coal < coalCost) return false;

        return true;
    }

    void SpendResources()
    {
        wood -= woodCost;
        stone -= stoneCost;
        plank -= plankCost;
        coal -= coalCost;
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
    public bool HasWood(int amount)
    {
        return wood >= amount;
    }

    public bool HasStone(int amount)
    {
        return stone >= amount;
    }

    public bool HasPlank(int amount)
    {
        return plank >= amount;
    }

    public bool HasCoal(int amount)
    {
        return coal >= amount;
    }
}