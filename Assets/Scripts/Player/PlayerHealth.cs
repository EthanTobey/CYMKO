using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : AbstractHealth 
{
    private int stamina;
    [SerializeField] int maxStamina;

    // Start is called before the first frame update
    public override void Start() {
        base.Start();
        this.stamina = maxStamina;
    }

    // Update is called once per frame
    public override void Update() {
        base.Update();

        /* FOR DEBUG PURPOSES ONLY!!! */
        if (Input.GetKeyDown(KeyCode.P)){
            takeDamage(1);
        }
    }

    public override void takeDamage(int damage){ //string attackColor) {
        //if (attackColor != this.getColor()) // where color is the enemy's color
            this.setCurrentHealth(this.getCurrentHealth() - damage);
            //animations and sound fx here
        if (this.getCurrentHealth() <= 0){
            this.Die();
        }
    }

    public override void Die(){
        base.Die();
        SceneManager.LoadScene("Hub");
    }

    public int getStamina(){
        return this.stamina;
    }

    public int getMaxStamina(){
        return this.stamina;
    }

    public void setStamina(int stam){
        this.stamina = stam;
    }

}
