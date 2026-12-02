using UnityEditor;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] WP; //등떠밀때 전달해줄 좌표들

    public GameObject enemyPrefab;//등떠밀 엑스트라 프리팹

    public float spawnInterval = 1.5f; //적이 등장하는 시간

    float spawnTimer = 0; //1프레임마다 0.018정도를 덧셈

    
    public int maxSpawnCount = 10; //한 라운드에 나오는 적 수
    int spawnCount = 0;
    
    

    void Start()
    {
        
    }

   
    void Update()
    {
        if (spawnCount >= maxSpawnCount)
        {
            return;
        }
        spawnTimer += Time.deltaTime;
        if(spawnTimer >= spawnInterval)
        {
            //몬스터 리스폰 구간
            GameObject enemy =Instantiate(enemyPrefab, WP[0].transform.position,enemyPrefab.transform.rotation);
            EnemyMove em = enemy.GetComponent<EnemyMove>();//제너릭을 사용하고 있음<>();
            em.SetWP(WP);
            spawnCount++;
            spawnTimer = 0;
        }
        
    }
}
