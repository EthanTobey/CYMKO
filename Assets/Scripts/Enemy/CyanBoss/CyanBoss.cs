using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CyanBoss : MonoBehaviour

    //Can reference but largely deprecated I think
/*Inherits from Abstract health
 * maxHealth and current health
 * isAlive
 */
{

    [SerializeField]
    private int maxHealth; //field
    private int currentHealth;

    public int MaxHealth //property
    {
        get
        {
            return MaxHealth;
        }
        set
        {
            maxHealth = value;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }
    }

    private Color bossColor = Color.cyan;


    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);

        if(currentHealth <= 0)
        {
            this.Die();
        }


    }

    private void Die()
    {
        Debug.Log("Boss is dead");
 
    }


    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            SetHealth(currentHealth - 10);
        }



    }
}
