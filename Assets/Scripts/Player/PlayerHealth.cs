using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : AbstractHealth 
{
    [SerializeField] int maxStamina;
    [SerializeField] float stamRefillTime;
    private float stamTime;
    private PlayerColor playerColor;

    // Start is called before the first frame update
    protected override void Start() {
        base.Start();
        if (!StaticGameState.gameStarted){
            ResetPlayerStats();
            StaticGameState.gameStarted = true;
        }
        playerColor = GetComponent<PlayerColor>();   //get the player color component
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

    //take damage method call for greyscale attacks
    public override void takeDamage(int damage) { 
        this.setCurrentHealth(this.getCurrentHealth() - damage);
            //animations and sound fx here
        if (this.getCurrentHealth() <= 0){
            this.Die();
        }
    }

    //take damage overloaded method call for color attacks
    public void takeDamage(int damage, ColorStates color) {
        //only take damage if colors don't match
        if (playerColor.getColor() != color) {
            Debug.Log("Taking damage from color: " + color); 
            takeDamage(damage);  //deal the damage the normal way
        }
        else {
            Debug.Log("No damage taken - color blocked!");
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
