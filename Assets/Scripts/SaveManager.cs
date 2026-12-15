using UnityEngine;
using System.IO;

public static class SaveManager
{
    static string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, "save.txt");//어디 저장될지 경로를 확인하는 방법이다.
    }
    public static int LoadSave()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return PlayerPrefs.GetInt("ClearedStage", 0);
#else
        string path = GetSavePath();
        Debug.Log(path);
        if (File.Exists(path) == false)
        {
            return 0;
        }
        string text = File.ReadAllText(path);
        int stage = int.Parse(text);
        //파일이 존재하는 경우 여기에 코드를 작성하시오
        return stage;
#endif
    }
    public static void SaveStage(int stage)
    {
        int currentClear = LoadSave(); //기존에 클리어한 값을 받아옴
        if(stage <= currentClear)
        {
            return;
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        PlayerPrefs.SetInt("ClearedStage", stage);
        PlayerPrefs.Save();
#else
        string path = GetSavePath();
        File.WriteAllText(path,stage+"");
#endif
    }
}
