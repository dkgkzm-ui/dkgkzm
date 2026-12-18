using UnityEngine;

public class TowerUpgrade : MonoBehaviour
{
    public int level = 1; 
    public int maxLevel = 4; 

   
    public string towerType = "Normal,Magic"; 
    TowerAttack towerAttack; 
    new SpriteRenderer renderer; 



    void Awake()
    {
        towerAttack = GetComponent<TowerAttack>();
        renderer = GetComponent<SpriteRenderer>();
    }

    public void Upgrade()
    {
        if (level >= maxLevel)
        {
            Debug.Log("이미 최대 레벨입니다.");
            return;
        }
      

        level += 1;
        if (level == 2)
        {
         
            towerType = "Magic";
            towerAttack.LevelUp(40, 3.5f, 2f, towerType, level);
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
        towerAttack.LevelUp(9, 4.5f, 0.5f, towerType, level);
    }

}   