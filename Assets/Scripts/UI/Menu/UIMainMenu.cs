using UnityEngine;
using UnityEngine.UI;

public class UIMainMenu : ManualBehaviour
{
    [SerializeField] public Button newGameButton;
    [SerializeField] public InputField sceneWidthInput;
    [SerializeField] public InputField sceneHeightInput;
    [SerializeField] public UIButton[] loadSlotButtons = new UIButton[GameSave.slotCount];
    [SerializeField] public Button quitButton;

    private readonly bool[] loadSlotExists = new bool[GameSave.slotCount];
    private UIRoot uiRoot;

    protected override bool _OnInit()
    {
        uiRoot = data as UIRoot;
        LifeGameConfig config = GameConfig.lifeGameConfig;

        if (sceneWidthInput != null)
            sceneWidthInput.text = config.defaultWidth.ToString();

        if (sceneHeightInput != null)
            sceneHeightInput.text = config.defaultHeight.ToString();

        RefreshSlotButtons();
        return true;
    }

    protected override void _OnFree()
    {
        uiRoot = null;
    }

    protected override void _OnOpen()
    {
        RefreshSlotButtons();
    }

    public void RefreshUiState(bool existGame, bool isIterating)
    {
        newGameButton.interactable = !existGame && !isIterating;

        int buttonCount = loadSlotButtons.Length;
        if (buttonCount > loadSlotExists.Length)
            buttonCount = loadSlotExists.Length;

        for (int i = 0; i < buttonCount; i++)
            SetButtonInteractable(loadSlotButtons[i], !existGame && loadSlotExists[i]);
    }

    public void RefreshSlotButtons()
    {
        int buttonCount = GameSave.slotCount;
        if (buttonCount > loadSlotButtons.Length)
            buttonCount = loadSlotButtons.Length;

        for (int i = 0; i < buttonCount; i++)
        {
            int saveSlotIndex = i + 1;
            bool exists = GameSave.SlotExists(saveSlotIndex);
            loadSlotExists[i] = exists;

            string label = "存档" + saveSlotIndex;
            string loadButtonText = label + "\n(Empty)";
            if (exists)
                loadButtonText = label;

            SetButtonText(loadSlotButtons[i], loadButtonText);
        }
    }

    protected override void _OnRegEvent()
    {
        newGameButton.onClick.AddListener(OnNewGameClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        for (int i = 0; i < loadSlotButtons.Length; i++)
            loadSlotButtons[i].onClick += OnLoadSlotClicked;
    }

    protected override void _OnUnregEvent()
    {
        newGameButton.onClick.RemoveListener(OnNewGameClicked);
        quitButton.onClick.RemoveListener(OnQuitClicked);

        for (int i = 0; i < loadSlotButtons.Length; i++)
            loadSlotButtons[i].onClick -= OnLoadSlotClicked;
    }

    private void OnNewGameClicked()
    {
        LifeGameConfig config = GameConfig.lifeGameConfig;
        int sceneWidth = config.defaultWidth;
        int sceneHeight = config.defaultHeight;
        int parsedSceneWidth = 0;
        int parsedSceneHeight = 0;

        if (sceneWidthInput != null)
        {
            if (int.TryParse(sceneWidthInput.text, out parsedSceneWidth))
                sceneWidth = parsedSceneWidth;
        }

        if (sceneHeightInput != null)
        {
            if (int.TryParse(sceneHeightInput.text, out parsedSceneHeight))
                sceneHeight = parsedSceneHeight;
        }

        if (sceneWidth < config.minSceneWidth)
            sceneWidth = config.minSceneWidth;

        if (sceneWidth > config.maxSceneWidth)
            sceneWidth = config.maxSceneWidth;

        if (sceneHeight < config.minSceneHeight)
            sceneHeight = config.minSceneHeight;

        if (sceneHeight > config.maxSceneHeight)
            sceneHeight = config.maxSceneHeight;

        GameDesc gameDesc = GameDesc.CreateDefault();
        gameDesc.sceneWidth = sceneWidth;
        gameDesc.sceneHeight = sceneHeight;
        uiRoot.StartNewGame(gameDesc);
    }

    private void OnLoadSlotClicked(int saveSlotIndex)
    {
        uiRoot.LoadGame(saveSlotIndex);
    }

    private void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetButtonText(UIButton uiButton, string text)
    {
        Button button = uiButton.GetButton();
        Text label = button.GetComponentInChildren<Text>(true);
        if (label != null)
            label.text = text;
    }

    private void SetButtonInteractable(UIButton uiButton, bool isInteractable)
    {
        Button button = uiButton.GetButton();
        button.interactable = isInteractable;
    }
}
