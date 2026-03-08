using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class OreSpawner : MonoBehaviour
{
    public Tilemap groundTilemap;
    public GameObject orePrefab;

    public int spawnAmount = 5;

    public float checkRadius = 0.4f;
    public LayerMask oreLayer;

    private List<Vector3> spawnPositions = new List<Vector3>();

    void Start()
    {
        if (groundTilemap == null) return;

        groundTilemap.CompressBounds();

        GetSpawnPositions();

        SpawnOre();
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

    void SpawnOre()
    {
        int spawned = 0;

        while (spawned < spawnAmount && spawnPositions.Count > 0)
        {
            int index = Random.Range(0, spawnPositions.Count);
            Vector3 pos = spawnPositions[index];

            spawnPositions.RemoveAt(index);

            Collider2D hit = Physics2D.OverlapCircle(pos, checkRadius, oreLayer);

            if (hit != null)
            {
                continue;
            }

            Instantiate(orePrefab, pos, Quaternion.identity);

            spawned++;
        }
    }
}