using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowController : MonoBehaviour {
    [SerializeField] private float _zoomTime = 1f;
    [SerializeField] private float _zoomTarget = 6f;
    [Tooltip("The time in seconds it takes for the camera to switch sides of the player when the player changes directions")]
    [SerializeField] private float _cameraPanTime = 0.5f;
    [Tooltip("This is hard to make a fully intuitive number, but higher = faster")]
    [SerializeField] private float _lookSpeed = 0.75f;

    private CinemachineBrain _brain;
    private CinemachineVirtualCamera _thisCam;
    private CinemachineFramingTransposer _framing;
    private Transform _player;
    private bool _zoomed = false;
    private float _offsetX;
    private float _baseY;
    private bool _looking = false;
    private bool _resetY = true;
    private float _lastLook;
    

    // Start is called before the first frame update
    void Start() {
        _brain = transform.parent.GetComponentInChildren<CinemachineBrain>();
        _thisCam = GetComponent<CinemachineVirtualCamera>();
        _framing = GetComponentInChildren<CinemachineFramingTransposer>();
        _player = GameObject.Find("Player").transform;
        _offsetX = _framing.m_ScreenX - 0.5f;
        _baseY = _framing.m_ScreenY;
    }

    // Update is called once per frame
    void Update() {
        if (_brain.ActiveVirtualCamera != null) { //can assume if this exists they all exist -- just for when scene closes
            if (!_zoomed && (_brain.ActiveVirtualCamera.VirtualCameraGameObject == _thisCam.VirtualCameraGameObject)) {
                _zoomed = true;        
                StartCoroutine(ZoomIn());
            } else if (!_looking && !_resetY) {
                _framing.m_ScreenY = Mathf.MoveTowards(_framing.m_ScreenY, _baseY, Time.deltaTime); //recenters
                _resetY = _framing.m_ScreenY == _baseY;
            }
            //shifts camera offset to match player facing direction
            _framing.m_ScreenX = Mathf.MoveTowards(_framing.m_ScreenX, _player.localScale.x * _offsetX + 0.5f, -2*_offsetX/_cameraPanTime * Time.deltaTime);
        }
    }

    private IEnumerator ZoomIn() {
        transform.eulerAngles = Vector2.zero; //accounts for potential issues with skipping the hub cutscene
        if(_thisCam.m_Lens.Orthographic) {
            float zoomRate = (_thisCam.m_Lens.OrthographicSize - _zoomTarget) / _zoomTime;

            while (_thisCam.m_Lens.OrthographicSize != _zoomTarget) {
                _thisCam.m_Lens.OrthographicSize = Mathf.MoveTowards(_thisCam.m_Lens.OrthographicSize,_zoomTarget, zoomRate*Time.deltaTime);
                yield return null;
            }
        } else {
            CinemachineFramingTransposer follow = _thisCam.GetComponentInChildren<CinemachineFramingTransposer>();
            float zoomRate = (follow.m_CameraDistance - _zoomTarget) / _zoomTime;

            while (follow.m_CameraDistance != _zoomTarget) {
                follow.m_CameraDistance = Mathf.MoveTowards(follow.m_CameraDistance, _zoomTarget, zoomRate * Time.deltaTime);
                yield return null;
            }
        }
    }

    public void Look(float input) {
        _looking = true;
        _resetY = false;
        if(input > 0) // if looking up
            _framing.m_ScreenY = Mathf.MoveTowards(_framing.m_ScreenY, 0.9f, input * _lookSpeed * Time.deltaTime); //moves camera up until player is 90% down the screen
        else if (input < 0) // if looking down
            _framing.m_ScreenY = Mathf.MoveTowards(_framing.m_ScreenY, 0.25f, -input * _lookSpeed * Time.deltaTime); //moves camera down until player is 75% of the way up the screen
        _lastLook = Time.time;
        StartCoroutine(EndLook(_lastLook));
        
    }

    private IEnumerator EndLook(float lookTime) { //this is a very weird thing to do, and I'm not sure how I ended up here
        yield return null;
        yield return null; //waits two frames as a buffer before camera begins returning to its initial position
        if (lookTime == _lastLook)
            _looking = false;
    }
}
