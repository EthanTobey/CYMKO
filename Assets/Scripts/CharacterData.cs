using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterData : MonoBehaviour
{
    // stores character attributes
    //make sure future attributes have [Header(AttributeGoesHere)] to ensure a more clean layout in the editor

    [Header("Movement")]
    [SerializeField] public float maxSpeed;
    public float accelerationTime;
    public float decelerationTime;

    [Header("Jumping")]
    public float maxJumpHeight;
    public float minJumpHeight;
    public bool advancedAirControl;
    public float airAccelerationTime;
    public float airDecelerationTime;

    //can add any other attributes you like to have, maybe a parry, weapon switching, color switching, etc.

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
