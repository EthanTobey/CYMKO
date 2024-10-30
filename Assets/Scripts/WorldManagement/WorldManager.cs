using System.Collections;
using System.Collections.Generic;
using TMPro.Examples;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;


public class WorldManager : MonoBehaviour {

    [Tooltip("The image to display during scene transition")]
    [SerializeField] TransitionScreen transitionPanel;
    [Tooltip("The game object whose children are all the environment/level assets")]
    [SerializeField] GameObject Level; 
    
    [Tooltip("Used for Hub and LevelOne to accomdate initially white tilemaps")]
    [SerializeField] TileBase[] _whiteTiles;

    [SerializeField] int levelNum; //for editor to check if the level has white sprites since staticgamestate is unreliable in editor

    private GameObject _player;
    private PlayerColor _playerColor;
    private GameObject _playerSpawnPoint;

    private SpriteRenderer[] worldSprites;
    private TileBase[] _usedTiles = new TileBase[16]; //size large enought to accomdate all tiles (we currently have 15)


    void Start() {
        TransitionScreen startfade = Instantiate(transitionPanel, transform.position, transform.rotation);
        startfade.FadeOut();

        _player = GameObject.Find("Player");
        _playerColor = _player.GetComponent<PlayerColor>();

        //get the player spawn point child object
        _playerSpawnPoint = transform.Find("PlayerSpawnPoint")?.gameObject;  //will leave null if couldn't find
        if (_playerSpawnPoint == null)
            Debug.LogWarning("WorldManager must have a GameObject child named PlayerSpawnPoint");

        //move player to spawnpoint
        _player.transform.position = _playerSpawnPoint.transform.position;    //OLD: playerStart;

        worldSprites = Level.GetComponentsInChildren<SpriteRenderer>();
        Color startColor = StaticGameState.worldColor; // honestly don't know enough abt statics to know if this is really worth doing
        if (startColor != Color.black && levelNum > 1) { //for now, in the editor, this will make all sprites black when opening levels 2+ without editing staticgamestate
            foreach (SpriteRenderer s in worldSprites) {
                s.color = startColor; 
            }
        } else {
            /* commented out until white environment sprites are implemented for Hub LevelOne and CyanBossRoom
            foreach (SpriteRenderer s in worldSprites) {
                s.sprite = Resources.Load("Sprites/WorldSprites/" + s.sprite.name + "_White") as Sprite; //requires standardized naming convention for white sprites
            }
            */
            /* commented out until tilemaps are implemented for Hub and LevelOne -- can be adjusted if tilemaps are never implemented
            Tilemap tilemap = Level.transform.Find("Grid").Find("Tilemap").GetComponent<Tilemap>();
            if (tilemap != null) {
                int numTiles = tilemap.GetUsedTilesNonAlloc(_usedTiles);
                for (int t=0; t < numTiles; t++) {
                    if (_usedTiles[t] != null)
                        tilemap.SwapTile(_usedTiles[t], _whiteTiles[t]);
                } //could also just make a second game object for the white tilemap and swap which is active
            } */
        } 
    }

    public void changingScenes(){
        TransitionScreen startfade = Instantiate(transitionPanel, transform.position, transform.rotation);
        startfade.FadeIn();
    }


    public void beatLevel(int level) {
        _playerColor.colorsUnlocked = level;
        StaticGameState.colorsUnlocked = level;
        switch (level) {
            case 1: StaticGameState.worldColor += Color.cyan; break;
            case 2: StaticGameState.worldColor += Color.yellow; break;
            case 3: StaticGameState.worldColor += Color.magenta; break;
            case 4: return; // game is ending
        }

        worldSprites = Level.GetComponentsInChildren<SpriteRenderer>(); //Victory Chamber was not previously active, must reload sprites
        Color newColor = StaticGameState.worldColor;
        foreach (SpriteRenderer s in worldSprites) {
            s.color = newColor;
        }

        if (level == 1) {
            Tilemap tilemap = Level.transform.Find("Grid").Find("Tilemap").GetComponent<Tilemap>();
            for (int t=0; t < _whiteTiles.Length; t++) {
                if (_usedTiles[t] != null)
                    tilemap.SwapTile(_whiteTiles[t], _usedTiles[t]);
            } //could also just make a second game object for the white tilemap and swap which is active
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        AbstractHealth triggerHealth = other.GetComponent<AbstractHealth>();
        if (triggerHealth != null)
            triggerHealth.Die();
    }
}