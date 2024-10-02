using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    private int colors;
    [SerializeField] PlayerColor playerColor;


    void Start()
    {
        colors = 0;
        
    }


    public void bossDefeated(int numBoss)
    {  //called when a non-final boss is defeated (by the boss' script)
        colors = numBoss;
        playerColor.colorsUnlocked = colors;
        //should also broadcast to world assets -- if it makes more sense, could make colors a public int all assets read
        //I'm sure there's an obvious and efficient way of doing this that I'm just blanking on
    }
}