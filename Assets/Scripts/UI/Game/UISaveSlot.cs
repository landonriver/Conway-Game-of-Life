using UnityEngine;
using UnityEngine.UI;

public class UISaveSlot : ManualBehaviour
{
    public UIButton[] saveSlotButtons = new UIButton[GameSave.slotCount];

    private UIRoot uiRoot;

    protected override bool _OnInit()
    {
        uiRoot = data as UIRoot;

        RefreshSlotButtons();
        return true;
    }

    protected override void _OnFree()
    {
        uiRoot = null;
    }

    public void RefreshUiState(bool existGame, bool isIterating)
    {
        for (int i = 0; i < saveSlotButtons.Length; i++)
            SetButtonInteractable(saveSlotButtons[i], existGame && !isIterating);
    }

    public void RefreshSlotButtons()
    {
        int buttonCount = GameSave.slotCount;
        if (buttonCount > saveSlotButtons.Length)
            buttonCount = saveSlotButtons.Length;

        for (int i = 0; i < buttonCount; i++)
        {
            int saveSlotIndex = i + 1;
            string label = "存档" + saveSlotIndex;
            SetButtonText(saveSlotButtons[i], "保存到" + label);
        }
    }

    protected override void _OnRegEvent()
    {
        for (int i = 0; i < saveSlotButtons.Length; i++)
            saveSlotButtons[i].onClick += OnSaveSlotClicked;
    }

    protected override void _OnUnregEvent()
    {
        for (int i = 0; i < saveSlotButtons.Length; i++)
            saveSlotButtons[i].onClick -= OnSaveSlotClicked;
    }

    private void OnSaveSlotClicked(int saveSlotIndex)
    {
        uiRoot.SaveGame(saveSlotIndex);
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
