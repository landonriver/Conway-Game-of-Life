using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITemplatePanel : ManualBehaviour
{
    public Dropdown templateDropdown;
    public Button templateBrushButton;
    public Button safeModeButton;

    private UIRoot uiRoot;

    private GameLogic gameLogic
    {
        get
        {
            return uiRoot.gameLogic;
        }
    }

    protected override bool _OnInit()
    {
        uiRoot = data as UIRoot;
        return true;
    }

    protected override void _OnFree()
    {
        uiRoot = null;
    }

    public void SetupForCurrentGame()
    {
        SetDropdownOptions(templateDropdown, TemplateData.templateNames);

        if (TemplateData.templates.Length > 0)
            gameLogic.sceneEditor.SetTemplate(templateDropdown.value);

        gameLogic.sceneEditor.SetTemplateBrushMode(false);
        gameLogic.sceneEditor.SetSafeMode(false);
        SyncUiText();
    }

    public void RefreshUiState(bool existGame)
    {
        templateDropdown.interactable = existGame && TemplateData.templates.Length > 0;
        templateBrushButton.interactable = existGame && TemplateData.templates.Length > 0;
        safeModeButton.interactable = existGame;

        if (existGame)
            SyncUiText();
    }

    protected override void _OnRegEvent()
    {
        templateDropdown.onValueChanged.AddListener(OnTemplateChanged);
        templateBrushButton.onClick.AddListener(OnTemplateBrushClicked);
        safeModeButton.onClick.AddListener(OnSafeModeClicked);
    }

    protected override void _OnUnregEvent()
    {
        templateDropdown.onValueChanged.RemoveListener(OnTemplateChanged);
        templateBrushButton.onClick.RemoveListener(OnTemplateBrushClicked);
        safeModeButton.onClick.RemoveListener(OnSafeModeClicked);
    }

    private void OnTemplateChanged(int templateIndex)
    {
        gameLogic.sceneEditor.SetTemplate(templateDropdown.value);
    }

    private void OnTemplateBrushClicked()
    {
        if (TemplateData.templates.Length == 0)
        {
            gameLogic.sceneEditor.SetTemplateBrushMode(false);
            SyncUiText();
            return;
        }

        bool templateBrushMode = gameLogic.sceneEditor.templateBrushMode;
        gameLogic.sceneEditor.SetTemplateBrushMode(!templateBrushMode);
        SyncUiText();
    }

    private void OnSafeModeClicked()
    {
        bool safeMode = gameLogic.sceneEditor.safeMode;
        gameLogic.sceneEditor.SetSafeMode(!safeMode);
        SyncUiText();
    }

    private void SetDropdownOptions(Dropdown dropdown, IList<string> labels)
    {
        dropdown.options.Clear();

        for (int i = 0; i < labels.Count; i++)
            dropdown.options.Add(new Dropdown.OptionData(labels[i]));

        dropdown.SetValueWithoutNotify(0);
        dropdown.RefreshShownValue();
    }

    private void SyncUiText()
    {
        string templateBrushText = "模板：关";
        if (gameLogic.sceneEditor.templateBrushMode)
            templateBrushText = "模板：开";

        string safeModeText = "安全模式：关";
        if (gameLogic.sceneEditor.safeMode)
            safeModeText = "安全模式：开";

        SetButtonText(templateBrushButton, templateBrushText);
        SetButtonText(safeModeButton, safeModeText);
    }

    private void SetButtonText(Button button, string text)
    {
        Text label = button.GetComponentInChildren<Text>(true);
        if (label != null)
            label.text = text;
    }
}
