using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Diagnostics.Tracing;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Countdown, Tutorial, Gameplay, Finished }
    public GameState currentState { get; private set; } = GameState.Countdown;

    [Header("Track Information")]

    [SerializeField] private int trackNumber;

    [SerializeField] private Canvas raceFinish;
    [SerializeField] private TextMeshProUGUI winnerDisplay;
    [SerializeField] private TextMeshProUGUI countdownDisplay;
    [SerializeField] private Canvas menu;
    [SerializeField] private string homeSceneName;
    [SerializeField] private Canvas startMessage;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip countdownTickSound;
    [SerializeField] private AudioClip countdownGoSound;  
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioSource raceEndAudioSource;


    [Header("Player Information")]

    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    [SerializeField] private TextMeshProUGUI lapText1;
    [SerializeField] private TextMeshProUGUI lapText2;


    private bool isMenuOpen = false;

    public int lap1 { get; private set; } = 0;
    public int lap2 { get; private set; } = 0;

    public float RaceTime { get; private set; } = 0f;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
            return;
        } else {
            Instance = this;
        }

        AudioListener.pause = false;
        raceEndAudioSource.enabled = false;
        raceFinish.enabled = false;
        menu.enabled = false;
        countdownDisplay.enabled = false;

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

    private void Start()
    {
        Pause();

        StartCoroutine(showMessage());
    }

    private IEnumerator showMessage()
    {
        AudioListener.pause = true;
        
        if (startMessage != null)
        {
            startMessage.enabled = true;
        }
        
        //wait until continue to start countdown
        yield return WaitUntilSpacePressed();

        startMessage.enabled = false;
        AudioListener.pause = false;
        StartCoroutine(CountdownRoutine(3));

    }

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

        // Tracks race time between Gameplay and Finished (automatically pauses when timeScale is 0)
        RaceTime += Time.deltaTime;
    }

    public void ShowMenu()
    {
        isMenuOpen = true;
        AudioListener.pause = true;
        menu.enabled = true;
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
        countdownDisplay.enabled = true;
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
        }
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

    public void RaceFinish(int winningPlayer)
    {
        currentState = GameState.Finished;
        raceFinish.enabled = true;
        raceEndAudioSource.enabled = true;
        bgmAudioSource.enabled = false;
        AudioListener.pause = true;



        Pause();

        if (LeaderboardEntryUI.Instance != null)
        {
            LeaderboardEntryUI.Instance.CheckRaceResult(winningPlayer, RaceTime);
        }

        LevelData.SetTrackComplete(trackNumber);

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
                winnerDisplay.SetText($"Player 1 Wins!\nTime: {LeaderboardData.FormatTime(RaceTime)}");
                RaceFinish(1);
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
                winnerDisplay.SetText($"Player 2 Wins!\nTime: {LeaderboardData.FormatTime(RaceTime)}");
                RaceFinish(2);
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