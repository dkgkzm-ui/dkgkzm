using UnityEngine;

public class TowerUpgrade : MonoBehaviour
{
    public int level = 1; //현재레벨
    public int maxLevel = 4; //최대레벨

    //타워 기능 추가용
    public string towerType = "Normal"; //Splash,Electric
    TowerAttack towerAttack; //사거리,데미지,공격속도 패러미터
    SpriteRenderer renderer; //모양/색상 패러미터



    void Awake()
    {
        towerAttack = GetComponent<TowerAttack>();
        renderer = GetComponent<SpriteRenderer>();
    }

    public void Upgrade()
    {
        if(level >= maxLevel)
        {
            Debug.Log("이미 최대 레벨입니다.");
            return;
        }
        //LV1 3 3.0f 1.0f
        //LV2 4 3.5f 0.8f
        //LV3 5 4.0f 0.6f

        level += 1;
        if(level == 2)
        {
            //LV2 4 3.5f 0.8f
            towerAttack.LevelUp(5, 3.5f, 0.8f);//폭발하는 패러미터를 추가할 경우 폭발반경추가
           
        }
        if(level == 3)
        {
            //Lv3 5 4.0f 0.6f
            towerAttack.LevelUp(6, 4.0f, 0.6f);
           
        }
        if (level == 4)
        {
            //Lv4 6 4.0f 0.5f
            towerAttack.LevelUp(7, 4.5f, 0.5f);
        }
    }
    
    public void UpgradeSplash()
    {
        if(level != 1)
        {
            return;
        }
        level = 2;
        towerType = "Splash";
        //towerAttack.LevelUp(공격력,공격범위,공격속도,타워타입,레벨);
        renderer.color = Color.red;
    }
    public void UpgradeElectric()
    {
        if (level != 1)
        {
            return;
        }
        level = 2;
        towerType = "Electric";
        //towerAttack.LevelUp(공격력,공격범위,공격속도,타워타입,레벨);
        renderer.color = Color.yellow;
    }

}   