using System.IO;

public class GameData
{
    public GameDesc gameDesc;
    public SceneData scene;

    public void Init()
    {
        gameDesc = GameDesc.CreateDefault();

        scene = new SceneData();
        scene.Init();
    }

    public bool NewGame(GameDesc gameDesc)
    {
        this.gameDesc = gameDesc;

        if (scene == null)
            scene = new SceneData();

        scene.ResizeScene(gameDesc.sceneWidth, gameDesc.sceneHeight);
        scene.CaptureInitialState();

        return true;
    }

    public void Free()
    {
        gameDesc = null;

        if (scene != null)
        {
            scene.Free();
            scene = null;
        }
    }

    public void Export(BinaryWriter w)
    {
        w.Write(0);
        gameDesc.Export(w);
        scene.Export(w);
    }

    public void Import(BinaryReader r)
    {
        r.ReadInt32();

        if (gameDesc == null)
            gameDesc = new GameDesc();

        gameDesc.Import(r);

        if (scene == null)
            scene = new SceneData();

        scene.ResizeScene(gameDesc.sceneWidth, gameDesc.sceneHeight);
        scene.Import(r);
    }
}
