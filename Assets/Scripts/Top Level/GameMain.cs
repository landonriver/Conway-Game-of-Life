using UnityEngine;

public class GameMain : MonoBehaviour
{
    public static GameMain instance { get; private set; }

    public static GameData data;
    public static GameLogic logic;
    public static GameModel model;

    private void OnEnable()
    {
        instance = this;

        data = new GameData();
        data.Init();
        SetupGameData();

        logic = new GameLogic();
        logic.Init(data);

        model = new GameModel();
        model.Init(logic);
    }

    private void OnDisable()
    {
        if (model != null)
        {
            model.Free();
            model = null;
        }

        if (logic != null)
        {
            logic.Free();
            logic = null;
        }

        if (data != null)
        {
            data.Free();
            data = null;
        }

        instance = null;
    }

    private void FixedUpdate()
    {
        logic.FixedUpdate();
    }
    private void Update()
    {
        logic.Update();
    }

    private void LateUpdate()
    {
        logic.LateUpdate();
        model.LateUpdate();
    }

    public void SaveToSlot(int saveSlotIndex)
    {
        logic.ReadBackCurrentCells();
        GameSave.SaveCurrentGame(GameSave.GetSaveSlotName(saveSlotIndex));
    }
    private void SetupGameData()
    {
        if (LifeGame.GameDesc != null)
        {
            data.NewGame(LifeGame.GameDesc);
        }
        else
        {
            GameSave.LoadSaveGame(GameSave.GetSaveSlotName(LifeGame.SaveSlotIndex));
        }
    }
}
