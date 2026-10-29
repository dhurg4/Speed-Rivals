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

    /// Calculates normalized race progress from 0.0 (Start) to 1.0 (Finish Line on Last Lap).
    public float GetCarRaceProgress(Transform carTransform, int currentLap, int currentPassedCheckpoint)
    {
        if (checkpoints == null || checkpoints.Count == 0) return 0f;

        int totalCheckpoints = checkpoints.Count;

        // fromIndex: checkpoint just cleared (0 to totalCheckpoints - 1)
        // toIndex: next upcoming checkpoint
        int fromIndex = currentPassedCheckpoint % totalCheckpoints;
        int toIndex = (fromIndex + 1) % totalCheckpoints;

        Vector3 prevPos = checkpoints[fromIndex].position;
        Vector3 nextPos = checkpoints[toIndex].position;

        Vector3 segmentVector = nextPos - prevPos;
        Vector3 carVector = carTransform.position - prevPos;

        float segmentLengthSqr = segmentVector.sqrMagnitude;
        float segmentProgress = 0f;

        // Guard against divide-by-zero if two checkpoints are at the same position
        if (segmentLengthSqr > 0.001f)
        {
            float dot = Vector3.Dot(carVector, segmentVector);
            segmentProgress = Mathf.Clamp01(dot / segmentLengthSqr);
        }

        // Number of fully completed laps (Lap 1 = 0 completed laps)
        int completedLaps = Mathf.Clamp(currentLap - 1, 0, totalLaps);

        // Total checkpoints cleared + sub-checkpoint distance along current segment
        float totalCheckpointsPassed = (completedLaps * totalCheckpoints) + fromIndex + segmentProgress;

        float totalTrackCheckpoints = totalLaps * totalCheckpoints;
        Debug.Log($"fromIndex: {fromIndex} ({checkpoints[fromIndex].name}), toIndex: {toIndex} ({checkpoints[toIndex].name}), segmentProgress: {segmentProgress}, carPos: {carTransform.position}");
        return Mathf.Clamp01(totalCheckpointsPassed / totalTrackCheckpoints);
    }

    public List<Transform> GetCheckpoints() => checkpoints;
}