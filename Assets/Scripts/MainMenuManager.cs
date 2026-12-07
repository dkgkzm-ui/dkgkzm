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
        quitBtn = root.Q<Button>("QuitBtn");

        stage1Btn.clicked += Stage1;
        stage2Btn.clicked += Stage2;
        stage3Btn.clicked += Stage3;
        quitBtn.clicked += Quit;
    }
    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode(); //유니티 플레이모드에서 사용
#else
        Application.Quit(); //빌드 이후 끌 때 사용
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
    void LoadStage(string sceneName)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
    }

   
    void Update()
    {
        
    }
}
