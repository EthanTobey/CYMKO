using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class StaticGameState {

    // settings
    public static bool gameStarted = false;
    public static float generalAudio;
    public static float transitionDuration = 1.5f;

    // world management
    public static bool[] cutscenesPlayed = new bool[10]; //size matches scenes in build
    public static bool hubUpdated = false; //updated after bosses and such to trigger the camera pan to show any new things (portals/tutorials) in hub

    // player stat trackers
    public static int playerHealth;
    public static int playerStamina;
    public static int colorsUnlocked = 0;


    // BOSS TRACKERS
    public static int bossRoomUnlocked = 0;
    public static int bossesBeaten = 0; //essentially colorUnlocked, but can go up to 4 without affecting any color switchers


    public static void UpdateGeneralAudio(float value){
        StaticGameState.generalAudio = value;
    }

    public static void ResetAudio(){
        StaticGameState.generalAudio = 1f;
    }

    public static void resetPlayerStats(int maxHealth, int maxStamina) {
        StaticGameState.playerHealth = maxHealth;
        StaticGameState.playerStamina = maxStamina;
    }

    // BOSS ROOM GETTERS AND SETTERS
    public static void setBossRoomUnlocked(int bossNum) {
        bossRoomUnlocked = bossNum;
    }

    public static bool getBossRoomOpen(int bossNum) {
        return bossRoomUnlocked == bossNum && bossesBeaten < bossNum;
    }
}
