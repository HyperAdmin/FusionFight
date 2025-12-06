using UnityEngine;

public class RandomNode : NodeMetaData
{
    [Header("Possible Scenes")]
    public string[] sceneOptions;
    public string PickRandomScene()
    {
        if (sceneOptions == null || sceneOptions.Length == 0)
        {
            Debug.LogWarning("⚠️ No scenes assigned to RandomNode!");
            return string.Empty;
        }

        int index = Random.Range(0, sceneOptions.Length);
        return sceneOptions[index];
    }
}
