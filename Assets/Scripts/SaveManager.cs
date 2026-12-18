using UnityEngine;
using System.IO;

public static class SaveManager
{
    static string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, "save.txt");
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
       
        return stage;
#endif
    }
    public static void SaveStage(int stage)
    {
        int currentClear = LoadSave(); 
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
