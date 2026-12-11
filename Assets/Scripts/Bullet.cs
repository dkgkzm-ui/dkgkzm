using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    int dmg;

    Transform target;

    float moveSpeed = 10.0f;

    string towerType = "Normal";

    int towerLevel = 1;

    List<Transform> hitEnemies = new List<Transform>();  //특수타워 구현을 위한 변수

    int remainBounce = 2;

    public float hitDuration = 0.35f;

    public string hitAnimName = "Fireball hit";
    public bool isHit = false;

    
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }



    public void Setup(Transform targetEnemy, int bulletDmg, string type, int level)
    {
        target = targetEnemy;
        dmg = bulletDmg;
        towerType = type;
        towerLevel = level;
        hitEnemies.Clear();
        if (type == "Electric")
        {
            remainBounce = 2;
        }
        else
        {
            remainBounce = 0;
        }
    }


    void Update()
    {
        if (isHit == true)
        {
            if (target != null)
            {
                transform.position = target.position;
            }
            return;
        }
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }
        Vector2 dir = target.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        transform.position = Vector2.MoveTowards(transform.position,target.position,moveSpeed*Time.deltaTime);
        float distance = Vector2.Distance(transform.position,target.position);
        if(distance< 0.1f)
        {
            Hit();
        }

    }
    void Hit()
    {
        if (isHit) return;

        if (towerType == "Normal" || towerType == "Magic")
        {
            if (target != null)
            {
                EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(dmg);
                }
            }
        }
        else if (towerType == "Splash")
        {
            float splashRange = 4.0f;
            Vector3 hitPos = target != null ? target.position : transform.position;
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

            for (int i = 0; i < enemies.Length; i++)
            {
                float dist = Vector2.Distance(hitPos, enemies[i].transform.position);
                if (dist <= splashRange)
                {
                    EnemyHealth enemyHealth = enemies[i].GetComponent<EnemyHealth>();
                    if (enemyHealth != null)
                    {
                        enemyHealth.TakeDamage(dmg);
                    }

                    if (enemies[i].transform != target)
                    {
                        SpawnSplashEffect(enemies[i].transform);
                    }
                }
            }
        }
        else if (towerType == "Electric")
        {
            if (target != null)
            {
                EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(dmg);
                }
                hitEnemies.Add(target);
            }

            if (remainBounce > 0)
            {
                Transform nextTarget = FindNextTarget();
                if (nextTarget != null)
                {
                    target = nextTarget;
                    remainBounce -= 1;
                    dmg = Mathf.Max(1, dmg - 1);
                    return;
                }
            }
        }

        isHit = true;
        transform.rotation = Quaternion.identity;

        if (anim != null)
        {
            anim.Play(hitAnimName);
        }

        Destroy(gameObject, hitDuration);
    }

    void SpawnSplashEffect(Transform hitTarget)
    {
        GameObject fx = Instantiate(gameObject, hitTarget.position, Quaternion.identity);
        Bullet fxBullet = fx.GetComponent<Bullet>();
        if (fxBullet != null)
        {
            fxBullet.isHit = true;
            fxBullet.target = hitTarget;
        }

        Animator fxAnim = fx.GetComponent<Animator>();
        if (fxAnim != null)
        {
            fxAnim.Play(hitAnimName);
        }

        Destroy(fx, hitDuration);
    }

    Transform FindNextTarget()
    {
        float chainRange = 3.5f;
        Vector3 origin = target != null ? target.position : transform.position;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float shortestRange = chainRange;

        for (int i = 0; i < enemies.Length; i++)
        {
            Transform enemyTrans = enemies[i].transform;
            if (hitEnemies.Contains(enemyTrans))
            {
                continue;
            }

            float dist = Vector2.Distance(origin, enemyTrans.position);
            if (dist <= shortestRange)
            {
                shortestRange = dist;
                nearest = enemyTrans;
            }
        }

        return nearest;
    }
}
