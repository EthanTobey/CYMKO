using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class Portal : MonoBehaviour
{
    [SerializeField] private string sceneID;
    private WorldManager worldScript;

    // Start is called before the first frame update
    void Start(){
        worldScript = FindObjectOfType<WorldManager>();
    }

    void Transfer(){
        StartCoroutine(changeScenes());
    }

    private IEnumerator changeScenes(){
        worldScript.changingScenes();
        yield return new WaitForSeconds(StaticGameState.transitionDuration);
        SceneManager.LoadScene(sceneID);
    }

    void OnTriggerEnter2D(Collider2D other) {
        if(sceneID == "LevelOne"){
            if(StaticGameState.getBossRoomUnlocked(1) && StaticGameState.colorsUnlocked < 1) { //if boss unlocked but not defeated
                sceneID = "CyanBossRoom";
            } 

        } else if (sceneID == "LevelTwo"){
            if(StaticGameState.getBossRoomUnlocked(2) && StaticGameState.colorsUnlocked < 2) {
                sceneID = "YellowBossRoom";
            } 

        } else if (sceneID == "LevelThree"){
            if(StaticGameState.getBossRoomUnlocked(3) && StaticGameState.colorsUnlocked < 3) {
                sceneID = "MagentaBossRoom";
            } 
            
        } else if ((sceneID == "CyanBossRoom" && StaticGameState.colorsUnlocked > 0) ||
                 (sceneID == "YellowBossRoom" && StaticGameState.colorsUnlocked > 1) ||
                 (sceneID == "MagentaBossRoom" && StaticGameState.colorsUnlocked > 2))
            sceneID = "Hub"; //redirects portal to hub if boss room already beaten for current level

        if (other.GetComponent<PlayerController>() != null){
            other.gameObject.SetActive(false); //disappears when teleporting
            Transfer();
        }
    }
}
