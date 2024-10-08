using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDummyHealth : EnemyHealth
{
    [SerializeField] GameObject dummyPrefab;
    private HealthBar healthBar;

    public override void Start(){
        this.healthBar = this.transform.GetChild(0).gameObject.GetComponent<HealthBar>();
        base.Start();
    }
    
    //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
    
    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        healthBar.UpdateHealth(currentHealth, maxHealth);
    }

    public override void Die(){
        //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log("died");
        Instantiate(dummyPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        //StartCoroutine(DeathWait());
        base.Die();
        //sprite.color = new Color(Random.Range(0, 255),Random.Range(0, 255), Random.Range(0, 255), 1);
    }
}
