using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class LoseController : MonoBehaviour
{
    [Header("Home")]
    public string landingSceneName = "LandingPage";

    [Header("UI")]
    public TMP_Text finalScoreText;

    [Header("Item Checklist")]
    public List<string> itemNames;
    public List<GameObject> tickMarks;

    void Start()
    {
        if (ScoreBoardManager.Instance != null && finalScoreText != null)
        {
            int got   = ScoreBoardManager.Instance.CurrentCount;
            int total = ScoreBoardManager.Instance.totalItems;
            finalScoreText.text = $"{got}/{total}";
        }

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
        AudioManager.Instance?.PlayLoseSfx();
    }

    public void OnHomeClicked()
    {
        GameObject scoreBoard = GameObject.Find("Scoreboard");
            if (scoreBoard != null)
                Destroy(scoreBoard);
        SceneManager.LoadScene(landingSceneName);
    }

    public void OnRetryClicked()
    {
        ItemChecklistUI.Instance?.collectedItems.Clear();
        GameObject scoreBoard = GameObject.Find("Scoreboard");
            if (scoreBoard != null)
                Destroy(scoreBoard);
        SceneManager.LoadScene("umScene");
    }
}
