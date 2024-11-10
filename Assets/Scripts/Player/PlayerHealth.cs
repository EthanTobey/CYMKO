using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : AbstractHealth 
{
    [SerializeField] int maxStamina;
    [SerializeField] float stamRefillTime;
    [SerializeField] float stamLossTime;
    private float stamTime;
    private bool invulnerable; 

    // Start is called before the first frame update
    protected override void Start() {
        base.Start();
        if (!StaticGameState.gameStarted){
            ResetPlayerStats();
            StaticGameState.gameStarted = true;
        }
    }

    // Update is called once per frame
    protected void Update() {
        stamTime += Time.deltaTime;
        if(StaticGameState.playerStamina < maxStamina && stamTime >= stamRefillTime && color.getColor() == ColorStates.white) {  //must be in white to gain back stamina
            stamTime = 0;
            StaticGameState.playerStamina++;
        }
        else if (color.getColor() != ColorStates.white) {
            //if no stamina and not in white --> shift to white
            if (StaticGameState.playerStamina == 0) {
                color.colorShift(ColorStates.white);
            }

            //remove 1 stamina per second
            if (StaticGameState.playerStamina > 0 && stamTime >= stamLossTime) {
                stamTime = 0;
                StaticGameState.playerStamina--;
            }   
        }

             

       

        /* FOR DEBUG (or demo) PURPOSES ONLY!!! */
        if (Input.GetKeyDown(KeyCode.J)){
            takeDamage(1);
        } else if (Input.GetKeyDown(KeyCode.N)) //toggle invincibility
            invulnerable = !invulnerable; //to be clear, kill box/insta-kill still works, this only prevents direct damage

    }

    public void ResetPlayerStats(){
        StaticGameState.resetPlayerStats(maxHealth, maxStamina);
    }

    public override void takeDamage(int damage) {
        if (invulnerable)
            return;

        this.setCurrentHealth(this.getCurrentHealth() - damage);
        //animations and sound fx here

        if (this.getCurrentHealth() <= 0)
            this.Die();
    }

    public void SetInvulnerable(bool invulnerable) {
        this.invulnerable = invulnerable;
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

    //Used to give player I-Frames
    public override void Die(){
        base.Die();
        ResetPlayerStats();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //resets to start of current level
    }

    public override int getCurrentHealth(){
        return StaticGameState.playerHealth;
    }

    public override void setCurrentHealth(int value){
        StaticGameState.playerHealth = value > getMaxHealth() ? getMaxHealth() : value; //caps health increase to maxHealth
    }
}
