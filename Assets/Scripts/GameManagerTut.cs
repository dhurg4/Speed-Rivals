using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using System.Runtime.Serialization;


[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    [SerializeField] private TextMeshProUGUI lapText1;

    [SerializeField] private TextMeshProUGUI lapText2;


    [SerializeField] private Canvas raceFinish;
    [SerializeField] private TextMeshProUGUI winnerDisplay;
    [SerializeField] private TextMeshProUGUI countdownDisplay;

    [SerializeField] private BoxCollider turnTutCollider;
    [SerializeField] private BoxCollider lapTutCollider;
    [SerializeField] private float turnTriggerDistance = 15f; 
    [SerializeField] private float lapTriggerDistance = 5f;

    [SerializeField] private Object homeScene;


    private bool turnTutTriggered = false;
    private bool lapTutTriggered = false;


    public int lap1 { get; private set; } = 0;
    public int lap2 { get; private set; } = 0;



    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }

        raceFinish.enabled = false;
        

        lap1 = 1;
        lap2 = 1;

        lapText1.SetText("Lap: " + lap1);
        lapText2.SetText("Lap: " + lap2);
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        Debug.Log("Started game");
        StartCoroutine(Countdown(3));

    }


    public void Update()
    {
        // avoid triggering multiple times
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

    // Countdown from: https://discussions.unity.com/t/levelcountdown-before-start-3-2-1-go/563582/2

    private IEnumerator Countdown(int seconds)
    {
        Pause();

        int count = seconds;
       
        while (count > 0) {
           
            string disp = count.ToString();
            countdownDisplay.SetText(disp);
            yield return new WaitForSecondsRealtime(1f);
            count --;
        }
       
        // count down is finished...
        countdownDisplay.SetText("GO!");
        yield return new WaitForSecondsRealtime(1f);
        countdownDisplay.enabled = false;
        Play();
        StartCoroutine(TutorialRoutine());

    }


    private System.Collections.IEnumerator LapTutorialRoutine()
    {
        Pause();

        player1.showLapTut();
        player2.showLapTut();

        // press space to continue
        yield return WaitUntilSpacePressed();

        player1.hideLapTut();
        player2.hideLapTut();

        Play();
    }

    private System.Collections.IEnumerator TurnTutorialRoutine()
    {
        Pause();

        player1.showTurningTut();
        player2.showTurningTut();

        // press space to continue
        yield return WaitUntilSpacePressed();

        player1.hideTurningTut();
        player2.hideTurningTut();

        Play();
    }

    private IEnumerator TutorialRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        Pause();

        // showing forward tutorial
        player1.showForwardTut();
        player2.showForwardTut();

        // space to continue
        yield return WaitUntilSpacePressed();

        // showing brake tutorial
        player1.hideForwardTut();
        player2.hideForwardTut();

        // space to continue
        Play();

        // wait 2s before next tut
        yield return new WaitForSeconds(1f);

        Pause();

        // showing brake tutorial
        player1.showBrakeTut();
        player2.showBrakeTut();

        // space to continue
        yield return WaitUntilSpacePressed();

        player1.hideBrakeTut();
        player2.hideBrakeTut();

        Play();

        //track if at least one player is near the turn collider (collider 1)
        //IN UPDATE!! using TurnTutRoutine()
        
    }

    // Helper coroutine that pauses execution until Spacebar is pressed
    private IEnumerator WaitUntilSpacePressed()
    {
        while (!Input.GetKeyDown(KeyCode.Space))
        {
            yield return null; // Wait for the next frame and check again
        }
    }

    private bool IsPlayerNearCollider(Player player, BoxCollider collider)
    {
        if (player == null || collider == null) return false;

        // Measure distance from the player's position to the closest point on the collider
        Vector3 playerPos = player.transform.position;
        Vector3 closestPoint = collider.ClosestPoint(playerPos);
        float distance = Vector3.Distance(playerPos, closestPoint);

        if (collider == lapTutCollider)
        {
            return distance <= lapTriggerDistance;

        }else
        {
            return distance <= turnTriggerDistance;
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player1.enabled = false;
        player2.enabled = false;
    }

    public void Play()
    {
        Time.timeScale = 1f;
        player1.enabled = true;
        player2.enabled = true;
    }

    public void RaceFinish()
    {
        // startButton.SetActive(true);
        raceFinish.enabled = true;
        Pause();
    }


    public void IncreaseLap(int player)
    {
        if (player == 1)
        {
            if (lap1 == 1)
            {

            }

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
            }else
            {
                winnerDisplay.SetText("Player 2 Wins!");
                RaceFinish();
            }
            
        }
        
    }

    public void ReturnHome()
    {
        SceneManager.LoadScene(homeScene.name);
    }


   public void ResetGame()
    {
        Play();

        // Reload the currently active scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }


}
