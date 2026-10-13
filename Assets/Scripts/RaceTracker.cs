using UnityEngine;
using System.Collections.Generic;

public class RaceTracker : MonoBehaviour
{
    public static RaceTracker Instance { get; private set; }

    [Header("Track Configuration")]
    [SerializeField] private List<Transform> checkpoints = new List<Transform>();
    [SerializeField] private int totalLaps = 3;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Calculates normalized race progress from 0.0 (Start) to 1.0 (Finish Line on Last Lap).
    /// </summary>
    public float GetCarRaceProgress(Transform carTransform, int currentLap, int currentCheckpointIndex)
    {
        if (checkpoints == null || checkpoints.Count == 0) return 0f;

        int totalCheckpoints = checkpoints.Count;

        // Determine current target checkpoint and previous checkpoint
        int targetIndex = currentCheckpointIndex % totalCheckpoints;
        int prevIndex = (targetIndex - 1 + totalCheckpoints) % totalCheckpoints;

        Vector3 prevPos = checkpoints[prevIndex].position;
        Vector3 nextPos = checkpoints[targetIndex].position;

        // Vector representing the track segment line
        Vector3 segmentVector = nextPos - prevPos;
        Vector3 carVector = carTransform.position - prevPos;

        // Project car position onto the segment line (0.0 at prevPos, 1.0 at nextPos)
        float segmentLengthSqr = segmentVector.sqrMagnitude;
        float segmentProgress = 0f;

        if (segmentLengthSqr > 0.001f)
        {
            float dot = Vector3.Dot(carVector, segmentVector);
            segmentProgress = Mathf.Clamp01(dot / segmentLengthSqr);
        }

        // Calculate total progress across laps
        int completedLaps = Mathf.Clamp(currentLap - 1, 0, totalLaps);
        float totalCheckpointsPassed = (completedLaps * totalCheckpoints) + currentCheckpointIndex + segmentProgress;

        float totalTrackCheckpoints = totalLaps * totalCheckpoints;
        return Mathf.Clamp01(totalCheckpointsPassed / totalTrackCheckpoints);
    }

    public List<Transform> GetCheckpoints() => checkpoints;
}