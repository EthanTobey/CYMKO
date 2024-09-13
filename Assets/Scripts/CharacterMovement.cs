using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour {

    [SerializeField] Rigidbody2D characterBody;
    [SerializeField] float maxSpeed;
    public CharacterData script;

    private void Awake()
    {
        characterBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
        characterBody.velocity = new Vector3(Input.GetAxis("Horizontal") * maxSpeed, characterBody.velocity.y);
        if (Input.GetKey(KeyCode.Space))
        {
            characterBody.velocity = new Vector2(characterBody.velocity.x, maxSpeed);

        }

        
    }
}
