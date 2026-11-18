using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManagerTut : MonoBehaviour
{
    public static GameManagerTut Instance { get; private set; }

    public enum GameState { Countdown, Tutorial, Gameplay, Finished }
    public GameState currentState { get; private set; } = GameState.Countdown;

    [Header("Track Information")]

    [SerializeField] private TextMeshProUGUI lapText1;
    [SerializeField] private TextMeshProUGUI lapText2;

    [SerializeField] private Canvas raceFinish;
    [SerializeField] private TextMeshProUGUI winnerDisplay;
    [SerializeField] private TextMeshProUGUI countdownDisplay;
    [SerializeField] private Canvas menu;

    [SerializeField] private string homeSceneName;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip countdownTickSound;
    [SerializeField] private AudioClip countdownGoSound;
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioSource raceEndAudioSource;

    [Header("Player Information")]
    [SerializeField] private PlayerTut player1;
    [SerializeField] private PlayerTut player2;

    
    [Header("Tutorial Colliders")]
    [SerializeField] private BoxCollider turnTutCollider;
    [SerializeField] private BoxCollider lapTutCollider;
    [SerializeField] private float turnTriggerDistance = 15f; 
    [SerializeField] private float lapTriggerDistance = 5f;

    [Header("Opening HUD Popup")]
    [SerializeField] private GameObject startMessage;

    [SerializeField] private GameObject corneringHint;

  

    private bool turnTutTriggered = false;
    private bool lapTutTriggered = false;
    
    private bool isMenuOpen = false;

    public int lap1 { get; private set; } = 0;
    public int lap2 { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
            return;
        } else {
            Instance = this;
        }

        // Hide the cornering hint until the turn tutorial starts.
        if (corneringHint != null)
            corneringHint.SetActive(false);

        AudioListener.pause = false;
        raceFinish.enabled = false;
        menu.enabled = false;
        raceEndAudioSource.enabled = false;

        // Exempt background music from global AudioListener pausing
        if (bgmAudioSource != null && raceEndAudioSource != null)
        {
            bgmAudioSource.ignoreListenerPause = true;
            raceEndAudioSource.ignoreListenerPause = true;
        }

        lap1 = 1;
        lap2 = 1;

        if (lapText1 != null) lapText1.SetText("Lap: " + lap1);
        if (lapText2 != null) lapText2.SetText("Lap: " + lap2);
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private IEnumerator Start()
{
    currentState = GameState.Tutorial;
    Pause();

    countdownDisplay.SetText("");
    countdownDisplay.enabled = false;

    if (startMessage != null)
    {
        startMessage.SetActive(true);
        startMessage.transform.SetAsLastSibling();

        // Display the popup before accepting input.
        yield return null;

        yield return WaitUntilSpacePressed();

        startMessage.SetActive(false);
    }

    countdownDisplay.enabled = true;
    yield return CountdownRoutine(3);
}

    public void Update()
    {
        // Toggle Escape Menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isMenuOpen)
            {
                HideMenu();
            }
            else if (currentState != GameState.Finished)
            {
                ShowMenu();
            }
        }

        // Do not process world triggers if menu is open, in countdown, tutorial, or finished
        if (isMenuOpen || currentState != GameState.Gameplay) return;

        // Tutorial trigger checks
        if (!turnTutTriggered)
        {
            if (IsPlayerNearCollider(player1, turnTutCollider) || IsPlayerNearCollider(player2, turnTutCollider))
            {
                turnTutTriggered = true;
                StartCoroutine(TurnTutorialRoutine());
            }
        }

        if (!lapTutTriggered)
        {
            if (IsPlayerNearCollider(player1, lapTutCollider) || IsPlayerNearCollider(player2, lapTutCollider))
            {
                lapTutTriggered = true;
                StartCoroutine(LapTutorialRoutine());
            }
        }
    }

    public void ShowMenu()
    {
        isMenuOpen = true;
        menu.enabled = true;
        AudioListener.pause = true;
        Pause(); // Freezes game time and disables player components
    }

    public void HideMenu()
    {
        menu.enabled = false;
        isMenuOpen = false;
        AudioListener.pause = false;
        
        // ONLY re-enable player movement if we were in actual gameplay prior to pausing!
        if (currentState == GameState.Gameplay)
        {
            Play();
        }
        else
        {
            // If in Countdown or Tutorial, keep player scripts disabled (Pause state), 
            // but keep Time.timeScale = 0 so coroutines can resume waiting properly.
            Time.timeScale = 0f;
            if (player1 != null) player1.enabled = false;
            if (player2 != null) player2.enabled = false;
        }
    }

    private IEnumerator CountdownRoutine(int seconds)
    {
        currentState = GameState.Countdown;
        Pause();

        int count = seconds;
       
        while (count > 0) 
        {
            countdownDisplay.SetText(count.ToString());

            // Play the tick/beep sound for 3, 2, 1
            if (countdownTickSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(countdownTickSound);
            }

            // Pause countdown timer if escape menu is open
            float timer = 0f;
            while (timer < 1f)
            {
                if (!isMenuOpen)
                {
                    timer += Time.unscaledDeltaTime;
                }
                yield return null;
            }

            count--;
        }
       
        countdownDisplay.SetText("GO!");

        // Play the final "GO!" sound
        if (countdownGoSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(countdownGoSound);
        }

        // Pause display hold if escape menu is open
        float goTimer = 0f;
        while (goTimer < 1f)
        {
            if (!isMenuOpen)
            {
                goTimer += Time.unscaledDeltaTime;
            }
            yield return null;
        }

        countdownDisplay.enabled = false;

        currentState = GameState.Gameplay;
        if (!isMenuOpen)
        {
            Play();
            StartCoroutine(TutorialRoutine());

        }
    }

    private IEnumerator LapTutorialRoutine()
    {
        GameState previousState = currentState;
        currentState = GameState.Tutorial;
        Pause();

        player1.showLapTut();
        player2.showLapTut();
        AudioListener.pause = true;

        yield return WaitUntilSpacePressed();

        player1.hideLapTut();
        player2.hideLapTut();
        AudioListener.pause = false;

        currentState = previousState;
        if (!isMenuOpen && currentState == GameState.Gameplay) 
        {
            Play();
        }
    }

    private IEnumerator TurnTutorialRoutine()
    {
        GameState previousState = currentState;
        currentState = GameState.Tutorial;
        Pause();

        player1.showTurningTut();
        player2.showTurningTut();
        if (corneringHint != null)
            corneringHint.SetActive(true);
        AudioListener.pause = true;

        yield return WaitUntilSpacePressed();

        player1.hideTurningTut();
        player2.hideTurningTut();
        if (corneringHint != null)
            corneringHint.SetActive(false);
        AudioListener.pause = false;

        currentState = previousState;
        if (!isMenuOpen && currentState == GameState.Gameplay) 
        {
            Play();
        }
    }

    private IEnumerator TutorialRoutine()
    {
        currentState = GameState.Tutorial;

        // Delay 0.5s (pausing if menu is open)
        yield return WaitRealtime(0.5f);

        Pause();
        AudioListener.pause = true;
        player1.showForwardTut();
        player2.showForwardTut();

        yield return WaitUntilSpacePressed();

        player1.hideForwardTut();
        player2.hideForwardTut();
        AudioListener.pause = false;

        if (!isMenuOpen) Play();


        // Delay 1s before brake tutorial
        yield return WaitRealtime(1.0f);

        Pause();
        player1.showBrakeTut();
        player2.showBrakeTut();
        AudioListener.pause = true;

        yield return WaitUntilSpacePressed();

        player1.hideBrakeTut();
        player2.hideBrakeTut();
        AudioListener.pause = false;

        currentState = GameState.Gameplay;

        if (!isMenuOpen) Play();

    }

    // Helper to delay execution in unscaled time while respecting the menu pause
    private IEnumerator WaitRealtime(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (!isMenuOpen)
            {
                elapsed += Time.unscaledDeltaTime;
            }
            yield return null;
        }
    }

    // Helper coroutine that pauses execution until Spacebar is pressed (ignoring inputs while menu is open)
    private IEnumerator WaitUntilSpacePressed()
    {
        while (true)
        {
            if (!isMenuOpen && Input.GetKeyDown(KeyCode.Space))
            {
                break;
            }
            yield return null;
        }
    }

    private bool IsPlayerNearCollider(PlayerTut player, BoxCollider collider)
    {
        if (player == null || collider == null) return false;

        Vector3 playerPos = player.transform.position;
        Vector3 closestPoint = collider.ClosestPoint(playerPos);
        float distance = Vector3.Distance(playerPos, closestPoint);

        float threshold = (collider == lapTutCollider) ? lapTriggerDistance : turnTriggerDistance;
        return distance <= threshold;
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        if (player1 != null) player1.enabled = false;
        if (player2 != null) player2.enabled = false;
    }

    public void Play()
    {
        if (isMenuOpen) return;

        Time.timeScale = 1f;
        if (player1 != null) player1.enabled = true;
        if (player2 != null) player2.enabled = true;
    }

    public void RaceFinish()
    {
        currentState = GameState.Finished;
        raceFinish.enabled = true;
        raceEndAudioSource.enabled = true;
        bgmAudioSource.enabled = false;
        AudioListener.pause = true;

        Pause();
    }

    public void IncreaseLap(int player)
    {
        if (player == 1)
        {
            if (lap1 < 3)
            {
                lap1++;
                lapText1.SetText("Lap: " + lap1);
                player1.SetLap(lap1);
            }
            else
            {
                winnerDisplay.SetText("Player 1 Wins!");
                RaceFinish();
            }
        }
        else if (player == 2)
        {
            if (lap2 < 3)
            {
                lap2++;
                lapText2.SetText("Lap: " + lap2);
                player2.SetLap(lap2);
            }
            else
            {
                winnerDisplay.SetText("Player 2 Wins!");
                RaceFinish();
            }
        }
    }
    

    public void ReturnHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(homeSceneName);
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}