using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using UnityEngine;

public class SFXManager : MonoBehaviour
{

    public static SFXManager instance;
    [SerializeField] private AudioSource soundFXObject;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    void Start() {
        Debug.Log("SFX Manager attached to: " + gameObject.name);
    }

    public void playSoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {

        AudioSource source = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        source.clip = audioClip;

        source.volume = volume;

        source.Play();

        float clipLength = source.clip.length;

        Destroy(source.gameObject, clipLength);

    }
}
