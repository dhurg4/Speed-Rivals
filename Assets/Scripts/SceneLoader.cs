using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void OpenTutorial()
    {
        SceneManager.LoadScene("TutorialScene");
    }
}
