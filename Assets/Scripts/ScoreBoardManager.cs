using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreBoardManager : MonoBehaviour
{
    public static ScoreBoardManager Instance { get; private set; }
    public static string LastLevelName { get; private set; }

    [Header("UI Reference")]
    [Tooltip("Drag in the TextMeshProUGUI component tagged “ScoreText” in each level")]
    public TMP_Text countText;

    [Header("Settings")]
    [Tooltip("Number of items the player needs to collect to win")]
    public int totalItems = 6;

    [Header("Scene Naming")]
    [Tooltip("Suffix appended to the active level scene name to form the Victory scene name")]
    public string victorySuffix = "_Victory";

    public int CurrentCount { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // If this is a gameplay level (not a menu), record it and reset the score
        if (scene.name != "LandingPage" && scene.name != "LevelSelection")
        {
            LastLevelName = scene.name;
            ResetScore();

            // Re-find the on-screen score text in the newly loaded level
            var txtGO = GameObject.FindWithTag("ScoreText");
            countText = txtGO != null ? txtGO.GetComponent<TMP_Text>() : null;

            UpdateUI();
        }
        else
        {
            // Destroy this manager when returning to menus
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Ensure UI is up-to-date
        UpdateUI();
    }

    public void IncrementScore()
    {
        CurrentCount = Mathf.Min(CurrentCount + 1, totalItems);
        UpdateUI();

        if (CurrentCount >= totalItems)
        {
            // Build the Victory scene name from the last level name + suffix
            string victoryScene = LastLevelName + victorySuffix;

            if (Application.CanStreamedLevelBeLoaded(victoryScene))
            {
                SceneManager.LoadScene(victoryScene, LoadSceneMode.Single);
            }
            else
            {
                Debug.LogError($"Cannot load Victory scene “{victoryScene}”. " +
                               "Check that it is added to Build Settings and the suffix is correct.");
            }
        }
    }

    public void ResetScore()
    {
        CurrentCount = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (countText != null)
            countText.text = $"{CurrentCount}/{totalItems}";
    }
}
