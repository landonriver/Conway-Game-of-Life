using System.IO;
using System;

public class SceneData
{
    public int width;
    public int height;
    public long generation;
    public int[] currentCells;
    public int[] initialCells;
    public bool currentCellsUpdated;

    public int cellCount
    {
        get
        {
            return width * height;
        }
    }

    public void Init()
    {
        width = 128;
        height = 128;
        generation = 0;
        currentCells = new int[width * height];
        initialCells = new int[width * height];
        currentCellsUpdated = true;
    }

    public void ResizeScene(int width, int height)
    {
        this.width = width;
        this.height = height;
        generation = 0;
        currentCells = new int[cellCount];
        initialCells = new int[cellCount];
        currentCellsUpdated = true;
    }

    public void Free()
    {
        width = 0;
        height = 0;
        generation = 0;
        currentCells = null;
        initialCells = null;
        currentCellsUpdated = false;
    }
    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    public void SetCell(int x, int y, bool alive)
    {
        int cellValue = 0;
        if (alive)
            cellValue = 1;

        currentCells[y * width + x] = cellValue;
        currentCellsUpdated = true;
    }

    public void CaptureInitialState()
    {
        Array.Copy(currentCells, initialCells, currentCells.Length);
        currentCellsUpdated = true;
    }

    public void ResetToInitialState()
    {
        Array.Copy(initialCells, currentCells, initialCells.Length);
        generation = 0;
        currentCellsUpdated = true;
    }

    public void Export(BinaryWriter w)
    {
        w.Write(0);
        w.Write(width);
        w.Write(height);
        w.Write(generation);
        for (int i = 0; i < currentCells.Length; i++)
            w.Write(currentCells[i]);

        for (int i = 0; i < initialCells.Length; i++)
            w.Write(initialCells[i]);
        w.Write(currentCellsUpdated);
    }

    public void Import(BinaryReader r)
    {
        r.ReadInt32();
        int w = r.ReadInt32();
        int h = r.ReadInt32();

        generation = r.ReadInt64();

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int cell = r.ReadInt32();
                if (x < width && y < height)
                {
                    int index = y * width + x;
                    currentCells[index] = cell;
                }
            }
        }

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int cell = r.ReadInt32();
                if (x < width && y < height)
                {
                    int index = y * width + x;
                    initialCells[index] = cell;
                }
            }
        }

        currentCellsUpdated = r.ReadBoolean();
    }
}
