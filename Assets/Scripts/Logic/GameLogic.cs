public class GameLogic
{
    public const int tickPerSecond = 60;

    public GameData data;

    public CameraController cameraController;
    public LifeIterationLogic lifeIterationLogic;
    public SceneEditor sceneEditor;

    public int iterationCounter;
    public int iterationSpeed;
    public bool generationOnceRequested;

    public void Init(GameData data)
    {
        this.data = data;

        cameraController = new CameraController();
        cameraController.Init(this);

        lifeIterationLogic = new LifeIterationLogic();
        lifeIterationLogic.Init(this);

        sceneEditor = new SceneEditor();
        sceneEditor.Init(this);

        iterationCounter = 0;
        iterationSpeed = GameConfig.lifeGameConfig.defaultSpeed;
    }

    public void Free()
    {
        sceneEditor.Free();
        sceneEditor = null;

        lifeIterationLogic.Free();
        lifeIterationLogic = null;

        cameraController.Free();
        cameraController = null;

        data = null;
        iterationCounter = 0;
        iterationSpeed = 0;
        generationOnceRequested = false;
    }

    public void FixedUpdate()
    {
        if (generationOnceRequested)
        {
            LogicOneGeneration();
            return;
        }

        if (iterationSpeed > 0)
        {
            iterationCounter += iterationSpeed;
            while (iterationCounter >= tickPerSecond)
            {
                iterationCounter -= tickPerSecond;
                LogicOneGeneration();
            }
        }
    }

    public void Update()
    {
        if (sceneEditor.HasEditInput())
            lifeIterationLogic.ReadBackCurrentCells();

        bool edited = sceneEditor.Update();
        if (edited)
            lifeIterationLogic.UploadCurrentScene();
    }

    public void LateUpdate()
    {
        cameraController.LateUpdate();
    }

    public void LogicOneGeneration()
    {
        if (generationOnceRequested)
        {
            RunOneGeneration();
            generationOnceRequested = false;
            return;
        }

        if (iterationSpeed > 0)
            RunOneGeneration();
    }

    public void RequestSingleGeneration()
    {
        generationOnceRequested = true;
    }

    public void SetIterationSpeed(int speed)
    {
        if (speed < 0)
            speed = 0;

        if (iterationSpeed > 0 && speed == 0)
            lifeIterationLogic.ReadBackCurrentCells();

        iterationSpeed = speed;
    }

    public void ResetIteration()
    {
        iterationSpeed = 0;
        iterationCounter = 0;
        data.scene.ResetToInitialState();
        lifeIterationLogic.UploadCurrentScene();
    }

    public void ReadBackCurrentCells()
    {
        lifeIterationLogic.ReadBackCurrentCells();
    }

    private void RunOneGeneration()
    {
        lifeIterationLogic.IterateOneGeneration();
        data.scene.generation++;

        if (generationOnceRequested)
            lifeIterationLogic.ReadBackCurrentCells();
    }
}
