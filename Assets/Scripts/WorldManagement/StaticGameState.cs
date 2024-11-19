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
    public static Color worldColor = Color.black;
    public static bool[] cutscenesPlayed = new bool[10]; //size matches scenes in build
    public static bool hubUpdated = false; //updated after bosses and such to trigger the camera pan to show any new things (portals/tutorials) in hub

    // player stat trackers
    public static int playerHealth;
    public static int playerStamina;
    public static int colorsUnlocked = 0;


    // BOSS ROOM BOOLS
    public static bool bossRoomUnlockedC = false;
    public static bool bossRoomUnlockedY = false;
    public static bool bossRoomUnlockedM = false;
    public static bool bossRoomUnlockedS = false;

    public static bool inBossFight = false;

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

    // BOSS ROOM GETTERS AND SETTERS
     public static void setBossRoomUnlocked(int sceneID){
        if(sceneID == 5){
            bossRoomUnlockedC = true;
        } else if (sceneID == 6){
            bossRoomUnlockedY = true;
        } else if (sceneID == 7){
            bossRoomUnlockedM = true;
        } else {
            bossRoomUnlockedS= true;
        }
    }

    public static bool getBossRoomUnlocked(int sceneID){
        if(sceneID == 5){
            return bossRoomUnlockedC;
        } else if (sceneID == 6){
            return bossRoomUnlockedY;
        } else if (sceneID == 7){
            return bossRoomUnlockedM;
        } else {
            return bossRoomUnlockedS;
        }
    }

    public static void addColorToWorld(Color newColor) {
        worldColor += newColor;
    }
}
