using UnityEngine;

public class SceneRenderer
{
    public GameData gameData;
    public LifeIterationLogic lifeIterationLogic;
    public SceneEditor sceneEditor;
    public GameObject displayLifeGameSceneObject;
    public MeshRenderer meshRenderer;
    public Material material;
    public int[] previewCursorCells;
    public ComputeBuffer previewCursorBuffer;

    public void Init(GameLogic logic)
    {
        gameData = logic.data;
        lifeIterationLogic = logic.lifeIterationLogic;
        sceneEditor = logic.sceneEditor;
        SetupCursorBuffer();
        CreateDisplay();
    }

    public void Free()
    {
        gameData = null;
        lifeIterationLogic = null;
        sceneEditor = null;

        if (previewCursorBuffer != null)
        {
            previewCursorBuffer.Release();
            previewCursorBuffer = null;
        }

        previewCursorCells = null;

        if (material != null)
        {
            Object.Destroy(material);
            material = null;
        }

        if (displayLifeGameSceneObject != null)
        {
            Object.Destroy(displayLifeGameSceneObject);
            displayLifeGameSceneObject = null;
        }

        meshRenderer = null;
    }

    public void LateUpdate()
    {
        RefreshCursorCells();
        RefreshMaterial();
    }

    private void SetupCursorBuffer()
    {
        previewCursorCells = new int[gameData.scene.currentCells.Length];
        previewCursorBuffer = new ComputeBuffer(previewCursorCells.Length, sizeof(int), ComputeBufferType.Structured);
        previewCursorBuffer.SetData(previewCursorCells);
    }

    private void CreateDisplay()
    {
        LifeGameConfig config = GameConfig.lifeGameConfig;
            
        displayLifeGameSceneObject = Object.Instantiate(config.lifeGameScenePrefab);
        displayLifeGameSceneObject.name = "Game of Life Scene";
        displayLifeGameSceneObject.transform.position = new Vector3(gameData.scene.width * 0.5f, gameData.scene.height * 0.5f, 0f);
        displayLifeGameSceneObject.transform.localScale = new Vector3(gameData.scene.width, gameData.scene.height, 1f);
        meshRenderer = displayLifeGameSceneObject.GetComponent<MeshRenderer>();


        material = Object.Instantiate(config.sceneMaterial);
        material.SetInt("_Width", gameData.scene.width);
        material.SetInt("_Height", gameData.scene.height);

        meshRenderer.sharedMaterial = material;
    }

    private void RefreshCursorCells()
    {
        if (previewCursorCells == null || previewCursorBuffer == null)
            return;

        System.Array.Clear(previewCursorCells, 0, previewCursorCells.Length);

        if (sceneEditor == null)
        {
            previewCursorBuffer.SetData(previewCursorCells);
            return;
        }

        if (!sceneEditor.templateBrushMode || sceneEditor.safeMode)
        {
            previewCursorBuffer.SetData(previewCursorCells);
            return;
        }

        TemplateData template = sceneEditor.selectedTemplate;
        if (template == null || template.cells == null)
        {
            previewCursorBuffer.SetData(previewCursorCells);
            return;
        }

        if (!sceneEditor.TryGetScenePosition(out int baseX, out int baseY))
        {
            previewCursorBuffer.SetData(previewCursorCells);
            return;
        }

        for (int fileY = 0; fileY < template.height; fileY++)
        {
            for (int x = 0; x < template.width; x++)
            {
                int templateIndex = fileY * template.width + x;
                if (template.cells[templateIndex] == 0)
                    continue;

                int sceneX = sceneEditor.WrapSceneX(baseX + x - template.hotX);
                int sceneY = sceneEditor.WrapSceneY(baseY + template.hotY - fileY);
                int sceneIndex = sceneY * gameData.scene.width + sceneX;
                previewCursorCells[sceneIndex] = 1;
            }
        }

        previewCursorBuffer.SetData(previewCursorCells);
    }

    private void RefreshMaterial()
    {
        if (material == null || lifeIterationLogic == null || previewCursorBuffer == null)
            return;

        material.SetBuffer("_CurrentState", lifeIterationLogic.currentStateBuffer);
        material.SetBuffer("_CursorState", previewCursorBuffer);
    }
}
