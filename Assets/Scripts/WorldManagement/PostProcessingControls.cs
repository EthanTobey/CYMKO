using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PostProcessingControls : MonoBehaviour {

    private ColorAdjustments ca;
    private float sat;

    public void Load() {
        Volume vol = FindObjectOfType<Volume>();
        vol.profile.TryGet(out ca);
        sat = PlayerPrefs.GetFloat("Saturation", 1);
        ca.saturation.value = sat;
    }

    // Start is called before the first frame update
    void Start() {
        Load();

        transform.Find("Saturation").GetComponent<Slider>().value = sat;
    }

    public void SetSaturation(float s) {
        ca.saturation.value = s;
        PlayerPrefs.SetFloat("Saturation", s);
    }
}
