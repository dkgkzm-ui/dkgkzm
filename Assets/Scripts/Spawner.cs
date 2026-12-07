using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] WP; //등떠밀때 전달해줄 좌표들

    public GameObject enemyPrefab;//등떠밀 엑스트라 프리팹

    public float spawnInterval = 1.5f; //적이 등장하는 시간

    float spawnTimer = 0; //1프레임마다 0.018정도를 덧셈

    
    public int maxSpawnCount = 10; //한 라운드에 나오는 일반 적 수
    int spawnCount = 0;

    [Header("Boss Wave (보스를 넣지 않으면 일반 웨이브만 진행)")]
    public GameObject bossPrefab;        // 마지막에 등장할 보스 프리팹
    public float bossSpawnDelay = 16.0f;  // 일반 적 스폰 종료 후 보스 등장 대기 시간
    bool bossSpawned = false;

    float BossspawnTimer = 0;

    // 보스가 지정되어 있으면 보스까지 스폰되어야 웨이브 완료로 인정
    public bool IsSpawnFinished => spawnCount >= maxSpawnCount && (bossPrefab == null || bossSpawned);

    void Start()
    {
        
    }

    void Update()
    {
        // 1단계: 일반 몬스터 스폰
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

        // 2단계: 보스 웨이브 (bossPrefab이 지정된 경우 마지막에 1마리 등장)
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
