using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    float attackRange = 3.0f;

    float attackDelay = 1.0f;

    float attackTimer = 0;

    int dmg = 3;

    public GameObject bulletPrefab;
  
    void Update()
    {
        attackTimer += Time.deltaTime;
        if(attackTimer >= attackDelay)
        {
            //공격 구현
            attackTimer = 0;
            Transform target = FindEnemy();
            
            if (target != null)
            {
                Fire(target);
                attackTimer = 0;
            }
           
            
        }
    }
    public Transform FindEnemy()
    {
        //몬스터 중에 반경 내에서 가장 가까운 적을 탐색
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null; //반경 내에 들어온 적들 중 가장 가까운 적
        float shortesDistance = attackRange; //반경 내 적의 거리중 가장 짧은 거리
        
        for (int i = 0; i < enemies.Length; i++)
        {
            float distance = Vector2.Distance(transform.position,enemies[i].transform.position);
            if(distance <= shortesDistance)
            {
                shortesDistance = distance;
                nearest = enemies[i].transform;
               
            }

        }
        return nearest; //null이 아니라 (0,0,0)을 반환하도록
    }
    void Fire(Transform target)
    {
        GameObject bulletObj = Instantiate(bulletPrefab, transform.position, bulletPrefab.transform.rotation);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet.Setup(target,dmg);
    }
    //가상의 선을 만들어서 개발자만 보이게 표시하는 방법
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position,attackRange);  
    }
    public void LevelUp(int newDmg,float newRange,float newDelay)
    {
        dmg = newDmg;
        attackRange = newRange;
        attackDelay = newDelay;
    }
}
