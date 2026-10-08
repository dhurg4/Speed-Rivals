using UnityEngine;
using TMPro;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player1;
    [SerializeField] private Player player2;

    [SerializeField] private TextMeshProUGUI lapText1;

    [SerializeField] private TextMeshProUGUI lapText2;

    // [SerializeField] private GameObject startButton;
    // [SerializeField] private GameObject raceFinish;


    public int lap { get; private set; } = 0;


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
        Play(); //CHANGE TO PAUSE
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player1.enabled = false;
        player2.enabled = false;
    }

    public void Play()
    {
        lap = 1;
        lapText1.SetText("Lap: " + lap);
        lapText2.SetText("Lap: " + lap);

        // startButton.SetActive(false);
        // raceFinish.SetActive(false);

        Time.timeScale = 1f;
        player1.enabled = true;
        player2.enabled = true;
    }

    public void RaceFinish()
    {
        // startButton.SetActive(true);
        // raceFinish.SetActive(true);

        Pause();
    }


    public void IncreaseLap(int player)
    {
        if(lap < 3)
        {
            lap++;
            if (player == 1)
            {
                lapText1.SetText("Lap: " + lap);
            }else
            {
                lapText2.SetText("Lap: " + lap);
            }
            
        }else
        {
            if (player == 1)
            {
                lapText1.SetText("Lap: " + lap);
                Debug.Log("Race finished!");
                Pause();
            }else
            {
                lapText2.SetText("Lap: " + lap);
                Debug.Log("Race finished!");
                Pause();

            }
        }
        
    }

}
