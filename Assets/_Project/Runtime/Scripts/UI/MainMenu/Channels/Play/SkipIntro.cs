using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class SkipIntro : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _skipText;
        private TMP_FontAsset _defaultFont;
        [SerializeField] public UnityEvent _skipEventCall;

        [Space(10)]
        [SerializeField, ReadOnly] private bool _isAksing = false;
        [SerializeField, Min(0)] private float _timeBeforeHide;
        private float _timer = 0;

        private void OnEnable() {
            OptionManager.OnAccessFontUpdated += ChangeFont;
        }
        private void OnDisable() {
            OptionManager.OnAccessFontUpdated -= ChangeFont;
        }

        private void Start() {
            _skipText.text = string.Empty;
            
            _defaultFont = _skipText.font;
            ChangeFont();
        }
        private void Update() {
            if (_timer > 0) {
                _timer -= Time.deltaTime;
                
                if (_timer <= 0) {
                    _isAksing = false;
                    _skipText.text = string.Empty;
                }
            }
        }

        private void ChangeFont() {
            _skipText.font = OptionManager.instance.GetCurrentAccessFont == null ? _defaultFont : OptionManager.instance.GetCurrentAccessFont;
        }
        
        public void CallSkip() {
            if (_isAksing) SkipSequence();
            else ShowText();
        }

        private void ShowText() {
            _isAksing = true;
            _skipText.text = "IGNORER L'INTRO ?";
            _timer = _timeBeforeHide;

        }
        private void SkipSequence() {
            _skipText.text = "PASSAGE DE L'INTRO...";
            _skipEventCall?.Invoke();
        }
    }
}
