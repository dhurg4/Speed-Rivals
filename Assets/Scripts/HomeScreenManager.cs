using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreenManager : MonoBehaviour
{
    [SerializeField] private Canvas startScreen;
    
    [SerializeField] private Object tutorialSceneAsset;


    private void Awake()
    {
        Time.timeScale = 1f; 
    }

    void Start()
    {
        startScreen.enabled = true;
    }

    public void ViewLeaderboard()
    {
        Debug.Log("Showing Leaderboard...");
    }

    public void StartTutorial()
    {
        if (tutorialSceneAsset != null)
        {
            Debug.Log("Loading scene...");
            startScreen.enabled = false;
            SceneManager.LoadScene(tutorialSceneAsset.name);
        }
        else
        {
            Debug.LogError("Tutorial Scene Asset is not assigned in the Inspector!");
        }
    }

    public void StartGame()
    {
        if (tutorialSceneAsset != null)
        {
            startScreen.enabled = false;
            SceneManager.LoadScene(tutorialSceneAsset.name);
        }
    }
    public void QuitGame()
    {

        //quitting
        Application.Quit();
        Debug.Log("Game is exiting");

    }
}