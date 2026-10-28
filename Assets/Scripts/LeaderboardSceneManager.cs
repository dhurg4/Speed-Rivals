using UnityEngine;
using UnityEngine.SceneManagement;


public class LeaderboardSceneManager : MonoBehaviour
{

    [SerializeField] private Object homeScene;


    public void ReturnHome()
    {
        if (homeScene != null)
        {
            SceneManager.LoadScene(homeScene.name);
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
