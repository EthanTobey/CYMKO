using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [SerializeField] private int sceneID;
    private WorldManager worldScript;

    // Start is called before the first frame update
    void Start(){
    }

    // Update is called once per frame
    void Update()
    {
    }

    void Transfer(){
        SceneManager.LoadScene(sceneID);
    }

    void OnTriggerEnter2D(Collider2D other) {
        if(sceneID == 2){
            if(StaticGameState.getBossRoomUnlocked(5)){
                sceneID = 5;
            } 

        } else if (sceneID == 3){
            if(StaticGameState.getBossRoomUnlocked(6)){
                sceneID = 6;
            } 

        } else if (sceneID == 9){
            if(StaticGameState.getBossRoomUnlocked(7)){
                sceneID = 7;
            } 
            
        } else {
            if(StaticGameState.getBossRoomUnlocked(8)){
                sceneID = 8;
            } 
        }
        if (other.GetComponent<PlayerController>() != null){
            Transfer();
        }
    }
}
