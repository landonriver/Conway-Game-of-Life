using System.Text;

public static class CommonUtils
{
    public static string SlashDirectory(this string dir)
    {
        if (dir == null)
            return "";
        if (dir == "")
            return "";

        dir = dir.Replace("\\", "/").Replace("//", "/").Replace("//", "/");

        if (dir[dir.Length - 1] != '/')
            dir += "/";

        return dir;
    }

    public static string ValidFileName(this string name)
    {
        if (string.IsNullOrEmpty(name))
            return string.Empty;

        StringBuilder sb = new StringBuilder(name.Length);
        for (int i = 0; i < name.Length; i++)
        {
            if (name[i] == ':' || name[i] == '*' || name[i] == '?'
                || name[i] == '"' || name[i] == '<' || name[i] == '>'
                || name[i] == '|' || name[i] == '\\' || name[i] == '/'
                || name[i] == '\r' || name[i] == '\n' || name[i] == '\t')
            {
                sb.Append(" ");
            }
            else
            {
                sb.Append(name[i]);
            }
        }

        return sb.ToString().Trim();
    }

}
