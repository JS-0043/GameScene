using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class VictoryController : MonoBehaviour
{
    [Header("Build-Settings Scene Names")]
    public string landingSceneName = "LandingPage";

    [Header("Item Checklist (Optional)")]
    public List<string> itemNames;
    public List<GameObject> tickMarks;

    void Start()
    {
        if (ItemChecklistUI.Instance != null)
        {
            foreach (GameObject tick in tickMarks)
                tick.SetActive(false);

            foreach (string picked in ItemChecklistUI.Instance.collectedItems)
            {
                int idx = itemNames.IndexOf(picked);
                if (idx >= 0 && idx < tickMarks.Count)
                    tickMarks[idx].SetActive(true);
            }
        }

        AudioManager.Instance?.PlayVictorySfx();
    }

    public void OnHomeClicked()
    {
        GameObject scoreBoard = GameObject.Find("Scoreboard");
            if (scoreBoard != null)
                Destroy(scoreBoard);
        // ✅ Load landing scene
        SceneManager.LoadScene(landingSceneName);
    }
}
