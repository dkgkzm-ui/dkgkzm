using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuManager : MonoBehaviour
{
    public PanelRenderer renderer;

    Button stage1Btn;

    Button stage2Btn;

    Button stage3Btn;

    Button stage4Btn;

    Button stage5Btn;

    Button stage6Btn;

    

    Button quitBtn;
    void Start()
    {
        renderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer,VisualElement root,int Version)
    {
        stage1Btn = root.Q<Button>("Stage1Btn");
        stage2Btn = root.Q<Button>("Stage2Btn");
        stage3Btn = root.Q<Button>("Stage3Btn");
        stage4Btn = root.Q<Button>("Stage4Btn");
        stage5Btn = root.Q<Button>("Stage5Btn");
        stage6Btn = root.Q<Button>("Stage6Btn");
        quitBtn = root.Q<Button>("QuitBtn");

        stage1Btn.clicked += Stage1;
        stage2Btn.clicked += Stage2;
        stage3Btn.clicked += Stage3;
        stage4Btn.clicked += Stage4;
        stage5Btn.clicked += Stage5;
        stage6Btn.clicked += Stage6;
        quitBtn.clicked += Quit;

#if UNITY_WEBGL && !UNITY_EDITOR
        if (quitBtn != null)
        {
            quitBtn.style.display = DisplayStyle.None;
        }
#endif

        int cleared = SaveManager.LoadSave();
        
        if (cleared >= 1)
        {
            stage2Btn.SetEnabled(true);
        }
        else
        {
            stage2Btn.SetEnabled(false);
        }
        if (cleared >= 2)
        {
            stage3Btn.SetEnabled(true);
        }
        else 
        { 
            stage3Btn.SetEnabled(false); 
        }
        if (cleared >= 3)
        {
            stage4Btn.SetEnabled(true);
        }
        else stage4Btn.SetEnabled(false);

        if (cleared >= 4)
        {
            stage5Btn.SetEnabled(true);
        }
        else stage5Btn.SetEnabled(false);
        if(cleared >= 5)
        
        {
           stage6Btn.SetEnabled(true);
        }
        else stage6Btn.SetEnabled(false);









    }
    void Quit()
    {
        //Application.Quit(); //빌드 이후 끌 때 사용
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode(); //유니티 플레이모드에서 사용
#endif
       

    }
    void Stage1()
    {
        LoadStage("Stage1");
    }
    void Stage2()
    {
        LoadStage("Stage2");
    }
    void Stage3()
    {
        LoadStage("Stage3");
    }
    void Stage4()
    {
        LoadStage("Stage4");
    }
    void Stage5()
    {
        LoadStage("Stage5");
    }
    void Stage6()
    {
        LoadStage("Stage6");
    }
    void LoadStage(string sceneName)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
    }

   
    void Update()
    {
        
    }
}
