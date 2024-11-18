using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressTabToSkip : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        this.transform.GetChild(0).gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void Switch(bool check){
        this.transform.GetChild(0).gameObject.SetActive(check);
    }
}
