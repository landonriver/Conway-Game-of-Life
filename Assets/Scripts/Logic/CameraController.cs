using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraController
{
    public const float minZoom = 2f;
    public const float panSpeed = 6f;
    public const float zoomStep = 0.15f;

    private const float topReservedScreenRatio = 0.14f;
    private const float bottomReservedScreenRatio = 0.06f;

    public static Camera gameCamera;

    public GameData gameData;
    public List<RaycastResult> uiRaycastResults;
    public Vector3 lastMousePosition;
    public bool isDragging;

    public void Init(GameLogic logic)
    {
        gameData = logic.data;
        gameCamera = Camera.main;
        uiRaycastResults = new List<RaycastResult>();
        isDragging = false;
        lastMousePosition = Vector3.zero;
        SetupCamera();
        ResetCameraView();
    }

    public void Free()
    {
        gameCamera = null;
        gameData = null;
        uiRaycastResults = null;
        isDragging = false;
        lastMousePosition = Vector3.zero;
    }

    public void LateUpdate()
    {
        HandleZoom();
        HandleMouseDrag();
        HandlePan();
        HandleCameraReset();
    }

    private void SetupCamera()
    {
        gameCamera.orthographic = true;
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        gameCamera.backgroundColor = new Color(0.12f, 0.12f, 0.14f, 1f);
    }

    private void HandleZoom()
    {
        if (IsPointerOverCameraBlockingUI())
            return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) < 0.01f)
            return;

        float zoomFactor = 1f - scroll * zoomStep;
        gameCamera.orthographicSize = Mathf.Max(minZoom, gameCamera.orthographicSize * zoomFactor);
    }

    private void HandlePan()
    {
        Vector2 input = Vector2.zero;

        if (Input.GetKey(KeyCode.W))
            input.y += 1f;

        if (Input.GetKey(KeyCode.S))
            input.y -= 1f;

        if (Input.GetKey(KeyCode.A))
            input.x -= 1f;

        if (Input.GetKey(KeyCode.D))
            input.x += 1f;

        if (input.sqrMagnitude <= 0f)
            return;

        float scaledPanSpeed = panSpeed * (gameCamera.orthographicSize * 0.2f) * Time.deltaTime;
        Vector3 delta = input.normalized * scaledPanSpeed;
        gameCamera.transform.position += new Vector3(delta.x, delta.y, 0f);
    }

    private void HandleMouseDrag()
    {
        if (IsPointerOverCameraBlockingUI())
        {
            isDragging = false;
            return;
        }

        if (Input.GetMouseButtonDown(2))
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;
            return;
        }

        if (Input.GetMouseButtonUp(2))
        {
            isDragging = false;
            return;
        }

        if (!isDragging)
            return;

        Vector3 mousePosition = Input.mousePosition;
        Vector3 mouseDelta = mousePosition - lastMousePosition;
        lastMousePosition = mousePosition;

        if (mouseDelta.sqrMagnitude <= 0f)
            return;

        float worldHeight = gameCamera.orthographicSize * 2f;
        float worldWidth = worldHeight * gameCamera.aspect;
        float worldDeltaX = mouseDelta.x * worldWidth / Screen.width;
        float worldDeltaY = mouseDelta.y * worldHeight / Screen.height;

        gameCamera.transform.position -= new Vector3(worldDeltaX, worldDeltaY, 0f);
    }

    private bool IsPointerOverCameraBlockingUI()
    {
        if (EventSystem.current == null)
            return false;

        uiRaycastResults.Clear();

        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = Input.mousePosition;
        EventSystem.current.RaycastAll(pointerEventData, uiRaycastResults);

        for (int i = 0; i < uiRaycastResults.Count; i++)
        {
            GameObject uiObject = uiRaycastResults[i].gameObject;
            if (uiObject == null)
                continue;

            if (uiObject.name == "Blocker")
                continue;

            return true;
        }

        return false;
    }

    private void HandleCameraReset()
    {
        if (Input.GetKeyDown(KeyCode.R))
            ResetCameraView();
    }

    private void ResetCameraView()
    {
        if (gameCamera == null || gameData == null || gameData.scene == null)
            return;

        float verticalSize = gameData.scene.height * 0.5f;
        float horizontalSize = gameData.scene.width * 0.5f / Mathf.Max(gameCamera.aspect, 0.01f);
        float verticalVisibleRatio = 1f - topReservedScreenRatio - bottomReservedScreenRatio;
        float paddedVerticalSize = verticalSize / verticalVisibleRatio;
        float cameraSize = Mathf.Max(horizontalSize, paddedVerticalSize);

        gameCamera.orthographicSize = Mathf.Max(minZoom, cameraSize);

        float sceneCenterY = gameData.scene.height * 0.5f;
        float normalizedOffset = (topReservedScreenRatio - bottomReservedScreenRatio) / verticalVisibleRatio;
        float cameraCenterY = sceneCenterY + gameCamera.orthographicSize * normalizedOffset;
        gameCamera.transform.position = new Vector3(gameData.scene.width * 0.5f, cameraCenterY, -10f);
    }

}
