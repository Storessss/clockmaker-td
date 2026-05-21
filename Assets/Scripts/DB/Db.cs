using System.IO;
using UnityEngine;

public static class Db
{
    public static string folderPath = Application.persistentDataPath;
    public static string dbName = "watchmakertd.db";
    public static string dbPath = Path.Combine(folderPath, dbName);
}