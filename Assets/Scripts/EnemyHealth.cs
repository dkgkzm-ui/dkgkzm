using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class EnemyHealth : MonoBehaviour
{
    public int maxHP = 10;
    int currentHp = 0;

    public string animPrefix = "slime";
    //얻어 맞는 메서드
    //죽는 메서드
    public float fadeSpeed = 0.5f; 

    bool isDead = false;
    SpriteRenderer sr;
    Animator anim;
    EnemyMove enemyMove;

    void Start()
    {
        currentHp = maxHP;
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        enemyMove = GetComponent<EnemyMove>();
    }
    public void TakeDamage(int dmg)
    {
        if (isDead == true) return;

        currentHp -= dmg;
        if (currentHp<=0)
        {
            Die();
        }
    }
    void Die()
    {
        isDead = true;

        gameObject.tag = "Untagged";

        if(enemyMove != null)
        {
            enemyMove.enabled = false;
        }
        if(anim != null)
        {
            string prefix = enemyMove != null ? enemyMove.animPrefix : "slime";
            anim.Play($"{prefix} die");
        }
    }
    
    
    void Update()
    {
        if(isDead == true)
        {
            Color color = sr.color;
            color.a -= fadeSpeed * Time.deltaTime;
            sr.color = color;
            
            if (color.a <= 0)
            {
                Destroy(gameObject);
            }
        }
        
        
    }
}
