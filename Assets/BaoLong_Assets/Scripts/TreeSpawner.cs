using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TreeSpawner : MonoBehaviour
{
    public Tilemap groundTilemap;
    public GameObject treePrefab;

    public int treeCount = 5;

    public LayerMask oreLayer;
    public float checkRadius = 0.3f;

    private List<Vector3> spawnPositions = new List<Vector3>();

    void Start()
    {
        if (groundTilemap == null)
        {
            return;
        }

        groundTilemap.CompressBounds();

        GetSpawnPositions();

        SpawnTrees();
    }

    void GetSpawnPositions()
    {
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

    void SpawnTrees()
    {
        int spawned = 0;

        while (spawned < treeCount && spawnPositions.Count > 0)
        {
            int index = Random.Range(0, spawnPositions.Count);
            Vector3 pos = spawnPositions[index];

            spawnPositions.RemoveAt(index);

            Collider2D hit = Physics2D.OverlapCircle(pos, checkRadius, oreLayer);

            if (hit != null)
            {
                continue;
            }

            Instantiate(treePrefab, pos, Quaternion.identity);

            spawned++;
        }
    }
}