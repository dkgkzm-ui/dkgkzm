using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class TitleManager : MonoBehaviour
{
    public const string VolumePrefKey = "MasterVolume";
    public const string SavedStagePrefKey = "SavedStageScene";

    public PanelRenderer panelRenderer;
    public Font koreanFont;
    public string firstStageSceneName = "Stage1";

    Button continueBtn;
    Button startBtn;
    Button settingsBtn;
    Button quitBtn;

    VisualElement handCursor;
    VisualElement settingsOverlay;
    Slider volumeSlider;
    Label volumeValueLabel;
    Toggle fullscreenToggle;
    Button closeSettingsBtn;

    readonly List<Button> menuButtons = new List<Button>();
    int selectedIndex = 1;
    bool hasContinueSave = false;
    bool isSettingsOpen = false;
    float baseCursorRight = -12f;

    void Awake()
    {
        float savedVolume = PlayerPrefs.GetFloat(VolumePrefKey, 1f);
        AudioListener.volume = savedVolume;
    }

    void Start()
    {
        
        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback(BindUI);
        }
    }

    void BindUI(PanelRenderer renderer, VisualElement root, int version)
    {
        // 한글 명조 폰트 런타임 적용 (글자 깨짐 방지)
        if (koreanFont != null)
        {
            root.style.unityFontDefinition = FontDefinition.FromFont(koreanFont);
        }

        continueBtn = root.Q<Button>("ContinueBtn");
        startBtn = root.Q<Button>("StartBtn");
        settingsBtn = root.Q<Button>("SettingsBtn");
        quitBtn = root.Q<Button>("QuitBtn");

        handCursor = root.Q<VisualElement>("hand-cursor");
        settingsOverlay = root.Q<VisualElement>("settings-overlay");
        volumeSlider = root.Q<Slider>("VolumeSlider");
        volumeValueLabel = root.Q<Label>("VolumeValueLabel");
        fullscreenToggle = root.Q<Toggle>("FullscreenToggle");
        closeSettingsBtn = root.Q<Button>("CloseSettingsBtn");

        // 저장된 스테이지가 있는지 확인 (Stage2 / Stage3 도달 시 이어하기 활성화)
        string savedStage = PlayerPrefs.GetString(SavedStagePrefKey, "");
        hasContinueSave = !string.IsNullOrEmpty(savedStage);

        menuButtons.Clear();
        if (continueBtn != null) menuButtons.Add(continueBtn);
        if (startBtn != null) menuButtons.Add(startBtn);
        if (settingsBtn != null) menuButtons.Add(settingsBtn);
        if (quitBtn != null) menuButtons.Add(quitBtn);

        if (continueBtn != null)
        {
            continueBtn.EnableInClassList("retro-item--disabled", !hasContinueSave);
            continueBtn.clicked += OnContinueClicked;
        }
        if (startBtn != null) startBtn.clicked += OnStartClicked;
        if (settingsBtn != null) settingsBtn.clicked += OpenSettings;
        if (quitBtn != null) quitBtn.clicked += OnQuitClicked;
        if (closeSettingsBtn != null) closeSettingsBtn.clicked += CloseSettings;

        // 마우스 호버 시 은색 테두리 & 손가락 포인터 즉시 이동
        for (int i = 0; i < menuButtons.Count; i++)
        {
            int idx = i;
            menuButtons[i].RegisterCallback<PointerEnterEvent>(_ =>
            {
                if (isSettingsOpen) return;
                if (idx == 0 && !hasContinueSave) return;
                SelectMenuIndex(idx);
            });
        }

        // 설정 값 초기화
        float currentVolPercent = Mathf.Round(AudioListener.volume * 100f);
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(currentVolPercent);
            volumeSlider.RegisterValueChangedCallback(evt =>
            {
                float vol = evt.newValue / 100f;
                AudioListener.volume = vol;
                PlayerPrefs.SetFloat(VolumePrefKey, vol);
                PlayerPrefs.Save();
                UpdateVolumeLabel(evt.newValue);
            });
        }
        UpdateVolumeLabel(currentVolPercent);

        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetValueWithoutNotify(Screen.fullScreen);
            fullscreenToggle.RegisterValueChangedCallback(evt =>
            {
                Screen.fullScreen = evt.newValue;
            });
        }

        CloseSettings();

        // 이어하기 세이브가 있으면 0번(이어서 시작한다), 없으면 1번(처음부터 시작한다) 기본 선택
        selectedIndex = hasContinueSave ? 0 : 1;
        SelectMenuIndex(selectedIndex);

        // 레이아웃 계산 직후 손가락 커서 위치 정렬
        root.RegisterCallback<GeometryChangedEvent>(_ => UpdateHandCursorPosition());
    }

    void Update()
    {
        // 흰 장갑 손가락 커서 살짝 까딱거리는 레트로 애니메이션
        if (handCursor != null && !isSettingsOpen)
        {
            float bob = Mathf.Sin(Time.unscaledTime * 7f) * 4f;
            handCursor.style.right = baseCursorRight + bob;
        }

        // 키보드 조작 (ESC로 설정 닫기, ↑↓ 이동, Enter/Space 선택)
        if (isSettingsOpen)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseSettings();
            }
            return;
        }

        if (menuButtons.Count == 0) return;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            MoveSelection(1);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            MoveSelection(-1);
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            ActivateSelectedMenu();
        }
    }

    void MoveSelection(int dir)
    {
        int next = selectedIndex;
        for (int tries = 0; tries < menuButtons.Count; tries++)
        {
            next = (next + dir + menuButtons.Count) % menuButtons.Count;
            if (next == 0 && !hasContinueSave) continue;
            break;
        }
        SelectMenuIndex(next);
    }

    void SelectMenuIndex(int index)
    {
        if (index < 0 || index >= menuButtons.Count) return;
        selectedIndex = index;

        for (int i = 0; i < menuButtons.Count; i++)
        {
            menuButtons[i].EnableInClassList("retro-item--selected", i == selectedIndex);
        }

        UpdateHandCursorPosition();
    }

    void UpdateHandCursorPosition()
    {
        if (handCursor == null || selectedIndex < 0 || selectedIndex >= menuButtons.Count) return;

        Button targetBtn = menuButtons[selectedIndex];
        float btnTop = targetBtn.layout.y;
        float btnHeight = targetBtn.layout.height;

        if (btnHeight > 1f)
        {
            // silver-frame-outer(border 4 + padding 3) + silver-frame-inner(border 2) = 9px 오프셋 반영
            handCursor.style.top = 9f + btnTop + (btnHeight * 0.5f) - 16f;
        }
        else
        {
            handCursor.style.top = 27f + (selectedIndex * 60f) + 12f;
        }
    }

    void ActivateSelectedMenu()
    {
        if (selectedIndex < 0 || selectedIndex >= menuButtons.Count) return;
        Button btn = menuButtons[selectedIndex];
        if (btn == continueBtn) OnContinueClicked();
        else if (btn == startBtn) OnStartClicked();
        else if (btn == settingsBtn) OpenSettings();
        else if (btn == quitBtn) OnQuitClicked();
    }

    void UpdateVolumeLabel(float percent)
    {
        if (volumeValueLabel != null)
        {
            volumeValueLabel.text = $"{Mathf.RoundToInt(percent)}%";
        }
    }

    void OnContinueClicked()
    {
        if (!hasContinueSave) return;
        string savedStage = PlayerPrefs.GetString(SavedStagePrefKey, firstStageSceneName);
        Time.timeScale = 1f;
        SceneManager.LoadScene(savedStage);
    }

    void OnStartClicked()
    {
        PlayerPrefs.SetString(SavedStagePrefKey, firstStageSceneName);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(firstStageSceneName);
    }

    void OpenSettings()
    {
        isSettingsOpen = true;
        if (settingsOverlay != null)
        {
            settingsOverlay.style.display = DisplayStyle.Flex;
        }
    }

    void CloseSettings()
    {
        isSettingsOpen = false;
        if (settingsOverlay != null)
        {
            settingsOverlay.style.display = DisplayStyle.None;
        }
    }

    void OnQuitClicked()
    {
        Debug.Log("게임 종료");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
