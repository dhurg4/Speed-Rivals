using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelManager : MonoBehaviour
{

    [SerializeField] Object track1;
    [SerializeField] Object track2;
    [SerializeField] Object track3;
    [SerializeField] Object homeScreen;

    void Start()
    {
        // startScreen.enabled = true;
    }

    public void Track1()
    {
        if (track1 != null)
        {
            SceneManager.LoadScene(track1.name);
        }
    }

    public void Track2()
    {
        if (track2 != null)
        {
            SceneManager.LoadScene(track2.name);
        }
    }

    public void Track3()
    {
        if (track3 != null)
        {
            SceneManager.LoadScene(track3.name);
        }
    }

    public void Cancel()
    {
        if (homeScreen != null)
        {
            SceneManager.LoadScene(homeScreen.name);
        }

    }
}
