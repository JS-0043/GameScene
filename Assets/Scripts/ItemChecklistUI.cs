using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ItemChecklistUI : MonoBehaviour
{
    public static ItemChecklistUI Instance { get; private set; }

    [Header("Map each pickup’s itemName to its green tick")]
    public List<string> itemNames;       // e.g. { "Cucumber", "Drumstick", "Peanut", … }
    public List<GameObject> tickMarks;

    public HashSet<string> collectedItems = new HashSet<string>();

    [Header("Victory Scene Settings (copy from ScoreBoardManager)")]
    [Tooltip("Suffix appended to the active level to form the Victory scene name")]
    public string victorySuffix = "_Victory";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        // hide all ticks at start
        foreach (var tick in tickMarks)
            tick.SetActive(false);
    }

    public void MarkItem(string name)
    {
        // find which index this is
        int idx = itemNames.IndexOf(name);
        if (idx < 0 || idx >= tickMarks.Count)
        {
            Debug.LogWarning($"[ChecklistUI] no itemNames entry for '{name}'");
            return;
        }

        // turn on its tick
        tickMarks[idx].SetActive(true);
        collectedItems.Add(name);
        // then check victory
        CheckVictory();
    }

    private void CheckVictory()
    {
        foreach (var tick in tickMarks)
            if (!tick.activeSelf)
                return;

        string lastLevel = ScoreBoardManager.LastLevelName;
        if (string.IsNullOrEmpty(lastLevel))
        {
            lastLevel = SceneManager.GetActiveScene().name;
            Debug.LogWarning("[ChecklistUI] LastLevelName was empty. Falling back to active scene name.");
        }

        string victoryScene = lastLevel + victorySuffix;

        if (Application.CanStreamedLevelBeLoaded(victoryScene))
        {
            SceneManager.LoadScene(victoryScene, LoadSceneMode.Single);
        }
        else
        {
            Debug.LogError($"[ChecklistUI] Cannot load Victory scene '{victoryScene}'. " +
                        "Make sure it’s in your Build Settings and suffix is correct.");
        }
    }
}