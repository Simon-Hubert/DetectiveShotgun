using UnityEngine;
using TMPro;
using System;
using System.Text;
using System.Threading;
using DShotgun.Sound;
using TMPEffects.Components;

namespace DShotgun.Dialogs
{
    public class TextDumbReader
    {
        #region TagList
        private CustomTag[] _customTags = {
            new PitchTag(),
            new SpeedTag(),
            new SoundTag(),
            new WaitTag(),
            new PassTag()
        };
        #endregion

        private TextMeshProUGUI _textBox;
        private TMPAnimator _animator; //anim les lettres au runtime
        private CancellationTokenSource _internInstructionTokenSource = new CancellationTokenSource();

        private TextInstruction _instruction = new TextInstruction();
        public bool HasAutoPassed { get => _instruction.pass; }

        private bool UseAnimator { get => _animator != null && _animator.isActiveAndEnabled; }

        public async Awaitable ComputeTextAsync(string a_text, SOCharacterDialogProfile a_profile, CancellationToken a_cancel) {
            CharacterDialogProfile profileStruct = a_profile.ToStruct;
            _instruction.Reset();

            try {
                #region Init profile & TMP
                float delay = Time.deltaTime;

                if (OptionManager.instance?.GetCurrentAccessFont == null)
                    _textBox.font = profileStruct.DefaultProfile.DefaultFont;
                
                _textBox.color = profileStruct.DefaultProfile.DefaultTextColor(_textBox.color);
                _textBox.fontStyle = profileStruct.DefaultProfile.DefaultFontStyle(_textBox.fontStyle);

                TextSpacing spacing = new TextSpacing();
                spacing = profileStruct.DefaultProfile.DefaultSpacing(spacing);
                _textBox.characterSpacing = spacing.character;
                _textBox.wordSpacing = spacing.word;
                _textBox.lineSpacing = spacing.line;
                _textBox.lineSpacing = spacing.paragraph;
                
                _textBox.text = RemoveCustomTags(a_text);
                _textBox.ForceMeshUpdate();
                if (UseAnimator) {
                    _textBox.maxVisibleCharacters = int.MaxValue;
                    _animator.HideAll(true);
                }
                else {
                    _textBox.maxVisibleCharacters = 0;
                }
                int shown = 0;
                #endregion
                
                // Text Reading Loop
                for (int i = 0; i < a_text.Length; i++) {
                    _instruction.ResetLoop();

                    if (a_text[i] == '<') {
                        string tag = TagsTreatment(a_text, ref profileStruct, ref i);
                        if (tag == "<" || IsLineBreak(tag)) ShowNextCharacter(ref shown);
                    }
                    else if (string.IsNullOrWhiteSpace(a_text[i].ToString())) ShowNextCharacter(ref shown);
                    else {
                        while (profileStruct.typingDelay > delay) {
                            await Awaitable.NextFrameAsync(a_cancel);
                            delay += Time.deltaTime * (OptionManager.instance ? OptionManager.instance.ReadingSpeed : 1);
                        }

                        delay -= profileStruct.typingDelay;

                        ShowNextCharacter(ref shown);

                        if (!profileStruct.typingSound.GetLastValue.IsNull)
                            SoundManager.PlayOneShot(profileStruct.typingSound.GetLastValue);
                    }

                    if (_instruction.wait > 0.0f && !_instruction.instantDisplay) {
                        try {
                            await Awaitable.WaitForSecondsAsync(_instruction.wait, _instruction.internCancelTokenSource.Token);
                        }
                        catch (OperationCanceledException) when (_instruction.instantDisplay) {
                            // Clic du joueur : seule la pause est sautée, la suite du texte s'affiche
                        }
                    }
                    if (_instruction.pass) break;
                    if (_instruction.instantDisplay && profileStruct.typingSpeed.GetLastValue != 0) {
                        profileStruct.typingSpeed.ResetValues();
                        profileStruct.typingSpeed.AddValue(0);
                    }
                }
                
                if (!profileStruct.DefaultProfile.EndTypingSound.IsNull)
                    SoundManager.PlayOneShot(profileStruct.DefaultProfile.EndTypingSound);
            }
            catch (Exception e) {
                Debug.LogWarning($"'DumbReader' : TextTreatment Async was cancelled - {e}");
            }
            finally {

            }
        }

