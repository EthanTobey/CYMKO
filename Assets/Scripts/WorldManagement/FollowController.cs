using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowController : MonoBehaviour {
    [SerializeField] private float _zoomTime = 1f;
    [SerializeField] private float _zoomTarget = 8f;
    [SerializeField] private float _cameraPanTime = 0.5f;

    private CinemachineBrain _brain;
    private CinemachineVirtualCamera _thisCam;
    private CinemachineFramingTransposer _framing;
    private Transform _player;
    private bool _zoomed = false;
    private float _offsetX;
    

    // Start is called before the first frame update
    void Start() {
        _brain = transform.parent.GetComponentInChildren<CinemachineBrain>();
        _thisCam = GetComponent<CinemachineVirtualCamera>();
        _framing = GetComponentInChildren<CinemachineFramingTransposer>();
        _player = GameObject.Find("Player").transform;
        _offsetX = _framing.m_ScreenX - 0.5f;
    }

    // Update is called once per frame
    void Update() {
        if (_brain.ActiveVirtualCamera != null) //can assume if this exists they all exist -- just for when scene closes
            if (!_zoomed && (_brain.ActiveVirtualCamera.VirtualCameraGameObject == _thisCam.VirtualCameraGameObject)) {
                _zoomed = true;        
                StartCoroutine(ZoomIn());
            }
            else if (_zoomed) { //shifts camera offset to match player facing direction
                _framing.m_ScreenX = Mathf.MoveTowards(_framing.m_ScreenX, _player.localScale.x * _offsetX + 0.5f, -2*_offsetX/_cameraPanTime * Time.deltaTime);
            }
    }

    private IEnumerator ZoomIn() {
        float zoomRate = (_thisCam.m_Lens.OrthographicSize - _zoomTarget) / _zoomTime;

        while (_thisCam.m_Lens.OrthographicSize != _zoomTarget) {
            _thisCam.m_Lens.OrthographicSize = Mathf.MoveTowards(_thisCam.m_Lens.OrthographicSize,_zoomTarget, zoomRate*Time.deltaTime);
            yield return null;
        }
    }
}
