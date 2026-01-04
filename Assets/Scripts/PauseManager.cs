// Assets/Scripts/PauseManager.cs

using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI")] 
    [Tooltip("Drag your Pause‐menu Canvas GameObject here (the panel with Game Paused text + buttons).")]
    public GameObject pauseUI;

    [Header("Scenes")]
    [Tooltip("Name of your landing/main menu scene")]
    public string landingSceneName = "LandingPage";

    private bool isPaused = false;

    void Start()
    {
        // Ensure Pause UI is hidden on startup
        pauseUI.SetActive(false);
    }

    /// <summary>
    /// Hook this to your top‐right || button in your main HUD Canvas.
    /// </summary>
    public void OnPauseClicked()
    {
        TogglePause();
    }

    /// <summary>
    /// Hook this to your ▶ (Resume) button inside the Pause UI.
    /// </summary>
    public void OnResumeClicked()
    {
        TogglePause();
    }

    /// <summary>
    /// Hook this to your 🏠 (Home) button inside the Pause UI.
    /// </summary>
    public void OnHomeClicked()
    {
        // Unpause before leaving
        if (isPaused) TogglePause();
        GameObject scoreBoard = GameObject.Find("Scoreboard");
            if (scoreBoard != null)
                Destroy(scoreBoard);
        SceneManager.LoadScene(landingSceneName);
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        pauseUI.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }
}
