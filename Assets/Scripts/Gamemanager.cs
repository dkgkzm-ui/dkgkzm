using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager instance;
    public PanelRenderer renderer;

    public int gold = 100;

    public int life = 5;

    public int totalEnemies = 11;

    public int remainEnemies = 0;

    public bool isGameOver = false;

    //Ui 요소들

    Label goldText;

    Label lifeText;

    Label enemyText;

    VisualElement resultPanel;

    Label resultText;

    Button restartBtn;

    Button nextBtn;

    Button titleBtn;

    public string nextSceneName = "Stage2";

    public string titleSceneName = "Main Menu";

    public int stageNumber = 1;
    void Awake()
    {
        instance = this;//유니티에서 패턴을 단일화 하는 기법
        remainEnemies = totalEnemies;
        renderer.RegisterUIReloadCallback(OnUIReload);
    }
    void OnUIReload(PanelRenderer renderer,VisualElement root,int version)
    {
        goldText = root.Q<Label>("GoldText");
        lifeText = root.Q<Label>("LifeText");
        enemyText = root.Q<Label>("EnemyText");
        resultPanel = root.Q<VisualElement>("ResultPanel");
        resultText = root.Q<Label>("ResultText");
        restartBtn = root.Q<Button>("RestartBtn");
        nextBtn = root.Q<Button>("NextBtn");
        titleBtn = root.Q<Button>("TitleBtn");

       restartBtn.clicked += RestartGame;
       nextBtn.clicked += LoadNextStage;
       if (titleBtn != null) titleBtn.clicked += LoadTitle;
       
        resultPanel.style.display = DisplayStyle.None;
        UpdateHUD();
    }
    void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void LoadNextStage()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(nextSceneName);
    }
    void LoadTitle()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(titleSceneName);
    }
    void UpdateHUD() //변화가 있을때마다 실행해 줘야 하는 메서드
    {
        goldText.text = "GOLD : " + gold;
        lifeText.text = "LIFE : " + life;
        enemyText.text = remainEnemies + "/" + totalEnemies;
    }

    public bool BuyGold(int price)
    {
        if(gold < price)
        {
            Debug.Log("돈이 부족합니다");
            return false;
        }
        gold -= price;
        UpdateHUD();
        return true;
    }
    public void AddGold(int price)
    {
        gold += price;
        UpdateHUD();
    }
    public void Kill(int reward)
    {
        AddGold(reward);
        remainEnemies -= 1;
        if (remainEnemies <= 0 && life > 0)
        {
            isGameOver = true;
            Time.timeScale = 0; 
            resultText.text = "GameClear!!!";
            resultPanel.style.display = DisplayStyle.Flex;
            if (titleBtn != null)
            {
                titleBtn.style.display = DisplayStyle.Flex;
                titleBtn.BringToFront();
            }
            SaveManager.SaveStage(stageNumber);
          
        }
    }
    public void LoseLife(int amount)
    {
        if(isGameOver == true)
        {
            return;
        }
        life -= amount;//보스 구현시 더 큰 데미지
        if(life < 0)
        {
            life = 0;
        }
        if (life <= 0)
        {
            isGameOver = true;
            Time.timeScale = 0; //Time.deltaTime * Time.TimeScale 이 실제 적용값 0.016 * 1
            resultText.text = "GameOver!!!";
            resultPanel.style.display = DisplayStyle.Flex;
            if (titleBtn != null)
            {
                titleBtn.style.display = DisplayStyle.Flex;
                titleBtn.BringToFront();
            }
        }
        else
        {
            remainEnemies -= 1;
            if (remainEnemies <= 0 && life > 0)
            {
                isGameOver = true;
                Time.timeScale = 0; //Time.deltaTime * Time.TimeScale 이 실제 적용값 0.016 * 1
                resultText.text = "GameClear!!!";
                resultPanel.style.display = DisplayStyle.Flex;
                if (titleBtn != null)
                {
                    titleBtn.style.display = DisplayStyle.Flex;
                    titleBtn.BringToFront();
                }
                //게임 클리어시에는 다음판으로 넘어가는 기능 추가
                SaveManager.SaveStage(stageNumber);
            }
            
        }
        UpdateHUD();
    }
}

