using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDummyHealth : EnemyHealth
{
    [SerializeField] GameObject dummyPrefab;
    
    //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
    
    public override void Die(){
        //SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log("died");
        Instantiate(dummyPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        //StartCoroutine(DeathWait());
        base.Die();
        //sprite.color = new Color(Random.Range(0, 255),Random.Range(0, 255), Random.Range(0, 255), 1);
    }
}
