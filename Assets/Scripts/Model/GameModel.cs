public class GameModel
{
    public SceneRenderer sceneRenderer;

    public void Init(GameLogic logic)
    {
        sceneRenderer = new SceneRenderer();
        sceneRenderer.Init(logic);
    }

    public void Free()
    {
        if (sceneRenderer != null)
        {
            sceneRenderer.Free();
            sceneRenderer = null;
        }
    }

    public void LateUpdate()
    {
        sceneRenderer.LateUpdate();
    }
}
