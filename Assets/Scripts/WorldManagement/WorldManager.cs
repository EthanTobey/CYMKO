using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class WorldManager : MonoBehaviour {

    [Tooltip("The image to display during scene transition")]
    [SerializeField] TransitionScreen transitionPanel;

    private GameObject _player;
    private PlayerColor _playerColor;
    private GameObject _playerSpawnPoint;
    private TextureCurveParameter _hueVsSat;
    [Tooltip("The hue vs saturation curves for each color level (grayscale, cyan, cyan+yellow, full color) -- not really meant to be edited as serialized, but useful to see")]
    [SerializeField] TextureCurve[] _hues = {new TextureCurve(new Keyframe[] {new Keyframe(0, 0.025f)}, 0 ,false, new Vector2(1,1) ), //black and white saturation
                                                new TextureCurve(new Keyframe[] {new Keyframe(0, 0.025f), new Keyframe(0.3f,0.025f), new Keyframe(0.5f,0.5f), new Keyframe(0.7f,0.025f)}, 0 ,false, new Vector2(1,1) ), //cyan only saturation
                                                new TextureCurve(new Keyframe[] {new Keyframe(0, 0.5f), new Keyframe(0.5f,0.5f), new Keyframe(0.7f,0.025f)}, 0 ,false, new Vector2(1,1) ), //cyan + yellow saturation
                                                new TextureCurve(new Keyframe[] {new Keyframe(0, 0.5f)}, 0 ,false, new Vector2(1,1) ),}; //full color saturation
    [Tooltip("Used the same way as independent color on player, allows the level color to display independent of static colors unlocked -- should be used for bosses")]
    [SerializeField] bool _customColors;
    [Tooltip("The number of colors to include in the level render (0=gray/white, 3=full color), only used when Color Debug is enabled")]
    [SerializeField] int _colorsToShow = 3;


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
        _player.transform.position = _playerSpawnPoint.transform.position;


        if (FindObjectOfType<Volume>().profile.TryGet<ColorCurves>(out ColorCurves curves)) {
            _hueVsSat = curves.hueVsSat;
            if(_customColors)   
                _hueVsSat.value = _hues[_colorsToShow];
            else
                _hueVsSat.value = _hues[StaticGameState.colorsUnlocked];
        }
    }

    public void changingScenes(){
        TransitionScreen startfade = Instantiate(transitionPanel, transform.position, transform.rotation);
        startfade.FadeIn();
    }


    public void beatLevel(int level) {
        StaticGameState.bossesBeaten = level;
        if (level < 4) {
            _playerColor.colorsUnlocked = level;
            StaticGameState.colorsUnlocked = level;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        AbstractHealth triggerHealth = other.GetComponent<AbstractHealth>();

        if (triggerHealth != null && triggerHealth is not BossHealth)
            triggerHealth.Die();
    }
}