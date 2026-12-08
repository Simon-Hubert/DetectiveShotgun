using System;
using System.Threading;
using UnityEngine;

namespace DShotgun.Dialogs
{
    public class DialogsCharacterDisplay : MonoBehaviour
    {
        [SerializeField] protected DialogsCharacterVisual _leftChara,_middleChara,_rightChara;
        protected DialogsCharacterVisual GetCharaVisual(CharaPos a_posing) {
            switch (a_posing) {
                case CharaPos.LEFT:
                    return _leftChara;
                case CharaPos.MIDDLE:
                    return _middleChara;
                case CharaPos.RIGHT:
                    return _rightChara;
                default :
                    return null;
            }
        }
        protected DialogsCharacterVisual GetCharaVisual(int a_posing) {
            switch (a_posing) {
                case (int)CharaPos.LEFT:
                    return _leftChara;
                case (int)CharaPos.MIDDLE:
                    return _middleChara;
                case (int)CharaPos.RIGHT:
                    return _rightChara;
                default :
                    return null;
            }
        }

        [SerializeField, Min(0)] private float _transitionTime = 1f;


        public async Awaitable DisplayCharactersVisualAsync(CharacterDialogData a_dialogData, CancellationToken a_cancel) {
            try {
                DisplayCharacter(CharaPos.LEFT, a_dialogData.Left, a_dialogData, a_cancel);
                DisplayCharacter(CharaPos.MIDDLE, a_dialogData.Middle, a_dialogData, a_cancel);
                DisplayCharacter(CharaPos.RIGHT, a_dialogData.Right, a_dialogData, a_cancel);

                await Awaitable.WaitForSecondsAsync(_transitionTime);

                GetCharaVisual(a_dialogData.SpeakingCharacterID).SetEventTrigger = true;
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Display Characters Visual Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Display Characters Visual Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }

        private void DisplayCharacter(CharaPos a_posing, Sprite a_sprite, CharacterDialogData a_dialogData, CancellationToken a_cancel) {
            DialogsCharacterVisual visual = GetCharaVisual(a_posing);
            
            visual.SetEventTrigger = false;
            _ = visual.ChangeSpriteAsync(a_dialogData.SpeakingCharacterID == (int)a_posing ? true : false, a_sprite, _transitionTime, a_cancel);
        }
    }
}