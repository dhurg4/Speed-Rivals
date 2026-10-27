using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreenManager : MonoBehaviour
{
    
    [SerializeField] private Object tutorialScene;
    [SerializeField] private Object levelScene;

    [SerializeField] private Object leaderboardScene;


    private void Awake()
    {
        Time.timeScale = 1f; 
    }

    // void Start()
    // {
    //     startScreen.enabled = true;
    // }

    public void ViewLeaderboard()
    {
        Debug.Log("Showing Leaderboard...");
        SceneManager.LoadScene(leaderboardScene.name);
    }

    public void StartTutorial()
    {
        if (tutorialScene != null)
        {
            Debug.Log("Loading scene...");
            // startScreen.enabled = false;
            SceneManager.LoadScene(tutorialScene.name);
        }
        else
        {
            Debug.LogError("Tutorial Scene Asset is not assigned in the Inspector!");
        }
    }

    public void StartGame()
    {
        if (levelScene != null)
        {
            // startScreen.enabled = false;
            SceneManager.LoadScene(levelScene.name);
        }
    }
    public void QuitGame()
    {

        //quitting
        Application.Quit();
        Debug.Log("Game is exiting");

    }
}