using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss3Health : BossHealth { //exists just to iterate HitCount, there may be a better way to do this

    private Boss3Controller boss3Controller;

    protected override void Start(){
        base.Start();
        boss3Controller = GetComponent<Boss3Controller>();
    }

    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        if(!boss3Controller.IsGrounded) //prevents ground-locking the boss
            boss3Controller.HitCount += 1;
    }
}
