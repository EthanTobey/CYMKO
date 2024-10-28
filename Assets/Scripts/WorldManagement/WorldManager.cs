using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    private int colors;
    [SerializeField] PlayerColor playerColor;
    [SerializeField] GameObject Level;
    [SerializeField] TransitionScreen transitionPanel;

    private SpriteRenderer[] sprites;


    void Start() {
        TransitionScreen startfade = Instantiate(transitionPanel, transform.position, transform.rotation);
        startfade.FadeOut();

        colors = StaticGameState.colorsUnlocked;
        sprites = Level.GetComponentsInChildren<SpriteRenderer>();
        if (colors == 0) {
            foreach (SpriteRenderer s in sprites) {
                s.color = Color.white;
            }
        }
    }

    public void changingScenes(){
        TransitionScreen startfade = Instantiate(transitionPanel, transform.position, transform.rotation);
        startfade.FadeIn();
    }


    public void bossDefeated(int numBoss)
    {  //called when a non-final boss is defeated (by the boss' script)
        colors = numBoss;
        playerColor.colorsUnlocked = colors;
        //should also broadcast to world assets -- if it makes more sense, could make colors a public int all assets read
        //I'm sure there's an obvious and efficient way of doing this that I'm just blanking on
    }

    public void beatLevel(int level) { 
        StaticGameState.colorsUnlocked = level;
        sprites = Level.GetComponentsInChildren<SpriteRenderer>(); //Victory Chamber was not previously active
        foreach (SpriteRenderer s in sprites) {
            s.color = Color.cyan;
        }
    }

}