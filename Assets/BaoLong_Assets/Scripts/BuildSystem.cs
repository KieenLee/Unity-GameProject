using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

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

    private GameObject buildingToBuild;
    private GameObject previewObject;
    private GameObject trackingObject;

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
        {
            trackingObject.transform.position = mousePos;
        }

        bool blocked = Physics2D.OverlapCircle(mousePos, 0.4f, obstacleLayers);

        bool hasGround = IsOnGround(mousePos);

        bool canBuild = !blocked && hasGround;

        SetPreviewColor(canBuild);

        if (Input.GetMouseButtonDown(0) && canBuild && !EventSystem.current.IsPointerOverGameObject())
        {
            Instantiate(buildingToBuild, mousePos, Quaternion.identity);

            Destroy(previewObject);
            Destroy(trackingObject);

            previewObject = null;
            trackingObject = null;
            buildingToBuild = null;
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
    }

    public void SelectFurnace()
    {
        StartBuild(furnacePrefab);
    }

    public void SelectTurret()
    {
        StartBuild(turretPrefab);
    }
    public void SelectGoldForge()
    {
        StartBuild(goldForgePrefab);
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
    }

    void SetPreview(GameObject obj)
    {
        Collider2D col = obj.GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
    }

    void SetPreviewColor(bool canBuild)
    {
        SpriteRenderer sr = previewObject.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            if (canBuild)
                sr.color = new Color(0, 1, 0, 0.5f);
            else
                sr.color = new Color(1, 0, 0, 0.5f);
        }
    }
}