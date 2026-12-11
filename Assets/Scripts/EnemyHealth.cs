using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class EnemyHealth : MonoBehaviour
{
    public int maxHP = 10;
    int currentHp = 0;

    Transform hpFill;
    Transform hpBar;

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
        hpBar = transform.Find("HpBar");
        hpFill = transform.Find("HpBar/Fill");  //자식 오브젝트 검색
        UpdateHPBar();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        enemyMove = GetComponent<EnemyMove>();
    }
    public void TakeDamage(int dmg)
    {
        if (isDead == true) return;

        currentHp -= dmg;
        UpdateHPBar();
        if (currentHp<=0)
        {
            Die();
        }
    }
    void Die()
    {
        isDead = true;
        Gamemanager.instance.Kill(20);
       
        

        gameObject.tag = "Untagged";

        if (hpBar != null)
        {
            hpBar.gameObject.SetActive(false);
        }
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
    
    void UpdateHPBar()
    {
        if (hpFill == null) return;
        float percent = (float)currentHp / maxHP;
        hpFill.localScale = new Vector3(percent, hpFill.localScale.y, 1.0f);
        hpFill.localPosition = new Vector3((percent - 1f) * 0.5f, hpFill.localPosition.y, 0);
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
