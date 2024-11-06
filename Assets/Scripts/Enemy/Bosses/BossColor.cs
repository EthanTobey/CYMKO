using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossColor : AbstractColorState {
    [SerializeField] private ColorStates bossColor;

    protected override void Awake() { //doesn't use sprite library
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();

        currentColor = bossColor;
    }
}