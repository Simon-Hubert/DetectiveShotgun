using System;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class VolumeOptionSection : MonoBehaviour
    {
        [SerializeField] private SegmentedProgressionBar _progressionBar;
        [SerializeField] private int _currentValue = 0;
        [Space(7)]
        [SerializeField] private Button _plusButton;
        [SerializeField] private Button _minusButton;
        
        public float VolumePlus() {
            _currentValue = Math.Min(_currentValue + 1, _progressionBar.BarSize);
            
            float volume = (float)_currentValue / _progressionBar.BarSize;
            _progressionBar.ChangeValue(volume);

            FontAccessUpdate();
            return volume;
        }
        public float VolumeMinus() {
            _currentValue = Math.Max(_currentValue - 1, 0);
            
            float volume = (float)_currentValue / _progressionBar.BarSize;
            _progressionBar.ChangeValue(volume);

            FontAccessUpdate();
            return volume;
        }

        public float VolumeSet(float a_value) {
            _currentValue = Mathf.CeilToInt(Mathf.Clamp01(a_value) * _progressionBar.BarSize);
            
            float volume = (float)_currentValue / _progressionBar.BarSize;
            _progressionBar.ChangeValue(volume);

            FontAccessUpdate();
            return volume;
        }
        
        private void FontAccessUpdate() {
            if (_currentValue >= _progressionBar.BarSize)
                _plusButton.interactable = false;
            else
                _plusButton.interactable = true;
            
            if (_currentValue <= 0)
                _minusButton.interactable = false;
            else
                _minusButton.interactable = true;
        }
    }
}
