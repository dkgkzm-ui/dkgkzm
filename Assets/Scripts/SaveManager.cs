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
        string path = GetSavePath();
        Debug.Log(path);
        if (File.Exists(path) == false)
        {
            return 0;
        }
        //파일이 존재하는 경우 여기에 코드를 작성하시오
        return 0;
    }
}
