using System;
using System.Threading;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace DShotgun.Dialogs
{
    public class DialogsCharacterVisual : MonoBehaviour
    {
        private enum CharaState {
            Hidden = 0,
            Listener = 1,
            Speaker = 2
        }
        
        [Serializable]
        private struct StateInfos {
            [SerializeField] private Color _targetColor;
            public Color GetColor => _targetColor;
            
            [SerializeField] private float _targetScale;
            public float GetScale => _targetScale;
            
            [SerializeField] private Vector2 _targetPosOffset;
            public Vector2 GetPosOffset => _targetPosOffset;

            [SerializeField] private AnimationCurve _curve;
            public float GetEvaluate(float percent) => _curve.Evaluate(percent);
        }

        [Header("Components")]
        [SerializeField] private Image _charaRdr;
        [SerializeField] private EventTrigger _charaTrigr;
        public bool SetEventTrigger { get => _charaTrigr.enabled; set => _charaTrigr.enabled = value; }

        [Space(7)]
        [SerializeField, ReadOnly] private Vector2 _initPos;
        [SerializeField, ReadOnly] private Vector2 _initScale;

        [Header("States")]
        [SerializeField, ReadOnly] private CharaState _currentState;
        [Space(10)]
        [SerializeField] private StateInfos _hidden;
        [SerializeField] private StateInfos _listener;
        [SerializeField] private StateInfos _speaker;
        [Space(7)]
        [SerializeField] private StateInfos _sameState;

        private StateInfos GetStateInfos(CharaState a_state) {
            switch (a_state) {
                case CharaState.Listener :
                    return _listener;
                case CharaState.Speaker :
                    return _speaker;
                
                case CharaState.Hidden :
                default :
                    return _hidden;
            }
        }

        
        private void Start() {
            _initPos = _charaRdr.transform.localPosition;
            _initScale = _charaRdr.transform.localScale;
            
            _charaRdr.color = _hidden.GetColor;
            _currentState = CharaState.Hidden;
            _charaTrigr.enabled = false;
        }

        private CharaState DetermineNextState(bool a_isSpeaker, Sprite a_sprite) {
            if (a_sprite == null) {
                return CharaState.Hidden;
            }
            else {
                return a_isSpeaker ? CharaState.Speaker : CharaState.Listener;
            }
        }

        public void ChangeSpriteImmediate(bool a_isSpeaker, Sprite a_sprite) {
            _currentState = DetermineNextState(a_isSpeaker, a_sprite);
            StateInfos target = GetStateInfos(_currentState);
            
            _charaRdr.color = target.GetColor;
            _charaRdr.transform.localPosition = _initPos + target.GetPosOffset;
            _charaRdr.transform.localScale = _initScale * target.GetScale;
            _charaRdr.sprite = a_sprite;
        }
        public async Awaitable ChangeSpriteAsync(bool a_isSpeaker, Sprite a_sprite, float a_time, CancellationToken a_cancel) {
            try {
                CharaState next = DetermineNextState(a_isSpeaker, a_sprite);

                // Display sprite
                if (next != _currentState) {
                    await StateTransitionAsync(next, a_sprite, a_time, a_cancel);
                }
                else {
                    _charaRdr.sprite = a_sprite;
                }
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Change Sprite Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogWarning($"'{name}' : Change Sprite Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }

        private async Awaitable StateTransitionAsync(CharaState a_nextState, Sprite a_sprite, float a_time, CancellationToken a_cancel) {
            try {
                StateInfos start = GetStateInfos(_currentState);
                StateInfos target = GetStateInfos(a_nextState);

                if (a_nextState != CharaState.Hidden) _charaRdr.sprite = a_sprite;

                float timer = 0;
                while (timer < a_time && a_time != 0) {
                    _charaRdr.color = Color.Lerp(start.GetColor, target.GetColor, target.GetEvaluate(timer / a_time));

                    _charaRdr.transform.localPosition = Vector2.Lerp(_initPos + start.GetPosOffset,
                        _initPos + target.GetPosOffset, target.GetEvaluate(timer / a_time));
                    _charaRdr.transform.localScale = Vector2.Lerp(_initScale * start.GetScale,
                        _initScale * target.GetScale, target.GetEvaluate(timer / a_time));

                    await Awaitable.NextFrameAsync(a_cancel);
                    timer += Time.deltaTime;
                }

                _charaRdr.color = target.GetColor;
                _charaRdr.transform.localPosition = _initPos + target.GetPosOffset;
                _charaRdr.transform.localScale = _initScale * target.GetScale;

                _currentState = a_nextState;
            }
            catch {
                
            }
            finally{
                
            }
        }
    }
}