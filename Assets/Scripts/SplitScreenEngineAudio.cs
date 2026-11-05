using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SplitScreenEngineAudio : MonoBehaviour
{
    [Header("Audio Clip")]
    [Tooltip("Assign your engine loop sound effect file here")]
    public AudioClip engineAudioClip;

    [Header("Player Cameras / Viewports")]
    public Transform player1Camera;
    public Transform player2Camera;

    [Header("Engine Pitch Parameters")]
    public Rigidbody carRigidbody;
    public float minPitch = 0.8f;
    public float maxPitch = 2.2f;
    public float topSpeedKmh = 160f;

    [Header("Audio Attenuation")]
    public float minDistance = 2f;
    public float maxDistance = 50f;
    [Range(0f, 1f)] public float maxVolume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Assign the audio clip from the script field if provided
        if (engineAudioClip != null)
        {
            audioSource.clip = engineAudioClip;
        }

        // Force fully 2D so Unity's single AudioListener doesn't conflict
        audioSource.spatialBlend = 0f;
        audioSource.loop = true;

        if (audioSource.clip != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    private void Update()
    {
        UpdateEnginePitch();
        UpdateSplitScreenAttenuation();
    }

    private void UpdateEnginePitch()
    {
        if (carRigidbody == null) return;

        // Compatible across Unity versions
        #if UNITY_6000_0_OR_NEWER
        float speedKmh = carRigidbody.linearVelocity.magnitude * 3.6f;
        #else
        float speedKmh = carRigidbody.velocity.magnitude * 3.6f;
        #endif

        float speedRatio = Mathf.Clamp01(speedKmh / topSpeedKmh);
        audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
    }

    private void UpdateSplitScreenAttenuation()
    {
        if (player1Camera == null || player2Camera == null) return;

        // 1. Calculate distance from this car to each player's viewpoint
        float distP1 = Vector3.Distance(transform.position, player1Camera.position);
        float distP2 = Vector3.Distance(transform.position, player2Camera.position);

        // 2. Compute 0.0 - 1.0 linear falloff factor for each viewport
        float volP1 = 1f - Mathf.Clamp01((distP1 - minDistance) / Mathf.Max(0.01f, maxDistance - minDistance));
        float volP2 = 1f - Mathf.Clamp01((distP2 - minDistance) / Mathf.Max(0.01f, maxDistance - minDistance));

        // 3. Blend volume using Max to avoid doubling when cars are close together
        float targetVolume = Mathf.Max(volP1, volP2) * maxVolume;
        audioSource.volume = targetVolume;

        // 4. Stereo Panning Strategy based on the dominant camera
        Transform dominantCam = (distP1 <= distP2) ? player1Camera : player2Camera;
        Vector3 localDir = dominantCam.InverseTransformPoint(transform.position).normalized;
        audioSource.panStereo = Mathf.Clamp(localDir.x, -0.6f, 0.6f);
    }
}