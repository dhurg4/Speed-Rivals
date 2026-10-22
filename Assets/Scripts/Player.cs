using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Dynamic;
using TMPro;


public class Player : MonoBehaviour
{
    [SerializeField] private int playerId = 0; 

    List<Collider> trackColliders = new List<Collider>();

    private Collider lapCollider;

    private int lap;
    private int colliderPos;

    [SerializeField] private TextMeshProUGUI positionGUI;
    [SerializeField] private TextMeshProUGUI forward;
    [SerializeField] private TextMeshProUGUI brake;
    [SerializeField] private TextMeshProUGUI turn;
    [SerializeField] private TextMeshProUGUI lapTut;



    List<bool> collidersBool = new List<bool>();

    
    public void showForwardTut()
    {
        forward.gameObject.SetActive(true);
        Debug.Log("Player " + playerId + " forward tutorial.");
    }

    public void hideForwardTut()
    {
        forward.gameObject.SetActive(false);
    }


        public void showBrakeTut()
    {
        brake.gameObject.SetActive(true);
        Debug.Log("Player " + playerId + " brake tutorial.");
    }

    public void hideBrakeTut()
    {
        brake.gameObject.SetActive(false);
    }

    
    public void showTurningTut()
    {
        turn.gameObject.SetActive(true);
        Debug.Log("Player " + playerId + " turning tutorial.");
    }

    public void hideTurningTut()
    {
        turn.gameObject.SetActive(false);
    }



    public void showLapTut()
    {
        lapTut.gameObject.SetActive(true);
        Debug.Log("Player " + playerId + ", you must complete the track to make it to the next lap. No shortcuts!");
    }

    public void hideLapTut()
    {
        lapTut.gameObject.SetActive(false);
    }



    public void SetPositionUI(string pos)
    {
        positionGUI.SetText(pos);
    }

    public int GetCheckpoint()
    {
        return colliderPos;
    }

    public int GetLap()
    {
        return lap;
    }

    public void SetLap(int currLap)
    {
        lap = currLap;
    }


    // Call this method when a map loads to wire up the new track's colliders
    public void SetTrackColliders(List<Collider> newColliders, Collider newLapCollider)
    {
        trackColliders = newColliders;
        lapCollider = newLapCollider;
        initialiseColliders();

        // Print the finish/lap collider details
        if (lapCollider != null)
        {
            Debug.Log($"[Player {playerId}] Lap/Finish Collider assigned: {lapCollider.gameObject.name}");
        }
        else
        {
            Debug.LogWarning($"[Player {playerId}] Lap Collider is NULL!");
        }

        // Print all track checkpoint colliders
        if (newColliders != null && newColliders.Count > 0)
        {
            Debug.Log($"[Player {playerId}] Registering {newColliders.Count} track colliders:");
            for (int i = 0; i < newColliders.Count; i++)
            {
                if (newColliders[i] != null)
                {
                    Debug.Log($" -> Index {i}: {newColliders[i].gameObject.name}");
                }
                else
                {
                    Debug.LogWarning($" -> Index {i}: MISSING / UNASSIGNED (Null)!");
                }
            }
        }
        else
        {
            Debug.LogWarning($"[Player {playerId}] Track colliders list is empty or null!");
        }
    }

    private void initialiseColliders()
    {
        collidersBool.Clear();
        for (int i = 0; i < trackColliders.Count; i++)
        {
            collidersBool.Add(false);
        }
    }



    private void OnTriggerEnter (Collider other)
    {
        if (other.gameObject.CompareTag("TrackCollider")) {
            checkIndex(other);
        } else if (other.gameObject.CompareTag("Scorer")) {
            if (checkColliders() == true)
            {   
                GameManager.Instance.IncreaseLap(playerId);
                initialiseColliders(); //resets them to 0 so the player must hit all the colliders again
            }
            
        }
    }

    private void checkIndex(Collider collider)
    {
        // IndexOf returns the index if found, or -1 if the object is not in the list
        int index = trackColliders.IndexOf(collider);

        if (index != -1)
        {
            TrackColliderTracker(index);
        }
        else
        {
            Debug.Log($"Match not found");
        }
    }

    private bool checkColliders()
    {
        for (int i = 0; i < collidersBool.Count; i++)
        {
            if (!collidersBool[i])
            {
                return false;
            }
        }
        return true;
    }

    private void TrackColliderTracker (int index)
    {
        if (index > 0)
        {
            for (int i = 0; i < index; i++)
            {
                if (collidersBool[i] == true)
                {
                    continue;
                }
                else
                {
                    Debug.Log("Previous track colliders were not touched yet.");
                }
            }
        }

        collidersBool[index] = true;
        colliderPos = index;
    }

    
    private void initialiseTutorial()
    {
        forward.gameObject.SetActive(false);
        brake.gameObject.SetActive(false);
        turn.gameObject.SetActive(false);
        lapTut.gameObject.SetActive(false);
    }


<<<<<<< HEAD
=======

>>>>>>> 6f6e7f3a1043e3e0f6227bac6caccd2a1af4c2b4
    private void Awake()
    {
        initialiseColliders();
        initialiseTutorial();
    }
}
