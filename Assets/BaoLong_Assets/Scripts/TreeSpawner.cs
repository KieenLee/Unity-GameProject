using UnityEngine;
using UnityEngine.Tilemaps;

public class TreeSpawner : MonoBehaviour
{
    public Tilemap groundTilemap;
    public GameObject treePrefab;

    public int treeCount = 30;

    void Start()
    {
        SpawnTrees();
    }

    void SpawnTrees()
    {
        BoundsInt bounds = groundTilemap.cellBounds;

        int spawned = 0;

        while (spawned < treeCount)
        {
            int x = Random.Range(bounds.xMin, bounds.xMax);
            int y = Random.Range(bounds.yMin, bounds.yMax);

            Vector3Int cell = new Vector3Int(x, y, 0);

            if (groundTilemap.HasTile(cell))
            {
                Vector3 pos = groundTilemap.CellToWorld(cell);
                pos += new Vector3(0.5f, 0.5f, 0);

                Instantiate(treePrefab, pos, Quaternion.identity);
                spawned++;
            }
        }
    }
}