using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DShotgun.Dialogs
{
    public class DialogsDisplayer : ATextDisplayer
    {
        [Header("Textbox")]
        [SerializeField] private DialogsTextBoxVisual _textBoxVisual;
        [SerializeField] protected Image _dialogContinueIcon;

        [Space(10)]
        [SerializeField] private float _waitBeforeIcon = 0.5f;

        protected bool _skipShotCharacter = false;

        protected void Start() {
        }

        public override bool ShowCanvas {
            get => _displayParent.activeSelf;
            set {
                _displayState = value ? TextDisplayState.Idle : TextDisplayState.Closed;
                _displayParent.SetActive(value);

                if (GameManager.CurrentState == GameState.Transition) return;
                GameManager.SwitchState(value ? GameState.Dialogue : GameState.Playing);
            }
        }

        public async Awaitable HideCanvasClean() {
            try {
                _displayState = TextDisplayState.Closing;
                await _textBoxVisual.HideDialogVisual(new CancellationTokenSource().Token);
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Compute Dialog Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogWarning($"'{name}' : Compute Dialog Async was cancelled - {e}", gameObject);
            }
            finally {
                ShowCanvas = false;
            }
        }
        
        public override async Awaitable DisplayAsync(CharacterDialogData a_dialogData, CancellationToken a_cancel) {
            try {
                SOCharacterDialogProfile profile = GetProfile(a_dialogData);

                while (_displayState == TextDisplayState.Closing) await Awaitable.NextFrameAsync();
                
                if (_displayState == TextDisplayState.Closed) {
                    ShowCanvas = true;
                    ContinueButtonState(false);
                    await _textBoxVisual.ShowDialogVisual(a_dialogData, profile, a_cancel);
                }
                else {
                    ContinueButtonState(false);
                    await _textBoxVisual.DisplayDialogVisual(a_dialogData, profile, a_cancel);
                }
                
                await Awaitable.NextFrameAsync(a_cancel);
                
                _displayState = TextDisplayState.Writing;
                _skipShotCharacter = false;
                await _dumbReader.ComputeTextAsync(a_dialogData.Text, profile, a_cancel);

                if (!_dumbReader.HasAutoPassed && !_skipShotCharacter) {
                    await Awaitable.WaitForSecondsAsync(_waitBeforeIcon, a_cancel);
                    ContinueButtonState(true);
                    _displayState = TextDisplayState.Waiting;
                }
                else {
                    _displayState = TextDisplayState.Idle;
                }
                
                while (_displayState == TextDisplayState.Waiting && !_skipShotCharacter) {
                    await Awaitable.NextFrameAsync(a_cancel);
                }
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Compute Dialog Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogWarning($"'{name}' : Compute Dialog Async was cancelled - {e}", gameObject);
            }
            finally {
                ContinueButtonState(false);
                
                if (_displayState != TextDisplayState.Closed)
                    a_dialogData.Callback();
            }
        }

        public override void ActionNextState() {
            if (_displayState == TextDisplayState.Writing) _dumbReader.InstantDisplayAll();
            if (_displayState == TextDisplayState.Waiting) _displayState = TextDisplayState.Idle;
        }
        public override void ActionNextStep() {
            if (_displayState == TextDisplayState.Writing) _dumbReader.InstantDisplayAll();
            _skipShotCharacter = true;
        }

        protected void ContinueButtonState(bool a_show) {
            _dialogContinueIcon.enabled = a_show;
        }
    }
}
