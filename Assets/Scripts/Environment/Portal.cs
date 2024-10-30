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
            if(StaticGameState.getBossRoomUnlocked(5) && StaticGameState.colorsUnlocked < 1) { //if boss unlocked but not defeated
                sceneID = "CyanBossRoom";
            } 

        } else if (sceneID == "LevelTwo"){
            if(StaticGameState.getBossRoomUnlocked(6) && StaticGameState.colorsUnlocked < 2) {
                sceneID = "YellowBossRoom";
            } 

        } else if (sceneID == "LevelThree"){
            if(StaticGameState.getBossRoomUnlocked(7) && StaticGameState.colorsUnlocked < 3) {
                sceneID = "MagentaBossRoom";
            } 
            
        } else {
            if(StaticGameState.getBossRoomUnlocked(8) && StaticGameState.colorsUnlocked < 4) { // colorsUnlocked == 4 when game boss is defeated
                sceneID = "ScientistBossRoom";
            } 
        }
        if (other.GetComponent<PlayerController>() != null){
            other.gameObject.SetActive(false); //disappears when teleporting
            Transfer();
        }
    }
}
