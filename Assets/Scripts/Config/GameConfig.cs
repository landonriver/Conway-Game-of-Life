using UnityEngine;
using System;
using System.IO;
using System.Text;

public static class GameConfig
{
    public const string gameName = "Game of Life";

    private static LifeGameConfig lifeGameConfigCache;
    private static string systemDocumentFolderCache;
    private static string gameDocumentFolderCache;
    private static string gameSaveFolderCache;
    private static string gameTemplateFolderCache;

    public static LifeGameConfig lifeGameConfig
    {
        get
        {
            if (lifeGameConfigCache == null)
                lifeGameConfigCache = Resources.Load<LifeGameConfig>("Config/Life Game Config");

            return lifeGameConfigCache;
        }
    }

    public static string systemDocumentFolder
    {
        get
        {
            if (systemDocumentFolderCache == null)
                systemDocumentFolderCache = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments).SlashDirectory();

            return systemDocumentFolderCache;
        }
    }

    public static string gameDocumentFolder
    {
        get
        {
            if (gameDocumentFolderCache == null)
            {
                gameDocumentFolderCache = new StringBuilder(systemDocumentFolder)
                    .Append(gameName.ValidFileName())
                    .Append("/")
                    .ToString();
                Directory.CreateDirectory(gameDocumentFolderCache);
            }

            return gameDocumentFolderCache;
        }
    }

    public static string gameSaveFolder
    {
        get
        {
            if (gameSaveFolderCache == null)
            {
                gameSaveFolderCache = new StringBuilder(gameDocumentFolder)
                    .Append("Save/")
                    .ToString();
                Directory.CreateDirectory(gameSaveFolderCache);
            }

            return gameSaveFolderCache;
        }
    }

    public static string gameTemplateFolder
    {
        get
        {
            if (gameTemplateFolderCache == null)
            {
                gameTemplateFolderCache = new StringBuilder(gameDocumentFolder)
                    .Append("Template/")
                    .ToString();
                Directory.CreateDirectory(gameTemplateFolderCache);
            }

            return gameTemplateFolderCache;
        }
    }
}
