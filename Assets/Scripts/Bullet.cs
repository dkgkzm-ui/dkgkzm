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



    public void Setup(Transform targetEnemy,int bulletDmg)
    {
        target = targetEnemy;
        dmg = bulletDmg;
        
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
        isHit = true;

        transform.rotation = Quaternion.identity;

        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();//여러명을 때리게 되면 void 멀티 hit

        enemyHealth.TakeDamage(dmg);
        
        if (anim != null)
        {
            anim.Play(hitAnimName);
        }

        
      
        Destroy(gameObject, hitDuration);
    }
}
