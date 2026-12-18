using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public float moveSpeed = 2.0f;

    public GameObject[] WP;   

    int currentIndex = 0; 

    Animator anim;

    string currentAnim = "";

    public string animPrefix = "slime";
    public bool isBoss = false;
    void Start()
    {
        anim = GetComponent<Animator>();
    }



    void Update()
    {
        if (WP == null || currentIndex >= WP.Length) return;

        Vector2 targetPos = WP[currentIndex].transform.position;
        
        float moveX = targetPos.x - transform.position.x;
        float moveY = targetPos.y - transform.position.y;
        
        ChangeDirection(moveX, moveY);


        transform.position = Vector2.MoveTowards(transform.position, WP[currentIndex].transform.position,moveSpeed * Time.deltaTime);//출발지에서 지정 위치까지 움직이는 과정을 프레임 단위로 찍어줌
        
        float distance = Vector2.Distance(transform.position, WP[currentIndex].transform.position);
        if (distance < 0.1f) 
        {
            currentIndex++;
            if (currentIndex>= WP.Length)
            {

                int damage = isBoss ? Gamemanager.instance.life : 1;
                Gamemanager.instance.LoseLife(damage);
                Destroy(gameObject);
            }
        }
        
    }
    void ChangeDirection(float x, float y)
    {
        if (anim == null) return;
       
        if (Mathf.Abs(x) > Mathf.Abs(y))
        {
           
            if (x > 0)
            {
                PlayAnim($"{animPrefix} right");
            }
            else
            {
                PlayAnim($"{animPrefix} left");
            }
        }
        else
        {
           
            if (y > 0)
            {
                PlayAnim($"{animPrefix} up");
            }
            else
            {
                PlayAnim($"{animPrefix} down");
            }
        }
    }
    
    void PlayAnim(string animName)
    {
        
        if (currentAnim == animName) return;
        currentAnim = animName;
        anim.Play(animName);
    }

    public void SetWP(GameObject[]wps)
    {
        WP = wps;
        currentIndex = 1;
    }
}
