using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class StageClearManager : MonoBehaviour
{
    public static bool IsClearPanelOpen { get; private set; }

    [Header("References")]
    public PanelRenderer panelRenderer;
    public Spawner spawner;

    [Header("Stage Transition Settings")]
    [Tooltip("다음에 이동할 씬 이름 (마지막 스테이지면 비워두기)")]
    public string nextSceneName = "Stage2";
    public string titleSceneName = "Title";
    public string firstStageSceneName = "Stage1";
    public string clearTitleText = "STAGE CLEAR!";
    public string clearSubText = "All enemies defeated!";
    public float clearPopupDelay = 0.8f;

    VisualElement clearOverlay;
    Label clearTitleLabel;
    Label clearSubLabel;
    Button nextStageBtn;
    Button clearTitleBtn;

    bool stageCleared = false;
    bool clearPopupShown = false;
    float clearTimer = 0f;

    void Awake()
    {
        IsClearPanelOpen = false;
    }

    void OnDestroy()
    {
        IsClearPanelOpen = false;
    }

    void Start()
    {
        if (panelRenderer == null)
        {
            panelRenderer = FindAnyObjectByType<PanelRenderer>();
        }
        if (spawner == null)
        {
            spawner = FindAnyObjectByType<Spawner>();
        }

        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback(BindUI);
        }
    }

    void BindUI(PanelRenderer renderer, VisualElement root, int version)
    {
        clearOverlay = root.Q<VisualElement>("clear-overlay");
        clearTitleLabel = root.Q<Label>("ClearTitleText");
        clearSubLabel = root.Q<Label>("ClearSubText");
        nextStageBtn = root.Q<Button>("NextStageBtn");
        clearTitleBtn = root.Q<Button>("ClearTitleBtn");

        if (clearTitleLabel != null)
        {
            clearTitleLabel.text = clearTitleText;
        }
        if (clearSubLabel != null)
        {
            clearSubLabel.text = clearSubText;
        }

        if (nextStageBtn != null)
        {
            bool hasNextStage = !string.IsNullOrEmpty(nextSceneName);
            nextStageBtn.text = hasNextStage ? "NEXT STAGE" : "PLAY AGAIN";
            nextStageBtn.clicked += OnNextStageClicked;
        }

        if (clearTitleBtn != null)
        {
            clearTitleBtn.clicked += OnTitleClicked;
        }

        if (clearOverlay != null)
        {
            clearOverlay.style.display = clearPopupShown ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    void Update()
    {
        if (clearPopupShown || spawner == null) return;

        if (!stageCleared)
        {
            if (spawner.IsSpawnFinished && GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
            {
                stageCleared = true;
                clearTimer = 0f;
            }
        }
        else
        {
            clearTimer += Time.deltaTime;
            if (clearTimer >= clearPopupDelay)
            {
                ShowClearPanel();
            }
        }
    }

    void ShowClearPanel()
    {
        clearPopupShown = true;
        IsClearPanelOpen = true;

        // 다음 스테이지가 있으면 '이어서 시작한다' 진행도 저장
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            PlayerPrefs.SetString(TitleManager.SavedStagePrefKey, nextSceneName);
            PlayerPrefs.Save();
        }

        if (clearOverlay != null)
        {
            clearOverlay.style.display = DisplayStyle.Flex;
        }
        else
        {
            // UI가 없을 경우에도 안전하게 다음 씬으로 이동
            OnNextStageClicked();
        }
    }

    void OnNextStageClicked()
    {
        IsClearPanelOpen = false;
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(firstStageSceneName);
        }
    }

    void OnTitleClicked()
    {
        IsClearPanelOpen = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
