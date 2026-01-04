using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionController : MonoBehaviour
{
    [Header("Level Names (Build Settings)")]
    public string scene1Name = "GameScene";
    public string scene2Name = "umScene";
    public string scene3Name = "CitySceneFog";
    public string scene4Name = "umSceneFog";

    public void OnScene1Clicked() => LoadLevel(scene1Name);
    public void OnScene2Clicked() => LoadLevel(scene2Name);
    public void OnScene3Clicked() => LoadLevel(scene3Name);
    public void OnScene4Clicked() => LoadLevel(scene4Name);

    private void LoadLevel(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            Debug.Log($"Level '{name}' not set up yet.");
            return;
        }
        SceneManager.LoadScene(name);
    }
}
