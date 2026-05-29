using UnityEngine;
using UnityEngine.UI;

public class UIIterationPanel : ManualBehaviour
{
    public Button stepButton;
    public Button resetButton;
    public Slider speedSlider;
    public Text speedText;
    public Text generationText;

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
        SetupSpeedSlider();
        return true;
    }

    protected override void _OnFree()
    {
        uiRoot = null;
    }

    public void SetupForCurrentGame()
    {
        SyncSpeedSlider();
        SyncGenerationText();
    }

    public void RefreshUiState(bool existGame, bool isIterating)
    {
        stepButton.interactable = existGame && !isIterating;
        resetButton.interactable = existGame && !isIterating;
        speedSlider.interactable = existGame;

        if (existGame)
        {
            SyncSpeedText();
            SyncGenerationText();
        }
    }

    protected override void _OnRegEvent()
    {
        stepButton.onClick.AddListener(OnStepClicked);
        resetButton.onClick.AddListener(OnResetClicked);
        speedSlider.onValueChanged.AddListener(OnSpeedChanged);
    }

    protected override void _OnUnregEvent()
    {
        stepButton.onClick.RemoveListener(OnStepClicked);
        resetButton.onClick.RemoveListener(OnResetClicked);
        speedSlider.onValueChanged.RemoveListener(OnSpeedChanged);
    }

    private void OnStepClicked()
    {
        gameLogic.RequestSingleGeneration();
    }

    private void OnResetClicked()
    {
        gameLogic.ResetIteration();
    }

    private void OnSpeedChanged(float speedValue)
    {
        if (GameMain.logic == null)
            return;

        int speed = Mathf.RoundToInt(speedValue);
        gameLogic.SetIterationSpeed(speed);
        SyncSpeedText();
    }

    private void SetupSpeedSlider()
    {
        LifeGameConfig config = GameConfig.lifeGameConfig;
        speedSlider.minValue = 0;
        speedSlider.maxValue = config.maxSpeed;
        speedSlider.wholeNumbers = true;
        speedSlider.SetValueWithoutNotify(0);
        SyncSpeedText();
    }

    private void SyncSpeedSlider()
    {
        speedSlider.SetValueWithoutNotify(gameLogic.iterationSpeed);
        SyncSpeedText();
    }

    private void SyncSpeedText()
    {
        int speed = 0;
        if (GameMain.logic != null)
            speed = gameLogic.iterationSpeed;

        speedText.text = "速度:" + speed;
    }

    private void SyncGenerationText()
    {
        if (GameMain.data == null)
            return;

        generationText.text = "Generation:" + GameMain.data.scene.generation;
    }
}
