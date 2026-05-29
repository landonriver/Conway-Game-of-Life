using UnityEngine;

public class LifeGame : MonoBehaviour
{

    private static LifeGame Instance;

    public static GameMain Game;
    public static GameDesc GameDesc;
    public static int SaveSlotIndex;

    public UIRoot uiRoot;

    [SerializeField] private GameObject gameMainPrefab;

    private void OnEnable()
    {
        Instance = this;
        Application.targetFrameRate = 120;
        StartUIRoot();
    }

    private void OnDisable()
    {
        StopUIRoot();
        Instance = null;
    }

    private void OnDestroy()
    {
        DestroyUIRoot();
    }

    private void Update()
    {
        if (uiRoot != null)
            uiRoot._Update();
    }

    private void LateUpdate()
    {
        if (uiRoot != null)
            uiRoot._LateUpdate();
    }

    private void StartUIRoot()
    {
        if (uiRoot == null)
            return;

        uiRoot._Create();
        uiRoot._Init(null);
        uiRoot._Open();
    }

    private void StopUIRoot()
    {
        if (uiRoot == null)
            return;

        uiRoot._Close();
        uiRoot._Free();
    }

    private void DestroyUIRoot()
    {
        if (uiRoot == null)
            return;

        uiRoot._Destroy();
        uiRoot = null;
    }

    public static void CreateGameMainObject()
    {
        if (Game != null)
            return;

        TemplateData.LoadAllTemplates();
        GameObject go = Object.Instantiate(Instance.gameMainPrefab);
        go.name = Instance.gameMainPrefab.name;
        Game = go.GetComponent<GameMain>();
    }

    private static void DestroyGameMainObject()
    {
        if (Game != null)
        {
            GameObject.Destroy(Game.gameObject);
            Game = null;
            ClearLaunchContext();
        }
    }

    public static void StartGame(GameDesc gameDesc)
    {
        if (Game != null)
            EndGame();

        InitLaunchContext(gameDesc, 0);
        CreateGameMainObject();
    }

    public static void StartGame(int saveSlotIndex)
    {
        if (saveSlotIndex == 0)
        {
            StartGame(GameDesc.CreateDefault());
            return;
        }

        if (!GameSave.SlotExists(saveSlotIndex))
            return;

        if (Game != null)
            EndGame();

        InitLaunchContext(null, saveSlotIndex);
        CreateGameMainObject();
    }

    public static void EndGame()
    {
        if (Game != null)
            DestroyGameMainObject();
        ClearLaunchContext();
    }

    private static void ClearLaunchContext()
    {
        GameDesc = null;
        SaveSlotIndex = -1;
    }

    private static void InitLaunchContext(GameDesc gameDesc, int saveSlotIndex)
    {
        GameDesc = gameDesc;
        LifeGame.SaveSlotIndex = saveSlotIndex;
    }
}