        private void ShowNextCharacter(ref int r_shown) {
            if (r_shown >= _textBox.textInfo.characterCount) return;

            if (UseAnimator) {
                _animator.Show(r_shown, 1, _instruction.instantDisplay);
            }
            else {
                _textBox.maxVisibleCharacters = r_shown + 1;
            }
            r_shown++;
        }

        private bool IsLineBreak(string a_tag) => a_tag.Equals("<br>", StringComparison.OrdinalIgnoreCase);

        private string RemoveCustomTags(string a_text) {
            StringBuilder result = new StringBuilder();
            string defaultColor = "#" + ColorUtility.ToHtmlStringRGB(_textBox.color);
            string textColor = defaultColor;
            for (int i = 0; i < a_text.Length; i++) {
                if (a_text[i] == '<') {
                    int end = a_text.IndexOf('>', i);
                    if (end >= 0) {
                        string tag = a_text.Substring(i, end - i + 1);
                        if (FindCustomTag(tag) != null) {
                            i = end;
                            continue;
                        }

                        if (tag.StartsWith("<color=")) textColor = tag.Substring(7, tag.Length - 8);
                        else if (tag == "</color>") textColor = defaultColor;
                        else if (tag.StartsWith("<palette")) {
                            // <gold> : le reflet part de la couleur actuelle du texte
                            result.Append(tag.Replace("TEXTCOLOR", textColor));
                            i = end;
                            continue;
                        }
                    }
                }
                result.Append(a_text[i]);
            }
            return result.ToString();
        }

        private CustomTag FindCustomTag(string a_tag) {
            foreach (CustomTag check in _customTags) {
                if (check != null && check.IsTag(a_tag)) {
                    return check;
                }
            }
            return null;
        }

        private string TagsTreatment(string a_text, ref CharacterDialogProfile a_profile, ref int r_index){
            int startIndex = r_index;
            StringBuilder tagSB = new StringBuilder();

            for (r_index = r_index; r_index < a_text.Length; r_index++) {
                tagSB.Append(a_text[r_index]);

                if (a_text[r_index] == '>') {
                    break;
                }
            }

            string tag = tagSB.ToString();

            if (tag[^1] == '>') {
                CustomTag custom = FindCustomTag(tag);

                if (custom != null) {
                    switch (custom.GetType) {
                        case CustomTagsType.ProfileTag :
                            custom.ChangeProfileValue(tag, ref a_profile);
                            return "";
                        case CustomTagsType.InstructionTag :
                            custom.ChangeInstructionValue(tag, ref _instruction);
                            return "";


                        case CustomTagsType.None :
                        default :
                            r_index = startIndex;
                            return "<";
                    }
                }
                else {
                    // Si les Font forcés sont activés
                    if (OptionManager.instance?.GetCurrentAccessFont != null) {
                        if (tag.StartsWith("<font") ||
                            tag.StartsWith("</font") ||
                            tag.StartsWith("<color") ||
                            tag.StartsWith("</color")) tag = string.Empty;
                    }
                    
                    return tag;
                }
            }
            else {
                r_index = startIndex;
                return "<";
            }
        }

        public TextDumbReader() {
            _textBox = null;
        }
        public TextDumbReader(TextMeshProUGUI a_textBox) {
            _textBox = a_textBox;
            if (_textBox != null) _animator = _textBox.GetComponent<TMPAnimator>();
        }

        public void InstantDisplayAll() {
            _instruction.instantDisplay = true;
            _instruction.internCancelTokenSource.Cancel();
        }
    }

    [Serializable]
    public struct TextInstruction
    {
        // Loop Reset values
        public bool pass;
        public float wait;

        // Complete Reset values
        public bool instantDisplay;
        public CancellationTokenSource internCancelTokenSource;

        public void ResetLoop() {
            pass = false;
            wait = 0;
        }
        public void Reset() {
            ResetLoop();

            instantDisplay = false;
            internCancelTokenSource = new CancellationTokenSource();
        }
    }
}
