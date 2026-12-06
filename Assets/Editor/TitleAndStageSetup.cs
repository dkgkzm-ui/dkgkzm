using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

public static class TitleAndStageSetup
{
    private const string TitleScenePath = "Assets/Scenes/Title.unity";
    private const string Stage1Path = "Assets/Scenes/Stage1.unity";
    private const string Stage2Path = "Assets/Scenes/Stage2.unity";
    private const string Stage3Path = "Assets/Scenes/Stage3.unity";
    private const string TestMapPath = "Assets/Scenes/TestMap.unity";

    private const string TitleBgPath = "Assets/Ui/Title_BG.png";
    private const string TitleUxmlPath = "Assets/Ui/TitleUI.uxml";
    private const string RetroFramePath = "Assets/Ui/Retrro_Frame.png";
    private const string RetroHandPath = "Assets/Ui/Retro_HandCursor.png";
    private const string KoreanFontPath = "Assets/Ui/Fonts/NotoSerifKR.ttf";

    [MenuItem("Tools/TD Setup/Setup Title Scene & Stage Clear")]
    public static void SetupAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        // 1. Configure Title_BG.png & Retro RPG UI textures as crisp Pixel Art Sprites
        ConfigureTitleBgImport();
        ConfigurePixelUiSprite(RetroFramePath, new Vector4(16f, 16f, 16f, 16f));
        ConfigurePixelUiSprite(RetroHandPath, Vector4.zero);
        AssetDatabase.Refresh();

        // 2. Build Title.unity
        BuildTitleScene();

        // 3. Wire StageClearManager into Stage1, Stage2, Stage3
        SetupStageClearInScene(Stage1Path, "Stage2", "STAGE 1 CLEAR!", "Next: 화산 Stage");
        SetupStageClearInScene(Stage2Path, "Stage3", "STAGE 2 CLEAR!", "Next: 용궁 Stage");
        SetupStageClearInScene(Stage3Path, "", "ALL STAGES CLEAR!", "축하합니다! 모든 스테이지 클리어!");

        // 4. Register scenes in Build Settings in proper order
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        AddBuildSceneIfExists(buildScenes, TitleScenePath);
        AddBuildSceneIfExists(buildScenes, Stage1Path);
        AddBuildSceneIfExists(buildScenes, Stage2Path);
        AddBuildSceneIfExists(buildScenes, Stage3Path);
        AddBuildSceneIfExists(buildScenes, TestMapPath);
        EditorBuildSettings.scenes = buildScenes.ToArray();

        // 5. Open Title.unity so user can immediately press Play
        EditorSceneManager.OpenScene(TitleScenePath, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();

        Debug.Log("[TitleAndStageSetup] Title 씬 생성, Stage1~3 클리어 연결, Build Settings 등록 완료!");
        EditorUtility.DisplayDialog(
            "타이틀 & 스테이지 클리어 세팅 완료!",
            "모든 설정이 자동으로 완료되었습니다!\n\n" +
            "1. Assets/Scenes/Title.unity 생성 (게임 시작 / 설정 / 게임 종료)\n" +
            "2. Stage1 → Stage2 → Stage3 클리어 팝업 및 다음 씬 이동 자동 연결\n" +
            "3. Build Settings 순서 등록 완료 (Title → Stage1 → Stage2 → Stage3)\n\n" +
            "지금 바로 Play 버튼을 눌러 타이틀 화면부터 테스트해 보세요!",
            "확인"
        );
    }

    private static void ConfigureTitleBgImport()
    {
        TextureImporter importer = AssetImporter.GetAtPath(TitleBgPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning($"[TitleAndStageSetup] 배경 이미지를 찾을 수 없습니다: {TitleBgPath}");
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 64f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }

    private static void ConfigurePixelUiSprite(string path, Vector4 border)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.spriteBorder = border;
        importer.SaveAndReimport();
    }

    private static void BuildTitleScene()
    {
        if (File.Exists(TitleScenePath))
        {
            AssetDatabase.DeleteAsset(TitleScenePath);
        }

        // Clone Stage1 to inherit exact URP 2D Camera, Global Light 2D, and PanelRenderer settings
        if (!AssetDatabase.CopyAsset(Stage1Path, TitleScenePath))
        {
            Debug.LogError($"[TitleAndStageSetup] '{Stage1Path}' 복사 실패!");
            return;
        }

        var scene = EditorSceneManager.OpenScene(TitleScenePath, OpenSceneMode.Single);

        // Keep only Main Camera, Global Light 2D, and PanelRenderer
        GameObject[] roots = scene.GetRootGameObjects();
        PanelRenderer panelRenderer = null;

        foreach (GameObject go in roots)
        {
            if (go.GetComponent<Camera>() != null) continue;
            if (go.name.Contains("Light")) continue;

            PanelRenderer pr = go.GetComponent<PanelRenderer>();
            if (pr != null)
            {
                panelRenderer = pr;
                continue;
            }

            Object.DestroyImmediate(go);
        }

        // Assign TitleUI.uxml to PanelRenderer.sourceAsset
        VisualTreeAsset titleUxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(TitleUxmlPath);
        if (panelRenderer != null && titleUxml != null)
        {
            SerializedObject so = new SerializedObject(panelRenderer);
            SerializedProperty sourceProp = so.FindProperty("sourceAsset");
            if (sourceProp != null)
            {
                sourceProp.objectReferenceValue = titleUxml;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(panelRenderer);
            }
        }
        else
        {
            Debug.LogWarning("[TitleAndStageSetup] PanelRenderer 또는 TitleUI.uxml을 찾을 수 없습니다.");
        }

        // Add Title Background Sprite
        Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(TitleBgPath);
        if (bgSprite != null)
        {
            GameObject bgObj = new GameObject("Title_BG");
            bgObj.transform.position = Vector3.zero;
            SpriteRenderer sr = bgObj.AddComponent<SpriteRenderer>();
            sr.sprite = bgSprite;
            sr.sortingOrder = -10;
        }

        // Add TitleManager
        GameObject managerObj = new GameObject("TitleManager");
        TitleManager tm = managerObj.AddComponent<TitleManager>();
        tm.panelRenderer = panelRenderer;
        tm.koreanFont = AssetDatabase.LoadAssetAtPath<Font>(KoreanFontPath);
        tm.firstStageSceneName = "Stage1";

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, TitleScenePath);
    }

    private static void SetupStageClearInScene(string scenePath, string nextScene, string titleText, string subText)
    {
        if (!File.Exists(scenePath))
        {
            Debug.LogWarning($"[TitleAndStageSetup] 씬을 찾을 수 없어 건너뜁니다: {scenePath}");
            return;
        }

        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        StageClearManager manager = Object.FindAnyObjectByType<StageClearManager>();
        if (manager == null)
        {
            GameObject obj = new GameObject("StageClearManager");
            manager = obj.AddComponent<StageClearManager>();
        }

        manager.panelRenderer = Object.FindAnyObjectByType<PanelRenderer>();
        manager.spawner = Object.FindAnyObjectByType<Spawner>();
        manager.nextSceneName = nextScene;
        manager.titleSceneName = "Title";
        manager.firstStageSceneName = "Stage1";
        manager.clearTitleText = titleText;
        manager.clearSubText = subText;
        manager.clearPopupDelay = 0.8f;

        EditorUtility.SetDirty(manager);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static void AddBuildSceneIfExists(List<EditorBuildSettingsScene> list, string path)
    {
        if (File.Exists(path))
        {
            list.Add(new EditorBuildSettingsScene(path, true));
        }
    }
}
