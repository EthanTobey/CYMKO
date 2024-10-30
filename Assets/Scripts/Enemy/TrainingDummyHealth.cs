using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDummyHealth : EnemyHealth
{
    [SerializeField] GameObject dummyPrefab;
    private EnemyHealthBar healthBar;
    private Vector3 startingPos;

    protected override void Start(){
        this.startingPos = this.transform.position;
        base.Start();
        this.healthBar = this.transform.GetChild(0).gameObject.GetComponent<EnemyHealthBar>();
        //this.reset();
        //healthBar.UpdateHealth(currentHealth, maxHealth);
    }
    
    //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
    
    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        healthBar.UpdateHealth(currentHealth, maxHealth);
    }

    public override void takeDamage(int damage, ColorStates attackColor) { //training dummies have no color check
        takeDamage(damage);
    }

    public override void Die(){
        //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log("died");
        this.healthBar.UpdateHealth(maxHealth, maxHealth); //so maxHealth doesn't have to be static for HealthBar
        Instantiate(dummyPrefab, startingPos, Quaternion.identity);
        //StartCoroutine(DeathWait());
        base.Die();
        //sprite.color = new Color(Random.Range(0, 255),Random.Range(0, 255), Random.Range(0, 255), 1);
    }
}
