using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;


public class Player : MonoBehaviour
{
    [SerializeField] private int playerId = 0; 

    [SerializeField]
    List<Collider> trackColliders = new List<Collider>();

    [SerializeField]
    private Collider lapCollider;

    List<bool> collidersBool = new List<bool>();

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
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialiseColliders();
        
    }

}
