using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class ResourceSpawner : MonoBehaviour
{
    public Tilemap groundTilemap;

    [System.Serializable]
    public class Resource
    {
        public GameObject prefab;
        public int maxAmount = 25;
        public float respawnTime = 10f;
        public float checkRadius = 0.4f;
        public float minSpacing = 1.5f;
        public LayerMask checkLayer;

        [HideInInspector] public int currentAmount = 0;
    }

    public List<Resource> resources = new List<Resource>();

    private List<Vector3> spawnPositions = new List<Vector3>();

    void Start()
    {
        if (groundTilemap == null)
        {
            Debug.LogError("GroundTilemap not assigned!");
            return;
        }

        groundTilemap.CompressBounds();
        GetSpawnPositions();

        foreach (Resource r in resources)
        {
            if (r != null)
            {
                SpawnInitial(r);
            }
        }
    }

    void GetSpawnPositions()
    {
        spawnPositions.Clear();

        BoundsInt bounds = groundTilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (groundTilemap.HasTile(pos))
            {
                Vector3 worldPos = groundTilemap.GetCellCenterWorld(pos);
                spawnPositions.Add(worldPos);
            }
        }
    }

    void SpawnInitial(Resource r)
    {
        int attempts = 0;

        while (r.currentAmount < r.maxAmount && attempts < 200)
        {
            SpawnResource(r);
            attempts++;
        }
    }

    void SpawnResource(Resource r)
    {
        if (r.prefab == null)
        {
            Debug.LogWarning("Resource prefab missing!");
            return;
        }

        if (spawnPositions.Count == 0) return;

        List<Vector3> availablePositions = new List<Vector3>(spawnPositions);

        while (availablePositions.Count > 0)
        {
            int index = Random.Range(0, availablePositions.Count);
            Vector3 pos = availablePositions[index];

            availablePositions.RemoveAt(index);

            // Tăng bán kính kiểm tra dựa trên minSpacing để tránh spoin gần nhau
            Collider2D hit = Physics2D.OverlapCircle(pos, r.minSpacing, r.checkLayer);

            if (hit != null) continue;

            GameObject obj = Instantiate(r.prefab, pos, Quaternion.identity);

            ResourceNode node = obj.GetComponent<ResourceNode>();

            if (node != null)
            {
                node.spawner = this;
                node.resourceData = r;
            }

            r.currentAmount++;
            return;
        }
    }

    public void ResourceDestroyed(Resource r)
    {
        if (r == null) return;

        r.currentAmount--;

        if (r.currentAmount < r.maxAmount)
        {
            StartCoroutine(Respawn(r));
        }
    }

    IEnumerator Respawn(Resource r)
    {
        if (r == null) yield break;

        yield return new WaitForSeconds(r.respawnTime);

        if (r.currentAmount < r.maxAmount)
        {
            SpawnResource(r);
        }
    }
}