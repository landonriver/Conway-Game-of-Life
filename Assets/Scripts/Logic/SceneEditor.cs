using UnityEngine;
using UnityEngine.EventSystems;

public class SceneEditor
{
    public static readonly Plane scenePlane = new Plane(Vector3.forward, 0f);

    public GameData gameData;
    public TemplateData selectedTemplate;

    public int activeMouseButton;
    public bool templateBrushMode;
    public bool safeMode;

    public void Init(GameLogic logic)
    {
        gameData = logic.data;
        activeMouseButton = -1;
        templateBrushMode = false;
        safeMode = false;
        selectedTemplate = null;

        if (TemplateData.templates.Length > 0)
            selectedTemplate = TemplateData.templates[0];
    }

    public void Free()
    {
        gameData = null;
        activeMouseButton = -1;
        templateBrushMode = false;
        safeMode = false;
        selectedTemplate = null;
    }

    public bool Update()
    {
        return GetMouseButtonInput();
    }

    public bool HasEditInput()
    {
        if (safeMode)
            return false;

        if (IsPointerOverUI())
            return false;

        if (Input.GetMouseButtonDown(0))
            return true;

        if (Input.GetMouseButtonDown(1))
            return true;

        if (activeMouseButton != -1 && Input.GetMouseButton(activeMouseButton))
            return true;

        return false;
    }

    private bool GetMouseButtonInput()
    {
        if (safeMode)
            return false;

        if (IsPointerOverUI())
        {
            activeMouseButton = -1;
            return false;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (templateBrushMode)
                return PaintTemplateAtCursor();
            else
                return PaintAt(0, true);
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (templateBrushMode && TryGetScenePosition(out int cancelX, out int cancelY))
            {
                SetTemplateBrushMode(false);
                return false;
            }

            return PaintAt(1, false);
        }

        if (activeMouseButton == -1)
            return false;

        if (!Input.GetMouseButton(activeMouseButton))
        {
            activeMouseButton = -1;
            return false;
        }

        if (TryGetScenePosition(out int x, out int y))
        {
            gameData.scene.SetCell(x, y, activeMouseButton == 0);
            return true;
        }

        return false;
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null)
            return false;

        return EventSystem.current.IsPointerOverGameObject();
    }

    private bool PaintAt(int mouseButton, bool alive)
    {
        if (!TryGetScenePosition(out int x, out int y))
            return false;

        activeMouseButton = mouseButton;
        gameData.scene.SetCell(x, y, alive);
        return true;
    }

    private bool PaintTemplateAtCursor()
    {
        if (!TryGetScenePosition(out int x, out int y))
            return false;

        activeMouseButton = -1;
        return PaintTemplate(selectedTemplate, x, y);
    }

    private bool PaintTemplate(TemplateData template, int baseX, int baseY)
    {
        if (template == null || template.cells == null)
            return false;

        bool painted = false;
        for (int fileY = 0; fileY < template.height; fileY++)
        {
            for (int x = 0; x < template.width; x++)
            {
                int templateIndex = fileY * template.width + x;
                if (template.cells[templateIndex] == 0)
                    continue;

                int sceneX = WrapSceneX(baseX + x - template.hotX);
                int sceneY = WrapSceneY(baseY + template.hotY - fileY);

                gameData.scene.SetCell(sceneX, sceneY, true);
                painted = true;
            }
        }

        return painted;
    }

    public int WrapSceneX(int x)
    {
        int width = gameData.scene.width;
        x = x % width;
        if (x < 0)
            x += width;

        return x;
    }

    public int WrapSceneY(int y)
    {
        int height = gameData.scene.height;
        y = y % height;
        if (y < 0)
            y += height;

        return y;
    }

    public bool TryGetScenePosition(out int x, out int y)
    {
        Ray ray = CameraController.gameCamera.ScreenPointToRay(Input.mousePosition);
        if (!scenePlane.Raycast(ray, out float enter))
        {
            x = 0;
            y = 0;
            return false;
        }

        Vector3 worldPosition = ray.origin + ray.direction * enter;
        x = Mathf.FloorToInt(worldPosition.x);
        y = Mathf.FloorToInt(worldPosition.y);
        return gameData.scene.IsInside(x, y);
    }

    public void SetTemplateBrushMode(bool enabled)
    {
        templateBrushMode = enabled && TemplateData.templates.Length > 0;
    }

    public void SetSafeMode(bool enabled)
    {
        safeMode = enabled;
        activeMouseButton = -1;
    }

    public void SetTemplate(int templateIndex)
    {
        if (templateIndex < 0 || templateIndex >= TemplateData.templates.Length)
        {
            selectedTemplate = null;
            return;
        }

        selectedTemplate = TemplateData.templates[templateIndex];
    }

}
