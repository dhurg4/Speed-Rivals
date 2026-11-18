using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreenManager : MonoBehaviour
{
    
    [SerializeField] private string tutorialSceneName;
    [SerializeField] private string levelSceneName;

    [SerializeField] private string leaderboardSceneName;

    [SerializeField] private string customizationSceneName;


    private void Awake()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f; 
    }

    // void Start()
    // {
    //     startScreen.enabled = true;
    // }

    public void ViewLeaderboard()
    {
        Debug.Log("Showing Leaderboard...");
        SceneManager.LoadScene(leaderboardSceneName);
    }

    public void StartTutorial()
    {
        if (tutorialSceneName != null)
        {
            Debug.Log("Loading scene...");
            // startScreen.enabled = false;
            SceneManager.LoadScene(tutorialSceneName);
        }
        else
        {
            Debug.LogError("Tutorial Scene Asset is not assigned in the Inspector!");
        }
    }

    public void StartGame()
    {
        if (levelSceneName != null)
        {
            // startScreen.enabled = false;
            SceneManager.LoadScene(levelSceneName);
        }
    }
    public void QuitGame()
    {

        //quitting
        Application.Quit();
        Debug.Log("Game is exiting");

    }

    public void OpenCustomization()
    {
    if (customizationSceneName != null)
    {
        SceneManager.LoadScene(customizationSceneName);
    }
    else
    {
        Debug.LogError(
            "Customization Scene is not assigned in the Inspector!"
        );
    }
    }
    
}