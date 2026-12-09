using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    float attackRange = 3.0f;

    float attackDelay = 1.0f;

    public static float attackDelayReduction = 0f;

    float attackTimer = 0;

    int dmg = 3;

    string towerType = "Normal";

    int towerLevel = 1;

    public GameObject bulletPrefab;

    Animator anim;

    public string animPrefix = "attack";

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        attackTimer += Time.deltaTime;
        float currentDelay = Mathf.Max(0.1f, attackDelay - attackDelayReduction);
        if(attackTimer >= currentDelay)
        {
            //공격 구현
            attackTimer = 0;
            Transform target = FindEnemy();
            
            if (target != null)
            {
                LookAndAttack(target);
                Fire(target);
                attackTimer = 0;
            }
           
            
        }
    }
    void LookAndAttack(Transform target)
    {
        if (anim == null) return;

        float dirX = target.position.x - transform.position.x;
        float dirY = target.position.y - transform.position.y;

        if (Mathf.Abs(dirX) > Mathf.Abs(dirY))
        {
            if (dirX > 0) anim.Play($"{animPrefix} right", 0, 0f);
            else anim.Play($"{animPrefix} left", 0, 0f);
        }
        else
        {
            if (dirY > 0) anim.Play($"{animPrefix} up", 0, 0f);
            else anim.Play($"{animPrefix} down", 0, 0f);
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
        bullet.Setup(target, dmg, towerType, towerLevel);
    }
    //가상의 선을 만들어서 개발자만 보이게 표시하는 방법
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position,attackRange);  
    }
    public void LevelUp(int newDmg, float newRange, float newDelay, string newType = "Normal", int newLevel = 1)
    {
        dmg = newDmg;
        attackRange = newRange;
        attackDelay = newDelay;
        towerType = newType;
        towerLevel = newLevel;
    }
}
