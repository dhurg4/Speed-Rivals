using UnityEngine;
using System.Collections.Generic;

public class TrackManagerTut : MonoBehaviour
{
    [Header("Assign checkpoints in sequence for THIS map")]
    [SerializeField] private List<Collider> mapColliders = new List<Collider>();
    [SerializeField] private Collider lapCollider;

    private void Start()
    {
        // Find all player cars active in the scene
        PlayerTut[] players = Object.FindObjectsByType<PlayerTut>(FindObjectsSortMode.None);

        if (players.Length > 0)
        {
            foreach (PlayerTut player in players)
            {
                player.SetTrackColliders(mapColliders, lapCollider);
            }
            Debug.Log($"TrackManager: Distributed {mapColliders.Count} colliders to {players.Length} player(s).");
        }
        else
        {
            Debug.LogWarning("TrackManager: No Player instances found in the scene.");
        }
    }
}