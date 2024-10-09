using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : AbstractHealth 
{
    [SerializeField] int maxStamina;
    [SerializeField] float stamRefillTime;
    private float stamTime;

    // Start is called before the first frame update
    protected override void Start() {
        base.Start();
        if (!StaticGameState.gameStarted){
            ResetPlayerStats();
            StaticGameState.gameStarted = true;
        }
    }

    // Update is called once per frame
    protected override void Update() {
        base.Update();
        stamTime += Time.deltaTime;
        if(StaticGameState.playerStamina < maxStamina && stamTime >= stamRefillTime) {
            stamTime = 0;
            StaticGameState.playerStamina++;
        }

        /* FOR DEBUG PURPOSES ONLY!!! */
        if (Input.GetKeyDown(KeyCode.J)){
            takeDamage(1);
        }
    }

    public void ResetPlayerStats(){
        StaticGameState.resetPlayerStats(maxHealth, maxStamina);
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
        ResetPlayerStats();
        SceneManager.LoadScene("Hub");
    }

    public int getStamina(){
        return StaticGameState.playerStamina;
    }

    public int getMaxStamina(){
        return this.maxStamina;
    }

    public void setStamina(int stam){
        StaticGameState.playerStamina = stam;
    }

    public override int getCurrentHealth(){
        return StaticGameState.playerHealth;
    }

    public override void setCurrentHealth(int value){
        StaticGameState.playerHealth = value;
    }
}
