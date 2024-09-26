using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorIndicator : MonoBehaviour
{
    private GameObject cyan;
    private GameObject yellow;
    private GameObject magenta;
    private GameObject black;
    
    // Start is called before the first frame update
    void Start()
    {
        this.cyan = this.transform.GetChild(0).gameObject;
        this.yellow = this.transform.GetChild(1).gameObject;
        this.magenta = this.transform.GetChild(2).gameObject;
        this.black = this.transform.GetChild(3).gameObject;
    }

    // Update is called once per frame
    public void UpdateColor(int color)
    {
        switch(color){
            case 1:
                this.cyan.SetActive(true);
                this.yellow.SetActive(false);
                this.magenta.SetActive(false);
                this.black.SetActive(false);
                break;
            case 2:
                this.cyan.SetActive(false);
                this.yellow.SetActive(true);
                this.magenta.SetActive(false);
                this.black.SetActive(false);
                break;
            case 3:
                this.cyan.SetActive(false);
                this.yellow.SetActive(false);
                this.magenta.SetActive(true);
                this.black.SetActive(false);
                break;
            default:
                this.cyan.SetActive(false);
                this.yellow.SetActive(false);
                this.magenta.SetActive(false);
                this.black.SetActive(true);
                break;
        }
    }
}
