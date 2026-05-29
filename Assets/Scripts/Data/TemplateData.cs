using System;
using System.IO;
using System.Text;

public class TemplateData
{
    public const string fileExtension = ".txt";
    public static string[] templateNames = new string[0];
    public static TemplateData[] templates = new TemplateData[0];

    public int width;
    public int height;
    public int hotX;
    public int hotY;
    public byte[] cells;
    public TemplateData(string cellString)
    {
        this.cellString = cellString;
    }

    public static implicit operator TemplateData(string cellString)
    {
        return new TemplateData(cellString);
    }

    public string cellString
    {
        get
        {
            StringBuilder sb = new StringBuilder();
            for (int y = 0; y < height; y++)
            {
                if (y > 0)
                    sb.Append("\r\n");

                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    if (x == hotX && y == hotY)
                    {
                        if (cells[index] == 1)
                            sb.Append('#');
                        else
                            sb.Append('=');
                    }
                    else
                    {
                        if (cells[index] == 1)
                            sb.Append('*');
                        else
                            sb.Append('-');
                    }
                }
            }

            return sb.ToString();
        }
        set
        {
            GetWidthAndHeight(value);
            cells = new byte[width * height];
            hotX = width / 2;
            hotY = height / 2;
            bool hasHotCell = false;

            int x = 0;
            int y = 0;
            int currentLineWidth = 0;

            for (int i = 0; i < value.Length; i++)
            {
                char cellChar = value[i];
                if (cellChar == '\r')
                    continue;

                if (cellChar == '\n')
                {
                    if (currentLineWidth > 0)
                    {
                        x = 0;
                        y++;
                        currentLineWidth = 0;
                    }

                    continue;
                }

                if (!IsTemplateCellChar(cellChar))
                    continue;

                if (cellChar == '*' || cellChar == '#')
                    cells[y * width + x] = 1;

                if (cellChar == '#' || cellChar == '=')
                {
                    hotX = x;
                    hotY = y;
                    hasHotCell = true;
                }

                x++;
                currentLineWidth++;
            }

            if (!hasHotCell)
            {
                hotX = width / 2;
                hotY = height / 2;
            }
        }
    }

    private void GetWidthAndHeight(string value)
    {
        int maxWidth = 0;
        int currentWidth = 0;
        int lineCount = 0;

        for (int i = 0; i < value.Length; i++)
        {
            char cellChar = value[i];
            if (cellChar == '\r')
                continue;

            if (cellChar == '\n')
            {
                if (currentWidth > 0)
                {
                    lineCount++;

                    if (currentWidth > maxWidth)
                        maxWidth = currentWidth;
                }

                currentWidth = 0;
                continue;
            }

            if (!IsTemplateCellChar(cellChar))
                continue;

            currentWidth++;
        }

        if (currentWidth > 0)
        {
            lineCount++;

            if (currentWidth > maxWidth)
                maxWidth = currentWidth;
        }

        width = maxWidth;
        height = lineCount;
    }

    private bool IsTemplateCellChar(char cellChar)
    {
        if (cellChar == '*')
            return true;

        if (cellChar == '-')
            return true;

        if (cellChar == '#')
            return true;

        if (cellChar == '=')
            return true;

        return false;
    }

    public static void LoadAllTemplates()
    {
        string[] names = GetAllTemplateNames();
        TemplateData[] loadedTemplates = new TemplateData[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            string path = new StringBuilder(GameConfig.gameTemplateFolder).Append(names[i].ValidFileName()).Append(fileExtension).ToString();
            loadedTemplates[i] = File.ReadAllText(path);
        }

        templateNames = names;
        templates = loadedTemplates;
    }

    public static string[] GetAllTemplateNames()
    {
        string[] paths = Directory.GetFiles(GameConfig.gameTemplateFolder, "*" + fileExtension, SearchOption.TopDirectoryOnly);
        string[] templateNames = new string[paths.Length];

        for (int i = 0; i < paths.Length; i++)
            templateNames[i] = Path.GetFileNameWithoutExtension(paths[i]);

        Array.Sort(templateNames, StringComparer.OrdinalIgnoreCase);
        return templateNames;
    }

}
