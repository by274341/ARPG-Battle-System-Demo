using System.IO;
using UnityEngine;

public static class DataManager
{
    /// <summary>
    /// 获取文件路径（persistentDataPath +_文件名）
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    private static string GetFilePath(string fileName)
    {
        //确保文件名以.json结尾
        if(!fileName.EndsWith(".json"))
        {
            fileName += ".json";
        }

        return Path.Combine(Application.persistentDataPath, fileName);
    }

    /// <summary>
    /// 保存数据到Json文件
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="data"></param>
    /// <param name="fileName"></param>
    public static void SaveData<T>(T data, string fileName)
    {
        string filePath = GetFilePath(fileName);
        string jsonData = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, jsonData, System.Text.Encoding.UTF8);
    }

    /// <summary>
    /// 读取Json文件数据
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public static T LoadData<T>(string fileName) where T : new()
    {
        string filePath = GetFilePath(fileName);

        if(!File.Exists(filePath)) return new T();

        string jsonData = File.ReadAllText(filePath, System.Text.Encoding.UTF8);

        return JsonUtility.FromJson<T>(jsonData);
    }

    /// <summary>
    /// 检查文件是否存在
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public static bool FileExists(string fileName)
    {
        return File.Exists(GetFilePath(fileName));
    }

    /// <summary>
    /// 删除文件
    /// </summary>
    /// <param name="fileName"></param>
    public static void DeleteFile(string fileName)
    {
        string filePath = GetFilePath(fileName);
        if(File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}
