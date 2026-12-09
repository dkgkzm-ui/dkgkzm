using UnityEngine;

public class TowerUpgrade : MonoBehaviour
{
    public int level = 1; //현재레벨
    public int maxLevel = 4; //최대레벨

    //타워 기능 추가용
    public string towerType = "Normal,Magic"; //Magic,Splash,Electric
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
            //LV2 5 3.5f 0.8f
            towerType = "Magic";
            towerAttack.LevelUp(40, 3.5f, 2f, towerType, level);
        }
        if(level == 3)
        {
            //Lv3 6 4.0f 0.6f
            towerType = "Splash";
            towerAttack.LevelUp(7, 4.0f, 0.8f, towerType, level);
        }
        if (level == 4)
        {
            //Lv4 7 4.5f 0.5f
            towerType = "Electric";
            towerAttack.LevelUp(9, 4.5f, 0.7f, towerType, level);
        }
    }
    
    public void UpgradeSplash()
    {
        if(level != 2)
        {
            return;
        }
        level = 3;
        towerType = "Splash";
        towerAttack.LevelUp(6, 4.0f, 0.6f, towerType, level);
    }
    public void UpgradeElectric()
    {
        if (level != 3)
        {
            return;
        }
        level = 4;
        towerType = "Electric";
        towerAttack.LevelUp(7, 4.5f, 0.5f, towerType, level);
    }

}   