using System;
using System.Threading;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using HierarchySequences;

namespace DShotgun.Dialogs
{
    
    [Serializable]
    public class DialogsTextBoxVisual : MonoBehaviour
    {
        [Header("TextBoxes")]
        [SerializeField] private TextMeshProUGUI _text;
        [Space(7)]
        [SerializeField] private Transform _frontTextBox;
        [SerializeField] private Transform _backTextBox;
        
        [Space(7)]
        [SerializeField] private TextBoxesVisual _textBoxA;
        [SerializeField] private TextBoxesVisual _textBoxB;
        [Space(10)]
        [SerializeField] private DialogsCharacterDisplay _characters;

        [Header("Default Values")]
        [SerializeField] private Color _defaultFolderColor;
        [SerializeField] private float _waitDelayAfterAnim = 0.5f;
        
        [Header("Visuals")]
        [SerializeField] private Sequence _inTransition;
        [SerializeField] private Sequence _outTransition;
        [Space(10)]
        [SerializeField] private Sprite[] _leftFoldersSprites;
        private Sprite GetRandomLeftSprite() => _leftFoldersSprites[Random.Range(0, _leftFoldersSprites.Length)];
        [SerializeField] private Sprite[] _rightFoldersSprites;
        private Sprite GetRandomRightSprite() => _rightFoldersSprites[Random.Range(0, _rightFoldersSprites.Length)];
        private Sprite GetFolderSprite(CharaPos a_posing) => GetFolderSprite((int)a_posing);
        private Sprite GetFolderSprite(int a_posing) {
            switch (a_posing) {
                case (int)CharaPos.RIGHT :
                case (int)CharaPos.MIDDLE :
                    return GetRandomRightSprite();
                
                case (int)CharaPos.LEFT :
                default :
                    return GetRandomLeftSprite();
            }
        }
        
        //Local Values
        [Header("Values")]
        [SerializeField, ReadOnly] private CharacterDialogData _lastDialogData;
        private bool _isAFront = true;
        private Vector2 _textLocalPos;


        private void Start() {
            _text.transform.SetParent(_isAFront ? _textBoxA.textZoneImg.transform : _textBoxB.textZoneImg.transform);
            _textLocalPos = _text.transform.localPosition;
        }

        public async Awaitable ShowDialogVisual(CharacterDialogData a_dialogData, SOCharacterDialogProfile a_profile, CancellationToken a_cancel) {
            try {
                SetTextBoxZPos(true);
                
                _textBoxA.InPosImmediate();
                _textBoxB.OutPosImmediate();

                DialogsNametagVisual nametag = _textBoxA.PrepareNametag(a_dialogData.SpeakingCharacterID);
                
                Debug.Log($"DIALOG SHOW VISUAL");
                
                List<Awaitable> tasks = new List<Awaitable>();
                tasks.Add(_inTransition.ExecuteAsync());
                tasks.Add(_characters.DisplayCharactersVisualAsync(a_dialogData, a_cancel));
                _ = nametag.ShowNametagAsync(a_profile.CharaNameSprite, a_profile.NameDisplayedAsTMP ? a_dialogData.Name : "", a_cancel);
                
                await WaitParallelAsync(tasks, a_cancel);
                await Awaitable.WaitForSecondsAsync(_waitDelayAfterAnim, a_cancel);
                
                _lastDialogData = a_dialogData;
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Show Dialog Visual Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Show Dialog Visual Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }
        public async Awaitable HideDialogVisual(CancellationToken a_cancel) {
            try {
                List<Awaitable> tasks = new List<Awaitable>();
                tasks.Add(_outTransition.ExecuteAsync());
                tasks.Add(_characters.HideCharactersVisualAsync(a_cancel));
                
                await WaitParallelAsync(tasks, a_cancel);
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Hide Dialog Visual Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Hide Dialog Visual Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }

        
        public async Awaitable DisplayDialogVisual(CharacterDialogData a_dialogData, SOCharacterDialogProfile a_profile, CancellationToken a_cancel) {
            try {
                Debug.Log($"DIALOG CONTINUE VISUAL");
                
                if (_lastDialogData.DialogProfile == a_dialogData.DialogProfile &&
                    _lastDialogData.SpeakingCharacterID == a_dialogData.SpeakingCharacterID) {
                    await _characters.DisplayCharactersVisualAsync(a_dialogData, a_cancel);
                }
                else {
                    List<Awaitable> tasks = new List<Awaitable>();
                    
                    if (_isAFront) {
                        DialogsNametagVisual nametag = _textBoxB.PrepareNametag(a_dialogData.SpeakingCharacterID);
                        _textBoxB.backgroundImg.sprite = GetFolderSprite(a_dialogData.SpeakingCharacterID);
                        
                        tasks.Add(_textBoxA.outTransition.ExecuteAsync());
                        tasks.Add(_textBoxB.inTransition.ExecuteAsync());
                        tasks.Add(_characters.DisplayCharactersVisualAsync(a_dialogData, a_cancel));
                        tasks.Add(nametag.ShowNametagAsync(a_profile.CharaNameSprite, a_profile.NameDisplayedAsTMP ? a_dialogData.Name : "", a_cancel));
                    }
                    else {
                        DialogsNametagVisual nametag = _textBoxA.PrepareNametag(a_dialogData.SpeakingCharacterID);
                        _textBoxA.backgroundImg.sprite = GetFolderSprite(a_dialogData.SpeakingCharacterID);
                        
                        tasks.Add(_textBoxB.outTransition.ExecuteAsync());
                        tasks.Add(_textBoxA.inTransition.ExecuteAsync());
                        tasks.Add(_characters.DisplayCharactersVisualAsync(a_dialogData, a_cancel));
                        tasks.Add(nametag.ShowNametagAsync(a_profile.CharaNameSprite, a_profile.NameDisplayedAsTMP ? a_dialogData.Name : "", a_cancel));
                    }
                    
                    await WaitParallelAsync(tasks, a_cancel);

                    InvertTextBoxZPos();
                }
                
                await Awaitable.WaitForSecondsAsync(_waitDelayAfterAnim, a_cancel);
                _lastDialogData = a_dialogData;
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Display Dialog Visual Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Display Dialog Visual Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }

        private void InvertTextBoxZPos() => SetTextBoxZPos(!_isAFront);
        private void SetTextBoxZPos(bool a_isAFront) {
            _isAFront = a_isAFront;

            if (_isAFront) {
                _textBoxA.transform.SetParent(_frontTextBox);
                _textBoxB.transform.SetParent(_backTextBox);
            }
            else {
                _textBoxB.transform.SetParent(_frontTextBox);
                _textBoxA.transform.SetParent(_backTextBox);
            }

            _text.text = "";
            _text.transform.SetParent(_isAFront ? _textBoxA.textZoneImg.transform : _textBoxB.textZoneImg.transform);
            _text.transform.localPosition = _textLocalPos;
        }
        
        
        public static async Awaitable WaitParallelAsync(List<Awaitable> a_tasks, CancellationToken a_cancel)
        {
            try {
                int remaining = a_tasks.Count;
                foreach (var task in a_tasks) {
                    _ = AwaitTask(task);
                }
                
                async Awaitable AwaitTask(Awaitable t) {
                    try {
                        await t;
                    }
                    finally {
                        remaining--;
                    }
                }
                
                while (remaining > 0) {
                    await Awaitable.NextFrameAsync(a_cancel);
                }
            }
            catch (OperationCanceledException) {
                
            }
        }
    }
}
