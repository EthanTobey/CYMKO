using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchToFollowCam : MonoBehaviour {
    [Tooltip("The final position of the camera-pan cutscene where it switches to the follow cam")]
    [SerializeField] Vector2 finalPos;

    // Update is called once per frame
    void Update() {
        if ((Vector2)transform.position == finalPos)
            gameObject.SetActive(false);
    }
}
