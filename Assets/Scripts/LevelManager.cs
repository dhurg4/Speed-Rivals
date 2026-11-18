using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("Buttons matching track order: index 0 = Track 1, index 1 = Track 2, etc.")]
    [SerializeField] private List<Button> trackButtons = new List<Button>();

    [Header("Scenes")]
    [SerializeField] private List<string> tracks = new List<string>();
    [SerializeField] private string homeScreenName;

    private List<bool> trackCompletionStatus = new List<bool>();

    private void Awake()
    {
        InitializeTrackStatuses();
        UpdateAllButtonStates();
    }

    // Loads completion status dynamically for however many tracks are assigned.
    private void InitializeTrackStatuses()
    {
        trackCompletionStatus.Clear();
        for (int i = 0; i < tracks.Count; i++)
        {
            trackCompletionStatus.Add(LevelData.GetTrackComplete(i));
        }
    }

    // Updates button interactability based on whether all prior tracks are finished.
    private void UpdateAllButtonStates()
    {
        for (int i = 0; i < trackButtons.Count; i++)
        {
            if (trackButtons[i] != null)
            {
                trackButtons[i].interactable = ArePreviousTracksCompleted(i);
            }
        }
    }

    // Checks whether all levels strictly before the given zero-based index were completed.
    private bool ArePreviousTracksCompleted(int targetTrackIndex)
    {
        // trackCompletionStatus[0] = true; //TESTING
        // trackCompletionStatus[1] = true; //TESTING

        // First track has no prerequisites
        if (targetTrackIndex == 0) return true;

        for (int i = 0; i < targetTrackIndex; i++)
        {
            if (!trackCompletionStatus[i])
            {
                return false;
            }
        }

        return true;
    }

    // Single method for all track buttons
    public void LoadTrack(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex >= tracks.Count || tracks[trackIndex] == null)
        {
            Debug.LogWarning($"Track at index {trackIndex} is invalid or not assigned.");
            return;
        }

        if (ArePreviousTracksCompleted(trackIndex))
        {
            SceneManager.LoadScene(tracks[trackIndex]);
        }
        else
        {
            Debug.Log($"Track {trackIndex + 1} locked: complete all previous tracks first.");
        }
    }

    public void Cancel()
    {
        if (homeScreenName != null)
        {
            SceneManager.LoadScene(homeScreenName);
        }
    }
}