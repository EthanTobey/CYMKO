using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioControls : MonoBehaviour {

    [SerializeField] private AudioMixer mixer;

    public void SetMasterVol(float vol) { mixer.SetFloat("MasterVol", vol == 0 ? -80 : Mathf.Log10(vol)*20); } //Audio operates on dB scale
    public void SetMusicVol(float vol) { mixer.SetFloat("MusicVol", vol == 0 ? -80 : Mathf.Log10(vol)*20); }
    public void SetSFXVol(float vol) { mixer.SetFloat("SFXVol", vol == 0 ? -80 : Mathf.Log10(vol)*20); }

}
