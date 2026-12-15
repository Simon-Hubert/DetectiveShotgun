using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;

namespace DShotgun
{
    public class FalseVideoTimer : MonoBehaviour {
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private TextMeshProUGUI[] _duplicateText;
        [SerializeField] private float _multiplier = 1.0f;
        public float Multiplier { get => _multiplier; set => _multiplier = value; }

        [Space(10)]
        [SerializeField, ReadOnly] private float _count = 0;
        [SerializeField, ReadOnly] private int _seconds, _minutes, _hours;
        
        [Space(7)]
        [SerializeField] private bool _isCounting = false;
        public bool IsCounting { get => _isCounting; }
        [SerializeField] private bool _show = true;
        public bool IsShown { get => _show; }
        
        private void SetTimerText()
        { 
            _timerText.text = _show ? $"{GetHoursDisplay}:{_minutes.ToString("D2")}:{_seconds.ToString("D2")}" : string.Empty;
            
            foreach (var text in _duplicateText) text.text = _timerText.text;
        }
        private string GetHoursDisplay { get => _hours > 99 ? _hours.ToString() : _hours.ToString("D2"); }

        private void Start() {
            Reset();
        }
        
        [Button]
        public void Play() {
            _isCounting = true;
        }
        [Button]
        public void Stop() {
            _isCounting = false;
        }
        [Button]
        public void Reset() {
            _seconds = 0;
            _minutes = 0;
            _hours = 0;

            Stop();
            SetTimerText();
        }

        [Button]
        public void Hide() {
            _show = false;
            SetTimerText();
        }
        [Button]
        public void Show() {
            _show = true;
            SetTimerText();
        }

        private void Update() {
            if (!_isCounting) return;

            _count = Mathf.Max(_count + Time.deltaTime * Multiplier, 0);

            if (_count >= 60.0f) {
                _count -= 60.0f;
                _minutes += 1;
            }
            if (_minutes >= 60) {
                _minutes -= 60;
                _hours += 1;
            }
            _seconds = Mathf.FloorToInt(_count);
            
            SetTimerText();
        }
    }
}
