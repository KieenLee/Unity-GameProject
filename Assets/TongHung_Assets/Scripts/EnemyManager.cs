using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    [SerializeField] private List<EnemyBase> enemyPrefabs;
    [SerializeField] private List<listSpawn> spawnPointsOfIslands;
    [SerializeField] private List<int> delayBetweenSpawns = new List<int> { 0, 20, 15, 10, 5 };
    [SerializeField] private float intervalTime = 1f;

    [SerializeField] private int maxIdIsland = 0;
    
    public void UpdateMaxIsland()
    {
        maxIdIsland++;
    }

    public EnemyBase GetPrefabByName(string name)
    {
        foreach (var prefab in enemyPrefabs)
        {
            if (prefab.name == name)
            {
                return prefab;
            }
        }
        return null;
    }

    private IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayBetweenSpawns[maxIdIsland==-1 ? 0 : maxIdIsland]);
            if (maxIdIsland != -1)
            {
                Debug.Log("Spawning enemies on islands 1 to " + maxIdIsland);
                
                // Spawn trên tất cả các đảo từ 1 đến maxIdIsland
                for (int islandId = 1; islandId <= maxIdIsland+1; islandId++)
                {
                    int spawnAmount = Random.Range(1,3);
                    for (int i = 0; i < spawnAmount; i++)
                    {
                        EnemyBase enemyPrefab = enemyPrefabs[Random.Range(0, maxIdIsland+1)];
                        int spawnPointIndex = Random.Range(0, spawnPointsOfIslands[islandId].spawnPoints.Count);
                        Vector3 spawnPos = spawnPointsOfIslands[islandId].spawnPoints[spawnPointIndex].position;

                        EnemyBase enemy = Instantiate(
                            enemyPrefab,
                            spawnPos + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0),
                            Quaternion.identity);
                        yield return new WaitForSeconds(intervalTime);
                    }
                }
            }
        }
    }
}

[System.Serializable]
public class listSpawn
{
    public List<Transform> spawnPoints;
}