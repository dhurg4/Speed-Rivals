using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LeaderboardDisplayUI : MonoBehaviour
{
    [Header("Leaderboard Rows (Size: 3)")]
    [SerializeField] private TextMeshProUGUI[] entryRankTexts; // Elements 0, 1, 2
    [SerializeField] private TextMeshProUGUI[] entryNameTexts; // Elements 0, 1, 2
    [SerializeField] private TextMeshProUGUI[] entryTimeTexts; // Elements 0, 1, 2

    private void OnEnable()
    {
        RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        List<LeaderboardData.Entry> entries = LeaderboardData.Load();

        for (int i = 0; i < LeaderboardData.MAX_ENTRIES; i++)
        {
            if (i < entries.Count)
            {
                if (entryRankTexts != null && i < entryRankTexts.Length && entryRankTexts[i] != null)
                    entryRankTexts[i].SetText($"#{i + 1}");

                if (entryNameTexts != null && i < entryNameTexts.Length && entryNameTexts[i] != null)
                    entryNameTexts[i].SetText(entries[i].playerName);

                if (entryTimeTexts != null && i < entryTimeTexts.Length && entryTimeTexts[i] != null)
                    entryTimeTexts[i].SetText(LeaderboardData.FormatTime(entries[i].timeInSeconds));
            }
            else
            {
                if (entryRankTexts != null && i < entryRankTexts.Length && entryRankTexts[i] != null)
                    entryRankTexts[i].SetText($"#{i + 1}");

                if (entryNameTexts != null && i < entryNameTexts.Length && entryNameTexts[i] != null)
                    entryNameTexts[i].SetText("---");

                if (entryTimeTexts != null && i < entryTimeTexts.Length && entryTimeTexts[i] != null)
                    entryTimeTexts[i].SetText("--:--.--");
            }
        }
    }
}