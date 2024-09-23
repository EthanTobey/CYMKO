using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class StaticAudio
{
    public static float generalAudio;

    public static void UpdateGeneralAudio(float value){
        StaticAudio.generalAudio = value;
    }

    public static void Reset(){
        StaticAudio.generalAudio = 1f;
    }
}
