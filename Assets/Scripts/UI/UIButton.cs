using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{
    [FormerlySerializedAs("data")]
    public int saveSlotIndex;

    public Button button;

    public event Action<int> onClick;

    private void Awake()
    {
        GetButton();
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnButtonClicked);

        onClick = null;
    }

    private void OnButtonClicked()
    {
        if (onClick != null)
            onClick(saveSlotIndex);
    }

    public Button GetButton()
    {
        if (button == null)
            button = GetComponent<Button>();

        return button;
    }
}
