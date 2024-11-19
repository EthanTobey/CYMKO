using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubBarrier : MonoBehaviour
{
    [SerializeField] private int color;

    // Start is called before the first frame update
    void Start()
    {
        if (color <= StaticGameState.colorsUnlocked){
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
