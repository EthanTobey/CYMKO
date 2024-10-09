using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class StaticGameState
{
    public static bool gameStarted = false;
    public static float generalAudio;

    public static int playerHealth;
    public static int playerStamina;
    public static int colorsUnlocked = 0;

    public static void UpdateGeneralAudio(float value){
        StaticGameState.generalAudio = value;
    }

    public static void ResetAudio(){
        StaticGameState.generalAudio = 1f;
    }

    public static void resetPlayerStats(int maxHealth, int maxStamina){
        StaticGameState.playerHealth = maxHealth;
        StaticGameState.playerStamina = maxStamina;
    }
}
