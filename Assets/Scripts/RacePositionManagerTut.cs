using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class RacePositionManagerTut : MonoBehaviour
{
    public static RacePositionManagerTut Instance { get; private set; }

    [System.Serializable]
    public class PlayerProgressData
    {
        public PlayerTut player;
        public float totalProgress;
        public int position; 
    }

    [Header("Registered Racers")]
    [SerializeField] private List<PlayerProgressData> racerDataList = new List<PlayerProgressData>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        RegisterAllPlayersInScene();
    }

    private void Update()
    {
        UpdateRacePositions();
        UpdateUI();
    }

    /// Finds all Player instances active in the current map scene.
    public void RegisterAllPlayersInScene()
    {
        racerDataList.Clear();
        PlayerTut[] activePlayers = Object.FindObjectsByType<PlayerTut>(FindObjectsSortMode.None);

        foreach (PlayerTut p in activePlayers)
        {
            racerDataList.Add(new PlayerProgressData
            {
                player = p,
                totalProgress = 0f,
                position = 1,
            });
        }
    }

    private void UpdateUI()
    {
        foreach (var entry in racerDataList)
        {
            if (entry.player == null) continue;

            string position = GetPlayerPositionFormatted(entry.player);
            entry.player.SetPositionUI(position);
        }
        
    }

    /// Recalculates and orders all players by progress to assign race standings.
    private void UpdateRacePositions()
    {
        if (RaceTracker.Instance == null || racerDataList.Count == 0) return;

        //Calculate live progress for each player
        foreach (var entry in racerDataList)
        {
            if (entry.player == null) continue;

            entry.totalProgress = RaceTracker.Instance.GetCarRaceProgress(
                entry.player.transform,
                entry.player.GetLap(),              
                entry.player.GetCheckpoint()
            );
        }

        // Sort racers descending (highest progress first = 1st place)
        var sortedList = racerDataList.OrderByDescending(r => r.totalProgress).ToList();

        //Assign  ranks
        for (int i = 0; i < sortedList.Count; i++)
        {
            sortedList[i].position = i + 1;
        }
    }

    /// Returns the live race rank for a specific Player.
    public int GetPlayerPosition(PlayerTut player)
    {
        var entry = racerDataList.FirstOrDefault(r => r.player == player);
        return entry != null ? entry.position : -1;
    }

    /// Formats the position into an ordinal text string (e.g. "1st", "2nd", "3rd", "4th").
    public string GetPlayerPositionFormatted(PlayerTut player)
    {
        int pos = GetPlayerPosition(player);
        if (pos <= 0) return "N/A";

        switch (pos % 100)
        {
            case 11:
            case 12:
            case 13:
                return pos + "th";
        }

        return (pos % 10) switch
        {
            1 => pos + "st",
            2 => pos + "nd",
            3 => pos + "rd",
            _ => pos + "th",
        };
    }
}