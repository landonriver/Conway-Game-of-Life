using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIGame : ManualBehaviour
{
    public Button returnToMenuButton;
    public UISaveSlot uiSaveSlot;
    public UIIterationPanel uiIterationPanel;
    public UITemplatePanel uiTemplatePanel;

    private UIRoot uiRoot;

    protected override void _OnCreate()
    {
        uiSaveSlot._Create();
        uiIterationPanel._Create();
        uiTemplatePanel._Create();
    }

    protected override bool _OnInit()
    {
        uiRoot = data as UIRoot;
        uiSaveSlot._Init(uiRoot);
        uiIterationPanel._Init(uiRoot);
        uiTemplatePanel._Init(uiRoot);
        RefreshSlotButtons();
        return true;
    }

    protected override void _OnFree()
    {
        uiTemplatePanel._Free();
        uiIterationPanel._Free();
        uiSaveSlot._Free();
        uiRoot = null;
    }

    protected override void _OnDestroy()
    {
        uiTemplatePanel._Destroy();
        uiIterationPanel._Destroy();
        uiSaveSlot._Destroy();
    }

    protected override void _OnOpen()
    {
        uiSaveSlot._Open();
        uiIterationPanel._Open();
        uiTemplatePanel._Open();
    }

    protected override void _OnClose()
    {
        uiTemplatePanel._Close();
        uiIterationPanel._Close();
        uiSaveSlot._Close();
    }

    public void SetupForCurrentGame()
    {
        uiIterationPanel.SetupForCurrentGame();
        uiTemplatePanel.SetupForCurrentGame();
    }

    public void RefreshUiState(bool existGame, bool isIterating)
    {
        uiSaveSlot.RefreshUiState(existGame, isIterating);
        uiIterationPanel.RefreshUiState(existGame, isIterating);
        uiTemplatePanel.RefreshUiState(existGame);
    }

    public void RefreshSlotButtons()
    {
        uiSaveSlot.RefreshSlotButtons();
    }

    protected override void _OnRegEvent()
    {
        returnToMenuButton.onClick.AddListener(OnReturnToMenuClicked);
    }

    protected override void _OnUnregEvent()
    {
        returnToMenuButton.onClick.RemoveListener(OnReturnToMenuClicked);
    }

    private void OnReturnToMenuClicked()
    {
        uiRoot.ReturnToMenu();
    }
}
