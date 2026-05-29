using System;
using System.IO;
using System.Text;
using UnityEngine;

public static class GameSave
{
    public const string fileExtension = ".lgs";
    public const int slotCount = 6;

    public static bool SaveCurrentGame(string saveName)
    {
        saveName = saveName.ValidFileName();
        if (string.IsNullOrEmpty(saveName))
            return false;

        string path = GetSavePath(saveName);
        Directory.CreateDirectory(GameConfig.gameSaveFolder);

        try
        {
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            using (BinaryWriter w = new BinaryWriter(fs))
            {
                var gameData = GameMain.data;
                gameData.Export(w);
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return false;
        }
    }

    public static bool LoadSaveGame(string saveName)
    {
        saveName = saveName.ValidFileName();
        if (string.IsNullOrEmpty(saveName))
            return false;

        string path = GetSavePath(saveName);
        if (!File.Exists(path))
            return false;

        try
        {
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (BinaryReader r = new BinaryReader(fs))
            {
                var gameData = GameMain.data;
                gameData.Import(r);
                gameData.scene.CaptureInitialState();
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            return false;
        }
    }

    public static bool SaveExists(string saveName)
    {
        saveName = saveName.ValidFileName();
        if (string.IsNullOrEmpty(saveName))
            return false;

        return File.Exists(GetSavePath(saveName));
    }

    public static bool SlotExists(int saveSlotIndex)
    {
        return IsValidSaveSlotIndex(saveSlotIndex) && SaveExists(GetSaveSlotName(saveSlotIndex));
    }

    public static bool IsValidSaveSlotIndex(int saveSlotIndex)
    {
        return saveSlotIndex >= 1 && saveSlotIndex <= slotCount;
    }

    public static string GetSaveSlotName(int saveSlotIndex)
    {
        return "save" + saveSlotIndex;
    }

    public static string GetSavePath(string saveName)
    {
        return new StringBuilder(GameConfig.gameSaveFolder)
            .Append(saveName.ValidFileName())
            .Append(fileExtension)
            .ToString();
    }
}
