using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioControls : MonoBehaviour {

    [SerializeField] private AudioMixer mixer;
    private float master;
    private float music;
    private float sfx;

    public void Load() {
        master = PlayerPrefs.GetFloat("MasterVol", 1);
        mixer.SetFloat("MasterVol", master == 0 ? -80 : Mathf.Log10(master) * 20); //Audio operates on dB scale

        music = PlayerPrefs.GetFloat("MusicVol", 1);
        mixer.SetFloat("MusicVol", music == 0 ? -80 : Mathf.Log10(music) * 20);

        sfx = PlayerPrefs.GetFloat("SFXVol", 1);
        mixer.SetFloat("SFXVol", sfx == 0 ? -80 : Mathf.Log10(sfx) * 20);
    }

    private void Start() { //read all volumes from player prefs
        Load();
        transform.Find("Master").GetComponent<Slider>().value = master;
        transform.Find("Music").GetComponent<Slider>().value = music;
        transform.Find("SFX").GetComponent<Slider>().value = sfx;
    }

    public void SetMasterVol(float vol) {
        mixer.SetFloat("MasterVol", vol == 0 ? -80 : Mathf.Log10(vol)*20); //Audio operates on dB scale
        PlayerPrefs.SetFloat("MasterVol", vol);
    }
    public void SetMusicVol(float vol) {
        mixer.SetFloat("MusicVol", vol == 0 ? -80 : Mathf.Log10(vol)*20);
        PlayerPrefs.SetFloat("MusicVol", vol);
    }
    public void SetSFXVol(float vol) {
        mixer.SetFloat("SFXVol", vol == 0 ? -80 : Mathf.Log10(vol)*20);
        PlayerPrefs.SetFloat("SFXVol", vol);
    }

}
