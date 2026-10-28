using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LeaderboardEntryUI : MonoBehaviour
{
    public static LeaderboardEntryUI Instance { get; private set; }

    [SerializeField] private GameObject inputPanel;
    [SerializeField] private TextMeshProUGUI congratulationsText;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button submitButton;

    private float pendingScoreTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (inputPanel != null) inputPanel.SetActive(false);

        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnSubmit);
        }
    }

    public void CheckRaceResult(int winningPlayer, float raceTime)
    {
        if (LeaderboardData.QualifiesForTop3(raceTime))
        {
            pendingScoreTime = raceTime;

            if (congratulationsText != null)
            {
                congratulationsText.SetText($"Congratulations Player {winningPlayer}!\nYou set a new Top 3 record: {LeaderboardData.FormatTime(raceTime)}");
            }

            if (nameInputField != null)
            {
                nameInputField.text = "";
            }

            if (inputPanel != null) inputPanel.SetActive(true);
        }
    }

    private void OnSubmit()
    {
        string enteredName = nameInputField != null ? nameInputField.text.Trim() : "";
        if (string.IsNullOrEmpty(enteredName))
        {
            enteredName = "Anonymous";
        }

        LeaderboardData.AddEntry(enteredName, pendingScoreTime);

        if (inputPanel != null) inputPanel.SetActive(false);
        if (submitButton != null) submitButton.interactable = false;
    }
}