using System;
using UnityEngine;
public static class LevelData
{
    private static bool track1Complete = false;
    private static bool track2Complete = false;
    private static bool track3Complete = false;    
    
    public static void SetTrackComplete(int trackNumber)
    {
        if(trackNumber == 1)
        {
            track1Complete = true;
        }
        
        if(trackNumber == 2)
        {
            track2Complete = true;
        }

        if(trackNumber == 3)
        {
            track3Complete = true;
        }

    }

    public static bool GetTrackComplete(int trackNumber)
    {
        if(trackNumber == 1)
        {
            return track1Complete;
        }
        
        else if(trackNumber == 2)
        {
            return track2Complete;
        }

        else
        {
            return track3Complete;
        }
        
    }
}