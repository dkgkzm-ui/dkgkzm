using UnityEngine;

public class Bullet : MonoBehaviour
{
    int dmg;

    Transform target;

    float moveSpeed = 10.0f;

    
     public void Setup(Transform targetEnemy,int bulletDmg)
    {
        target = targetEnemy;
        dmg = bulletDmg;
    }
  
   
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position,target.position,moveSpeed*Time.deltaTime);
        float distance = Vector2.Distance(transform.position,target.position);
        if(distance< 0.1f)
        {
            Hit();
        }

    }
    void Hit()
    {
        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();//여러명을 때리게 되면 void 멀티 hit
        enemyHealth.TakeDamage(dmg);
        Destroy(gameObject);
    }
}
