using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1Controller : MonoBehaviour { //Cyan Boss AI, damage, and general movement/gravity interactions (insofar as they apply outside of attacking)

    [SerializeField] private ScriptableBoss1Stats _stats;
    private Boss1Color _color;

    private enum Attacks { // doing this as an enum for legibility hopefully
        slash,
        stab, //thrust? rename as desired idk
        push,
        throwSpear,
        groundPound
    }
    
    void Start() { 
    }

    void Update() { // Update is called once per frame
    }

    //to call an attack: _color.attack((int)Attacks.x, attackDir) where x is the attack desired and attackDir is a Vector2 for the direction of the attack
    //some possible methods: Jump, ChargeJump (probably with a coroutine somewhere?),  
}
