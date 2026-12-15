using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class PhoneClick : MonoBehaviour
    {
        [SerializeField] private float _force = 100f;
        [SerializeField] private float _gravityScale = 1f;
        [SerializeField] private float _maxSpeed = 50f;
        [SerializeField, MinMaxSlider(50, 300)] private Vector2 _sideForceOffset;
        [SerializeField, MinMaxSlider(0, 100)] private Vector2 _upForceRandomFactor;
        [SerializeField] private float _maxSideForceRandom;
        [SerializeField] private float _maxAngularSpeed = 30;
        
        private float _angularSpeed;

        private Vector2 _accel;
        private Vector2 _speed;

        private bool _firstClick = true;
        private bool _simulated = false;
        private bool _stopped = false;
        private bool _isRestarting = false;
        private Vector3 _originalPos;

        [SerializeField] private UnityEvent _onFirstClicked;
        [FormerlySerializedAs("_onRestart")] [SerializeField] private UnityEvent _onBeginRestart;
        [SerializeField] private UnityEvent _onEndRestart;

#if PHONE_STOP
        private bool _wasOverDialogFrame = false;
        private const float _dialogFrameTop = 450;
#endif
        

        private void Start()
        {
            _originalPos = transform.position;
        }

        private void FixedUpdate()
        {
            
#if!PHONE_STOP
            if(transform.position.x < 0) {
                _ = ReStartAsync();
            }
            if(transform.position.x > 1920) {
                _ = ReStartAsync();
            }
            if(transform.position.y < 0) {
                _ = ReStartAsync();
            }
#endif

#if PHONE_STOP
            if (!_stopped) {
                if (!_wasOverDialogFrame && transform.position.y > _dialogFrameTop) _wasOverDialogFrame = true;
                if (_wasOverDialogFrame) {
                    if (transform.position.y < _dialogFrameTop) {
                        if (_speed.y < 5f) {
                            _speed.y = -_speed.y * 0.7f;
                            _angularSpeed = _angularSpeed * 0.7f;
                            return;
                        }

                        if (_speed.y < Mathf.Epsilon) {
                            return;
                        }
                    }
                }
            }
#endif
            
            if (!_simulated) return;
            _accel = Vector2.down * (9.81f * _gravityScale);
            _speed += _accel * Time.fixedDeltaTime;
            _angularSpeed = _angularSpeed - 0.5f * Time.fixedDeltaTime * _angularSpeed;
            if (_speed.y < 0)
            {
                _speed.y = Mathf.Clamp(_speed.y, -_maxSpeed, 0f);
            }
            transform.position += (Vector3)_speed * Time.fixedDeltaTime;
            transform.Rotate(0,0,_angularSpeed*Time.fixedDeltaTime);
            

        }


        public void OnClick()
        {
            if (_stopped) return;
            CheckFirstClick();
            float p = (Mathf.InverseLerp(0, 1920, transform.position.x) - 0.5f)*2f;
            float randomUpForceFactor = Random.Range(_upForceRandomFactor.x, _upForceRandomFactor.y);
            float sideForceSet = Mathf.Lerp(_sideForceOffset.x, _sideForceOffset.y, Mathf.Abs(p)) * -Mathf.Sign(p);
            float sideForceRandom = Random.Range(-_maxSideForceRandom, _maxSideForceRandom)*(1-Mathf.Abs(p));
            float sideForce = sideForceSet + sideForceRandom;
            _speed = Vector2.up * (_force+randomUpForceFactor)+ Vector2.right * sideForce;
            _angularSpeed = sideForce;
        }

        private void CheckFirstClick()
        {
            if (_firstClick)
            {
                _firstClick = false;
                OnFirstClick();
            }
        }

        private void OnFirstClick()
        {
            _simulated = true;
            _onFirstClicked?.Invoke();
        }

        public void Stop()
        {
            _stopped = true;
        }

        private async Awaitable ReStartAsync()
        {
            if(_stopped || _isRestarting) return;
            try {
                _isRestarting = true;
                _onBeginRestart?.Invoke();
                _firstClick = true;
                await Awaitable.WaitForSecondsAsync(1.5f);
                _simulated = false;
                transform.position = _originalPos;
                transform.rotation = Quaternion.Euler(0, 0, 0);
                _onEndRestart?.Invoke();
                _isRestarting = false;
            }
            catch(Exception e)
            {
                Debug.Log(e.Message);
            }
        }
    }
}
