using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;


[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    [SerializeField] private TextMeshProUGUI lapText1;

    [SerializeField] private TextMeshProUGUI lapText2;

    [SerializeField] private Canvas startScreen;

    //[SerializeField] private TextMeshProUGUI startButton;
    [SerializeField] private Canvas raceFinish;
    [SerializeField] private TextMeshProUGUI winnerDisplay;



    public int lap1 { get; private set; } = 0;
    public int lap2 { get; private set; } = 0;



    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }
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
        raceFinish.enabled = false;
        startScreen.enabled = true;

    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game is exiting");

    }

    public void StartTutorial()
    {
        StartCoroutine(TutorialRoutine());
    }

    private IEnumerator TutorialRoutine()
    {
        Play(); 

        yield return new WaitForSeconds(0.5f);

        Pause();

        // showing forward tutorial
        player1.showForwardTut();
        player2.showForwardTut();

        // space to continue
        yield return WaitUntilSpacePressed();

        Play();

        // wait 2s before next tut
        yield return new WaitForSeconds(1f);

        Pause();

        // showing brake tutorial
        player1.showBrakeTut();
        player2.showBrakeTut();

        // space to continue
        yield return WaitUntilSpacePressed();

        Play();

        //track if at least one player is near the turn collider (collider 2)
        //do turning tutorials
        
    }

    // Helper coroutine that pauses execution until Spacebar is pressed
    private IEnumerator WaitUntilSpacePressed()
    {
        while (!Input.GetKeyDown(KeyCode.Space))
        {
            yield return null; // Wait for the next frame and check again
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
        raceFinish.enabled = false;
        startScreen.enabled = false;

        lap1 = 1;
        lap2 = 1;
        lapText1.SetText("Lap: " + lap1);
        lapText2.SetText("Lap: " + lap2);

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


   public void ResetGame()
    {
        Play();

        // Reload the currently active scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }


}
