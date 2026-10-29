using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{

    [Header("Buttons")]
    [SerializeField] Button track1Button;
    [SerializeField] Button track2Button;
    [SerializeField] Button track3Button;

    [Header("Scenes")]
    [SerializeField] Object track1;
    [SerializeField] Object track2;
    [SerializeField] Object track3;
    [SerializeField] Object homeScreen;

    private bool track1Complete = LevelData.GetTrackComplete(1);
    private bool track2Complete = LevelData.GetTrackComplete(2);
    private bool track3Complete = LevelData.GetTrackComplete(3);


    void Awake()
    {
        if (track1Complete == false)
        {
            track2Button.interactable = false;
        }else
        {
            track2Button.interactable = true;   
        }
        if(track2Complete == false)
        {
            track3Button.interactable = false;
        }else
        {
            track3Button.interactable = true;
        }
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
            if(track1Complete == true)
            {
                SceneManager.LoadScene(track2.name);
            }
            else
            {
                Debug.Log("Must complete Track 1 First");
            }
            
        }
    }

    public void Track3()
    {
        if (track3 != null)
        {
            if(track1Complete == true && track2Complete == true)
            {
                SceneManager.LoadScene(track3.name);
            }
            else
            {
                Debug.Log("Complete simpler tracks first.");
            }
            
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
