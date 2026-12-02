using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    int maxHP = 10;
    int currentHp = 0;

    //얻어 맞는 메서드
    //죽는 메서드
    void Start()
    {
        currentHp = maxHP;
    }
    public void TakeDamage(int dmg)
    {
        currentHp -= dmg;
        if (currentHp<=0)
        {
            Die();
        }
    }
    void Die()
    {
        Destroy(gameObject);
    }
    
    void Update()
    {
        
    }
}
