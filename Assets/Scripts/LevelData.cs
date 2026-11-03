using System.Collections.Generic;
using UnityEngine;

public static class LevelData
{
    // Holds completion status where index corresponds to (trackNumber - 1)
    private static List<bool> trackCompletionList = new List<bool>();

    // Sets completion for a track using 1-based numbering (Track 1 = index 0).
    public static void SetTrackComplete(int trackNumber)
    {
        if (trackNumber < 0)
        {
            Debug.LogWarning($"Invalid track number: {trackNumber}. Track numbers should start from 0.");
            return;
        }

        int index = trackNumber;
        EnsureCapacity(index);
        trackCompletionList[index] = true;
    }

    // Gets completion status for a track (1-based). Returns false if not yet completed or registered.
    public static bool GetTrackComplete(int trackNumber)
    {
        if (trackNumber < 0)
        {
            Debug.LogWarning($"Invalid track number: {trackNumber}. Track numbers should start from 0.");
            return false;
        }

        int index = trackNumber;
        if (index < trackCompletionList.Count)
        {
            return trackCompletionList[index];
        }

        return false;
    }

    // Resets all track completion progress.
    public static void ResetProgress()
    {
        trackCompletionList.Clear();
    }

    // Automatically expands the list with 'false' values if an index beyond current bounds is accessed.
    private static void EnsureCapacity(int targetIndex)
    {
        while (trackCompletionList.Count <= targetIndex)
        {
            trackCompletionList.Add(false);
        }
    }
}