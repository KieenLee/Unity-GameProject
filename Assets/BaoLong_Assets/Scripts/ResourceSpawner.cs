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
    private LayerMask combinedLayerMask;

    void Start()
    {
        if (groundTilemap == null)
        {
            Debug.LogError("GroundTilemap not assigned!");
            return;
        }

        groundTilemap.CompressBounds();
        GetSpawnPositions();
        CalculateCombinedLayerMask();

        foreach (Resource r in resources)
        {
            if (r != null)
            {
                SpawnInitial(r);
            }
        }
    }

    void CalculateCombinedLayerMask()
    {
        combinedLayerMask = 0;
        foreach (Resource r in resources)
        {
            if (r != null)
            {
                combinedLayerMask |= r.checkLayer;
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

            // Sử dụng combinedLayerMask để kiểm tra tất cả các loại tài nguyên/vật thể khác
            // 1. Kiểm tra mọc đè vật thể hiện có
            Collider2D obstacleHit = Physics2D.OverlapCircle(pos, r.checkRadius, combinedLayerMask);
            if (obstacleHit != null) continue;

            // 2. Kiểm tra khoảng cách an toàn (dùng minSpacing của chính nó)
            Collider2D distanceHit = Physics2D.OverlapCircle(pos, r.minSpacing, combinedLayerMask);
            if (distanceHit != null) continue;

            GameObject obj = Instantiate(r.prefab, pos, Quaternion.identity);

            // QUAN TRỌNG: Đồng bộ hóa biến đổi vật lý ngay lập tức để vòng lặp tiếp theo có thể nhận diện vật thể này
            Physics2D.SyncTransforms();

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