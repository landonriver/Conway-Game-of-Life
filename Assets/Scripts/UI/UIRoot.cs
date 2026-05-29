using UnityEngine;
using UnityEngine.Serialization;

public class UIRoot : ManualBehaviour
{
    public static UIRoot instance;

    public UIMainMenu uiMainMenu;
    public UIGame uiGame;

    public GameLogic gameLogic
    {
        get
        {
            return GameMain.logic;
        }
    }

    protected override void _OnCreate()
    {
        instance = this;
        uiMainMenu._Create();
        uiGame._Create();
    }

    protected override bool _OnInit()
    {
        uiMainMenu._Init(this);
        uiGame._Init(this);
        return true;
    }

    protected override void _OnFree()
    {
        uiGame._Free();
        uiMainMenu._Free();
    }

    protected override void _OnDestroy()
    {
        uiGame._Destroy();
        uiMainMenu._Destroy();
        instance = null;
    }

    protected override void _OnOpen()
    {
        uiMainMenu._Open();
        uiGame._Close();
        RefreshSlotButtons();
        RefreshUiState();
    }

    protected override void _OnUpdate()
    {
        RefreshUiState();
    }

    public void StartNewGame(GameDesc gameDesc)
    {
        LifeGame.StartGame(gameDesc);
        GameMain.logic.SetIterationSpeed(0);
        SetupInGameUi();
        uiMainMenu._Close();
        uiGame._Open();
        RefreshUiState();
    }

    public void LoadGame(int saveSlotIndex)
    {
        if (!GameSave.SlotExists(saveSlotIndex))
        {
            RefreshSlotButtons();
            return;
        }

        LifeGame.StartGame(saveSlotIndex);
        GameMain.logic.SetIterationSpeed(0);
        SetupInGameUi();
        uiMainMenu._Close();
        uiGame._Open();
        RefreshUiState();
    }

    public void SaveGame(int saveSlotIndex)
    {
        GameMain.instance.SaveToSlot(saveSlotIndex);
        RefreshSlotButtons();
    }

    public void ReturnToMenu()
    {
        LifeGame.EndGame();
        RefreshSlotButtons();
        uiGame._Close();
        uiMainMenu._Open();
        RefreshUiState();
    }

    private void SetupInGameUi()
    {
        uiGame.SetupForCurrentGame();
    }

    public void RefreshSlotButtons()
    {
        uiMainMenu.RefreshSlotButtons();
        uiGame.RefreshSlotButtons();
    }

    private void RefreshUiState()
    {
        bool existGame = GameMain.instance != null && GameMain.data != null;
        bool isIterating = false;
        if (existGame)
            isIterating = gameLogic.iterationSpeed > 0;

        uiMainMenu.RefreshUiState(existGame, isIterating);
        uiGame.RefreshUiState(existGame, isIterating);
    }
}
