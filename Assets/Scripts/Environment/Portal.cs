using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    private BoxCollider2D boxcollider;
    [SerializeField] string sceneID;

    // Start is called before the first frame update
    void Start()
    {
        this.boxcollider = gameObject.GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    void Transfer(){
        SceneManager.LoadScene(this.sceneID);
    }

    void OnTriggerEnter(Collider other) {
        Debug.Log("test");
        Transfer();
    }
}
