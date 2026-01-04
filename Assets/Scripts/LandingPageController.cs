using UnityEngine;
using UnityEngine.SceneManagement;

public class LandingPageController : MonoBehaviour
{
    public string gameSceneName = "umScene";
    public string settingsSceneName = "SettingPage";
    public string instructionSceneName = "Instructions";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
            Debug.Log("Quit requested");
        }
    }
    public void OnPlayButtonClicked()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnSettingsClicked()
    {
        string current = SceneManager.GetActiveScene().name;

        if (current == SceneManager.GetActiveScene().name && current != settingsSceneName)
            SceneManager.LoadScene(settingsSceneName);
        else if (current == settingsSceneName)
            SceneManager.LoadScene("LandingPage");
    }

    public void OnInstructionClicked()
    {
        string current = SceneManager.GetActiveScene().name;
        if (current == SceneManager.GetActiveScene().name && current != instructionSceneName)
            SceneManager.LoadScene(instructionSceneName);
        else if (current == instructionSceneName)
            SceneManager.LoadScene("LandingPage");
    }
}
