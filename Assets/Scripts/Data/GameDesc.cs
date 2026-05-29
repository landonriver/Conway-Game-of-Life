using System.IO;
public class GameDesc
{
    public int sceneWidth { get; set; }
    public int sceneHeight { get; set; }

    private int lifeGameRule;

    public string lifeGameRuleString
    {
        get
        {
            string lifeGameRuleText = "B";

            for (int i = 0; i <= 8; i++)
            {
                int bit = 1 << i;
                if ((lifeGameBirthRule & bit) != 0)
                    lifeGameRuleText += i.ToString();
            }

            lifeGameRuleText += "/S";

            for (int i = 0; i <= 8; i++)
            {
                int bit = 1 << i;
                if ((lifeGameSurvivalRule & bit) != 0)
                    lifeGameRuleText += i.ToString();
            }

            return lifeGameRuleText;
        }
        set
        {
            lifeGameRule = 0;

            int lifeGameRulePart = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == 'B' || c == 'b')
                {
                    lifeGameRulePart = 1;
                    continue;
                }

                if (c == 'S' || c == 's')
                {
                    lifeGameRulePart = 2;
                    continue;
                }

                if (c < '0' || c > '8')
                    continue;

                int ruleBit = 1 << (c - '0');
                if (lifeGameRulePart == 1)
                    lifeGameRule = lifeGameRule | (ruleBit << 16);
                else if (lifeGameRulePart == 2)
                    lifeGameRule = lifeGameRule | ruleBit;
            }
        }
    }

    public short lifeGameBirthRule
    {
        get
        {
            return (short)(lifeGameRule >> 16);
        }
    }

    public short lifeGameSurvivalRule
    {
        get
        {
            return (short)(lifeGameRule & 0xFFFF);
        }
    }

    public static GameDesc CreateDefault()
    {
        LifeGameConfig config = GameConfig.lifeGameConfig;
        GameDesc desc = new GameDesc();

        desc.sceneWidth = config.defaultWidth;
        desc.sceneHeight = config.defaultHeight;
        desc.lifeGameRuleString = config.defaultLifeRule;
        return desc;
    }

    public bool GetLifeGameBirthBit(int neighborCount)
    {
        if (neighborCount < 0 || neighborCount > 8)
            return false;

        int bit = 1 << neighborCount;   
        return (lifeGameBirthRule & bit) != 0;
    }

    public bool GetLifeGameSurvivalBit(int neighborCount)
    {
        if (neighborCount < 0 || neighborCount > 8)
            return false;

        int bit = 1 << neighborCount;
        return (lifeGameSurvivalRule & bit) != 0;
    }

    public void Export(BinaryWriter w)
    {
        w.Write(0);
        w.Write(sceneWidth);
        w.Write(sceneHeight);
        w.Write(lifeGameRule);
    }

    public void Import(BinaryReader r)
    {
        r.ReadInt32();
        sceneWidth = r.ReadInt32();
        sceneHeight = r.ReadInt32();
        lifeGameRule = r.ReadInt32();
    }
}
