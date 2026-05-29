using UnityEngine;

[CreateAssetMenu(fileName = "Life Game Config", menuName = "Config/Life Game Config")]
public class LifeGameConfig : ScriptableObject
{
    [Header("scene")]
    public int defaultWidth = 128;
    public int defaultHeight = 72;
    public int minSceneWidth = 16;
    public int minSceneHeight = 16;
    public int maxSceneWidth = 512;
    public int maxSceneHeight = 512;

    [Header("Rules")]
    public string defaultLifeRule = "B3/S23";

    [Header("Iteration")]
    public int defaultSpeed = 1;
    public int maxSpeed = 120;

    [Header("Visual")]
    public Material sceneMaterial;
    public ComputeShader iterationComputeShader;
    public GameObject lifeGameScenePrefab;
}
