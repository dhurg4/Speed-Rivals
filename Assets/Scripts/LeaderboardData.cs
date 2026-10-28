using System;
using System.Collections.Generic;
using UnityEngine;

public static class LeaderboardData
{
    private const string PREFS_KEY = "SplitScreen_Top3_Times";
    public const int MAX_ENTRIES = 3;

    [System.Serializable]
    public class Entry
    {
        public string playerName;
        public float timeInSeconds;

        public Entry(string name, float time)
        {
            playerName = name;
            timeInSeconds = time;
        }
    }

    [System.Serializable]
    private class DataWrapper
    {
        public List<Entry> entries = new List<Entry>();
    }

    public static List<Entry> Load()
    {
        if (!PlayerPrefs.HasKey(PREFS_KEY))
        {
            return new List<Entry>();
        }

        string json = PlayerPrefs.GetString(PREFS_KEY);
        DataWrapper wrapper = JsonUtility.FromJson<DataWrapper>(json);
        return wrapper != null ? wrapper.entries : new List<Entry>();
    }

    public static void Save(List<Entry> entries)
    {
        DataWrapper wrapper = new DataWrapper { entries = entries };
        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(PREFS_KEY, json);
        PlayerPrefs.Save();
    }

    public static bool QualifiesForTop3(float raceTime)
    {
        List<Entry> entries = Load();
        if (entries.Count < MAX_ENTRIES) return true;
        return raceTime < entries[MAX_ENTRIES - 1].timeInSeconds;
    }

    public static void AddEntry(string name, float time)
    {
        List<Entry> entries = Load();
        entries.Add(new Entry(name, time));
        entries.Sort((a, b) => a.timeInSeconds.CompareTo(b.timeInSeconds));

        if (entries.Count > MAX_ENTRIES)
        {
            entries.RemoveRange(MAX_ENTRIES, entries.Count - MAX_ENTRIES);
        }

        Save(entries);
    }

    public static string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 100f) % 100f);
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }
}