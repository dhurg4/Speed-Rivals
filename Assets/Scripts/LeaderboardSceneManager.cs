using UnityEngine;
using UnityEngine.SceneManagement;


public class LeaderboardSceneManager : MonoBehaviour
{

    [SerializeField] private string homeSceneName;


    public void ReturnHome()
    {
        if (homeSceneName != null)
        {
            SceneManager.LoadScene(homeSceneName);
        }
        else
        {
            Debug.LogError("Home Scene Asset is not assigned in the Inspector!");
        }
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
