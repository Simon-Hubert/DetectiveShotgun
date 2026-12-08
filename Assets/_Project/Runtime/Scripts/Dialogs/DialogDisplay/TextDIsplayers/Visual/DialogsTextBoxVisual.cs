using System;
using System.Threading;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun.Dialogs
{
    public class DialogsTextBoxVisual : MonoBehaviour 
    {
        [Header("TextBoxes")]
        [SerializeField] private Transform _frontTextBox;
        [SerializeField] private Transform _backTextBox;
        
        [Space(7)]
        [SerializeField] private TextBoxesVisual _textBoxA;
        [SerializeField] private TextBoxesVisual _textBoxB;                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               
        [Space(7)]
        [SerializeField] private Image _decoyBackground;
        
        [Space(10)]
        [SerializeField] private DialogsCharacterDisplay _characters;

        [Header("Deafult Values")]
        [SerializeField] private Color _defaultFolderColor;
        [SerializeField] private int _defaultOrderInLayer;
        
        [Header("Transitions")]

        //Local Values
        [SerializeField, ReadOnly] private CharacterDialogData _lastDialogData;
        private bool _isAFront = true;
        
        public async Awaitable DisplayDialogVisual(CharacterDialogData a_dialogData, CancellationToken a_cancel) {
            try {
                if (_lastDialogData.DialogProfile == a_dialogData.DialogProfile) {
                    await _characters.DisplayCharactersVisualAsync(a_dialogData, a_cancel);
                }
                else {
                    //await _textBoxTransition.ExecuteAsync();
                }
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Display Characters Visual Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Display Characters Visual Async was cancelled - {e}", gameObject);
            }
            finally {
                _lastDialogData = a_dialogData;
            }
        }
    }
}
