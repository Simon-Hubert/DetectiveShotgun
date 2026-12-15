using System;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

namespace DShotgun.Dialogs
{
    public class DialogsCharacterDisplay : MonoBehaviour
    {
        [SerializeField] protected DialogsCharacterVisual _leftChara,_middleChara,_rightChara;

        protected DialogsCharacterVisual GetCharaVisual(CharaPos a_posing) {
            return GetCharaVisual((int)a_posing);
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


        public async Awaitable HideCharactersVisualAsync(CancellationToken a_cancel) {
            try {
                List<Awaitable> tasks = new List<Awaitable>();
                
                tasks.Add(DisplayCharacterAsync(CharaPos.LEFT, null, false, a_cancel));
                tasks.Add(DisplayCharacterAsync(CharaPos.MIDDLE, null, false, a_cancel));
                tasks.Add(DisplayCharacterAsync(CharaPos.RIGHT, null, false, a_cancel));

                await DialogsTextBoxVisual.WaitParallelAsync(tasks, a_cancel);
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Hide Characters Visual Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Hide Characters Visual Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }
        public async Awaitable DisplayCharactersVisualAsync(CharacterDialogData a_dialogData, CancellationToken a_cancel) {
            try {
                List<Awaitable> tasks = new List<Awaitable>();
                
                tasks.Add(DisplayCharacterAsync(CharaPos.LEFT, a_dialogData.Left, a_dialogData, a_cancel));
                tasks.Add(DisplayCharacterAsync(CharaPos.MIDDLE, a_dialogData.Middle, a_dialogData, a_cancel));
                tasks.Add(DisplayCharacterAsync(CharaPos.RIGHT, a_dialogData.Right, a_dialogData, a_cancel));

                await DialogsTextBoxVisual.WaitParallelAsync(tasks, a_cancel);

                DialogsCharacterVisual speaker = GetCharaVisual(a_dialogData.SpeakingCharacterID);
                if (speaker != null) speaker.SetEventTrigger = true;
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

        private async Awaitable DisplayCharacterAsync(CharaPos a_posing, Sprite a_sprite, CharacterDialogData a_dialogData, CancellationToken a_cancel) {
            await DisplayCharacterAsync(a_posing, a_sprite, a_dialogData.SpeakingCharacterID == (int)a_posing ? true : false, a_cancel);
        }
        private async Awaitable DisplayCharacterAsync(CharaPos a_posing, Sprite a_sprite, bool a_isSpeaker, CancellationToken a_cancel) {
            try
            {
                DialogsCharacterVisual visual = GetCharaVisual(a_posing);

                visual.SetEventTrigger = false;
                await visual.ChangeSpriteAsync(a_isSpeaker, a_sprite, _transitionTime, a_cancel);
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Display Character Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Display Character Async was cancelled - {e}", gameObject);
            }
        }
    }
}