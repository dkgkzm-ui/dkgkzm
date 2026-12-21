using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] WP; 

    public GameObject enemyPrefab;

    public float spawnInterval = 1.5f; 

    float spawnTimer = 0; 

    
    public int maxSpawnCount = 10; 
    int spawnCount = 0;

    
    public GameObject bossPrefab;        
    public float bossSpawnDelay = 16.0f; 
    bool bossSpawned = false;

    float BossspawnTimer = 0;

   
    public bool IsSpawnFinished => spawnCount >= maxSpawnCount && (bossPrefab == null || bossSpawned);

    void Start()
    {
        
    }

    void Update()
    {
       
        if (spawnCount < maxSpawnCount)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                SpawnEnemy(enemyPrefab);
                spawnCount++;
                spawnTimer = 0f;
            }
            return;
        }

        
        if (bossPrefab != null && !bossSpawned)
        {
            BossspawnTimer += Time.deltaTime;
            if (BossspawnTimer >= bossSpawnDelay)
            {
                SpawnEnemy(bossPrefab);
                bossSpawned = true;
                BossspawnTimer = 0f;
                Debug.Log("보스 몬스터 등장!");
            }
        }
    }

    void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || WP == null || WP.Length == 0) return;

        GameObject enemy = Instantiate(prefab, WP[0].transform.position, prefab.transform.rotation);
        EnemyMove em = enemy.GetComponent<EnemyMove>();
        if (em != null)
        {
            em.SetWP(WP);
        }
    }
}
