using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class StaticGameState
{
    public static bool gameStarted = false;
    public static float generalAudio;

    public static int playerHealth = 10;
    public static int playerStamina = 10;

    public static void UpdateGeneralAudio(float value){
        StaticGameState.generalAudio = value;
    }

    public static void ResetAudio(){
        StaticGameState.generalAudio = 1f;
    }
}
