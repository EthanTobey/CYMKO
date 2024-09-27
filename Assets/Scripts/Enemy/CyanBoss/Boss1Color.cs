using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1Color : AbstractColorState {
    [SerializeField] public ScriptableBoss1AttackStats _cyanStats;
    private Boss1Controller b1C;

    void Start() {
        b1C = gameObject.GetComponent<Boss1Controller>(); // will allow jump attacks to override Boss1Controller gravity definitions (see player dash attack for similar functionality)
        currentColor = ColorStates.cyan; //starts as cyan (and stays there
    }
    
    // this is the only boss not to override colorShift(ColorStates bossColor) since it only has one color state (there is no color less than cyan for a boss)
}
