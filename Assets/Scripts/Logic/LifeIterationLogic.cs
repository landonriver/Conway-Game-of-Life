using UnityEngine;

public class LifeIterationLogic
{
    public GameData gameData;
    public SceneData sceneData;
    public ComputeShader computeShader;
    public ComputeBuffer currentStateBuffer;
    public ComputeBuffer tempStateBuffer;
    public int iterationKernelIndex;
    public int copyTempStateToCurrentStateKernelIndex;
    public uint threadGroupSizeX;
    public uint threadGroupSizeY;
    public uint threadGroupSizeZ;

    public void Init(GameLogic logic)
    {
        gameData = logic.data;
        sceneData = gameData.scene;
        SetupGPUIterationResources();
        UploadCurrentScene();
    }

    public void Free()
    {
        if (currentStateBuffer != null)
        {
            currentStateBuffer.Release();
            currentStateBuffer = null;
        }

        if (tempStateBuffer != null)
        {
            tempStateBuffer.Release();
            tempStateBuffer = null;
        }

        computeShader = null;
        sceneData = null;
        gameData = null;
        iterationKernelIndex = 0;
        copyTempStateToCurrentStateKernelIndex = 0;
        threadGroupSizeX = 0;
        threadGroupSizeY = 0;
        threadGroupSizeZ = 0;
    }

    public void IterateOneGeneration()
    {
        computeShader.SetBuffer(iterationKernelIndex, "_CurrentState", currentStateBuffer);
        computeShader.SetBuffer(iterationKernelIndex, "_TempState", tempStateBuffer);

        if (sceneData.width <= 0 || sceneData.height <= 0)
            return;

        int groupsX = (sceneData.width - 1) / (int)threadGroupSizeX + 1;
        int groupsY = (sceneData.height - 1) / (int)threadGroupSizeY + 1;

        computeShader.Dispatch(iterationKernelIndex, groupsX, groupsY, 1);

        computeShader.SetBuffer(copyTempStateToCurrentStateKernelIndex, "_CurrentState", currentStateBuffer);
        computeShader.SetBuffer(copyTempStateToCurrentStateKernelIndex, "_TempState", tempStateBuffer);
        computeShader.Dispatch(copyTempStateToCurrentStateKernelIndex, groupsX, groupsY, 1);
        sceneData.currentCellsUpdated = false;
    }

    public void UploadCurrentScene()
    {
        if (currentStateBuffer == null || tempStateBuffer == null)
            return;

        currentStateBuffer.SetData(sceneData.currentCells);
        tempStateBuffer.SetData(sceneData.currentCells);
        sceneData.currentCellsUpdated = true;
    }

    private void SetupGPUIterationResources()
    {
        LifeGameConfig config = GameConfig.lifeGameConfig;
        computeShader = config.iterationComputeShader;

        iterationKernelIndex = computeShader.FindKernel("CSMain");
        copyTempStateToCurrentStateKernelIndex = computeShader.FindKernel("CopyTempStateToCurrentState");
        computeShader.GetKernelThreadGroupSizes(iterationKernelIndex, out threadGroupSizeX, out threadGroupSizeY, out threadGroupSizeZ);
        computeShader.SetInt("_BirthRule", gameData.gameDesc.lifeGameBirthRule);
        computeShader.SetInt("_SurvivalRule", gameData.gameDesc.lifeGameSurvivalRule);
        computeShader.SetInt("_Width", sceneData.width);
        computeShader.SetInt("_Height", sceneData.height);

        currentStateBuffer = new ComputeBuffer(sceneData.currentCells.Length, sizeof(int), ComputeBufferType.Structured);
        tempStateBuffer = new ComputeBuffer(sceneData.currentCells.Length, sizeof(int), ComputeBufferType.Structured);
    }

    public void ReadBackCurrentCells()
    {
        if (sceneData.currentCellsUpdated)
            return;

        if (currentStateBuffer == null)
            return;

        currentStateBuffer.GetData(sceneData.currentCells);
        sceneData.currentCellsUpdated = true;
    }

}
