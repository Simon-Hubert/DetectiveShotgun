using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace DShotgun
{
    public class OptionAccessibilityMenu : MonoBehaviour
    {
        #region ReadingSpeed
        
        [Header("Reading Speed")]
        [FormerlySerializedAs("_valueText")] [SerializeField] private TextMeshProUGUI _readValueText;
        [FormerlySerializedAs("_plusButton")] [SerializeField] private Button _readPlusButton;
        [FormerlySerializedAs("_minusButton")] [SerializeField] private Button _readMinusButton;

        public void ReadSpeedPlus() {
            OptionManager.instance.ReadingSpeed += 0.1f;
            ReadSpeedUpdate();
        }
        public void ReadSpeedMinus() {
            OptionManager.instance.ReadingSpeed -= 0.1f;
            ReadSpeedUpdate();
        }

        private void ReadSpeedUpdate() {
            _readValueText.text = OptionManager.instance.ReadingSpeed.ToString("f1");
            
            if (OptionManager.instance.ReadingSpeed >= 0.99f)
                _readPlusButton.interactable = false;
            else
                _readPlusButton.interactable = true;
            
            if (OptionManager.instance.ReadingSpeed <= 0.11f)
                _readMinusButton.interactable = false;
            else
                _readMinusButton.interactable = true;
        }
        #endregion

        #region AccessFont

        [Header("Accessibility Font")]
        [SerializeField] private TextMeshProUGUI _fontValueText;
        [SerializeField, ReadOnly] private TMP_FontAsset _optionDisplayedFont;
        [SerializeField] private Button _fontNextButton;
        [SerializeField] private Button _fontPreviousButton;
        [Space(7)]
        [SerializeField, ReadOnly] private string[] _fontList;
        [SerializeField, ReadOnly] private int _fontListIndex = 0;

        public void FontAccessNext() {
            _fontListIndex = Math.Min(_fontListIndex + 1, _fontList.Length - 1);
            OptionManager.instance.SetAccessFont(_fontList[_fontListIndex]);

            FontAccessUpdate();
        }
        public void FontAccessPrevious() {
            _fontListIndex = Math.Max(_fontListIndex - 1, 0);
            OptionManager.instance.SetAccessFont(_fontList[_fontListIndex]);

            FontAccessUpdate();
        }
        
        private void FontAccessUpdate() {
            _fontValueText.text = _fontList.Length > 0 ? _fontList[_fontListIndex].ToLower() : "default";
            
            _fontValueText.font = OptionManager.instance.GetCurrentAccessFont;
            if (_fontValueText.font == null) _fontValueText.font = _optionDisplayedFont;
            
            if (_fontListIndex >= _fontList.Length -1)
                _fontNextButton.interactable = false;
            else
                _fontNextButton.interactable = true;
            
            if (_fontListIndex <= 0)
                _fontPreviousButton.interactable = false;
            else
                _fontPreviousButton.interactable = true;
        }
        #endregion
        
        #region AutoSkip
        [Header("Auto Skip")]
        [SerializeField] private Toggle _autoSkipToggle;
        [SerializeField, ReadOnly] private bool _autoSkipActive = true;
        
        public void AutoSkipToggle() {
            _autoSkipActive = !_autoSkipActive;
            OptionManager.instance.AutoSkipActivated = _autoSkipActive;
        }
        #endregion
        
        #region Drag&Drop
        [Header("Drag & Drop")]
        [SerializeField] private Toggle _dragNDropToggle;
        [SerializeField, ReadOnly] private bool _dragNDropActive = true;
        
        public void DragNDropToggle() {
            _dragNDropActive = !_dragNDropActive;
            OptionManager.instance.SetItemIsDrag = _dragNDropActive;
        }
        #endregion
        
        private void Start() {
            ReadSpeedUpdate();

            _fontList = OptionManager.instance.GetAccessLabelArray();
            _optionDisplayedFont = _fontValueText.font;
            FontAccessUpdate();

            _autoSkipToggle.isOn = _autoSkipActive;
            OptionManager.instance.AutoSkipActivated = _autoSkipActive;
            
            _dragNDropToggle.isOn = _dragNDropActive;
            OptionManager.instance.SetItemIsDrag = _dragNDropActive;
        }
    }
}
