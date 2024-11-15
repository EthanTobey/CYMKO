using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour {
    
    //References
    private Animator _anim;
    private SpriteRenderer _sprite;

    //[Header("Particles")]
    //[SerializeField] private ParticleSystem _jumpParticles;
    //[SerializeField] private ParticleSystem _launchParticles;
    //[SerializeField] private ParticleSystem _moveParticles;
    //[SerializeField] private ParticleSystem _landParticles;

    //[Header("Audio Clips")]
    // [SerializeField] private AudioClip[] _footsteps;

    private AudioSource _audio;


    private PlayerController _player;
    private bool _grounded;
    private ParticleSystem.MinMaxGradient _currentGradient;

    private void Awake() {
        _anim = GetComponent<Animator>();
        _sprite = GetComponent<SpriteRenderer>();
        _audio = GetComponent<AudioSource>();
        _player = GetComponentInParent<PlayerController>();
    }

    private void OnEnable() {
        _player.Jumped += OnJumped;
        _player.Fall += OnFall;
        _player.GroundedChanged += OnGroundedChanged;

        //_moveParticles.Play();
    }

    private void OnDisable() {
        _player.Jumped -= OnJumped;
        _player.Fall -= OnFall;
        _player.GroundedChanged -= OnGroundedChanged;

        //_moveParticles.Stop();
    }

    private void Update() {
        if (_player == null) return;

        DetectGroundColor();

        HandleRunSpeed();
    }

    private void HandleRunSpeed() {
        var inputStrength = Mathf.Abs(_player.FrameInput.x);
        if (inputStrength > 0 && _grounded && !_player._isDashing) {
            _anim.SetBool(RunKey, true);
            //_moveParticles.transform.localScale = Vector3.MoveTowards(_moveParticles.transform.localScale, Vector3.one * inputStrength, 2 * Time.deltaTime);
        } else
            _anim.SetBool(RunKey, false);
    }

    private void OnJumped() {
        _anim.SetTrigger(JumpKey);
        _anim.ResetTrigger(GroundedKey);

        /* if (_grounded) { // Avoid coyote
            SetColor(_jumpParticles);
            SetColor(_launchParticles);
            _jumpParticles.Play();
        } */ //particle systems not currently established
    }

    private void OnFall() {
        Debug.Log("fall");
        _anim.SetTrigger(FallKey);
        _anim.ResetTrigger(JumpKey);
    }

    private void OnGroundedChanged(bool grounded, float impact) {
        _grounded = grounded;

        if (grounded) {
            DetectGroundColor();
            //SetColor(_landParticles);

            _anim.SetTrigger(GroundedKey);
            _anim.ResetTrigger(FallKey);
            //_audio.PlayOneShot(_footsteps[Random.Range(0, _footsteps.Length)]);
            //_moveParticles.Play();

            //_landParticles.transform.localScale = Vector3.one * Mathf.InverseLerp(0, 40, impact);
            //_landParticles.Play();
        } //else
            //_moveParticles.Stop();
    }

    private void DetectGroundColor()  {
        var hit = Physics2D.Raycast(transform.position, Vector3.down, 2);

        if (!hit || hit.collider.isTrigger || !hit.transform.TryGetComponent(out SpriteRenderer r)) return;
        var color = r.color;
        _currentGradient = new ParticleSystem.MinMaxGradient(color * 0.9f, color * 1.2f);
        //SetColor(_moveParticles);
    }

    private void SetColor(ParticleSystem ps) {
        var main = ps.main;
        main.startColor = _currentGradient;
    }

    private static readonly int GroundedKey = Animator.StringToHash("Grounded");
    private static readonly int JumpKey = Animator.StringToHash("Jump");
    private static readonly int FallKey = Animator.StringToHash("Fall");
    private static readonly int RunKey = Animator.StringToHash("Running");
}
