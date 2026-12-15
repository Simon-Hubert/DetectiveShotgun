using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading;

namespace DShotgun.Dialogs
{
    public class ChaseDialogsDisplayer : CommentDisplayer
    {
        [Header("Textbox")] 
        [SerializeField] protected Image _leftNameSprite;
        [Space(7)]
        [SerializeField] protected Sprite _blankNameSprite;
        
        [SerializeField] protected TextMeshProUGUI _leftNameText;
        protected Vector2 _leftNamePos, _rightNamePos;
        [Space(7)]
        [SerializeField] protected Vector2 _nameSpriteOffset = new Vector2(0, -20.0f);
        [Space(10)]
        [SerializeField] private SOCharacterDialogProfile _detectiveDialogProfile;

        protected void Start() {
            _leftNamePos = _leftNameSprite.transform.position;
        }

        public override async Awaitable DisplayAsync(CharacterDialogData a_dialogData, CancellationToken a_cancel)
        {
            try {
                if (_displayState == TextDisplayState.Closed)
                    ShowCanvas = true;
                
                a_dialogData = _listOfTextID[0].dialogData;
                if (_speakersName) _speakersName.text = "Détective Shotgun";
                DisplaySpeaker(a_dialogData);
            
                _displayState = TextDisplayState.Writing;
                await _dumbReader.ComputeTextAsync(a_dialogData.Text, GetProfile(a_dialogData), a_cancel);

                if (!_dumbReader.HasAutoPassed) {
                    _displayState = TextDisplayState.Idle;
                    await Awaitable.WaitForSecondsAsync(_defaultTimeToHide, a_cancel);
                }

                GroupID = 0;
                ShowCanvas = false;
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Compute Comment Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogWarning($"'{name}' : Compute Comment Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }

        protected void DisplaySpeaker(CharacterDialogData a_dialogData)
        {
            SOCharacterDialogProfile profile = GetProfile(a_dialogData);
            
            _leftNameText.text = "";
            
            _leftNameSprite.sprite = profile.CharaNameSprite;
            _leftNameSprite.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            _leftNameText.text = profile.NameDisplayedAsTMP ? a_dialogData.Name : "";
            
            _leftNameSprite.transform.position = _leftNamePos;
        }

        public override void AddNewComment(CharacterDialogData a_dialogData, int a_id)
        {
            _listOfTextID.Add(new CommentData(a_dialogData, a_id));
        }
    }
}
