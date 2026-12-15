using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class OptionManager : MonoBehaviour {
        public static OptionManager instance { get; private set; }
        
        public const float readingSpeedMin = 0.1f;
        public const float readingSpeedMax = 1f;
        [SerializeField, Range(readingSpeedMin, readingSpeedMax)] private float _readingSpeed = readingSpeedMax;
        public float ReadingSpeed {
            get => _readingSpeed;
            set => _readingSpeed = Mathf.Clamp(value, readingSpeedMin, readingSpeedMax);
        }
        
        [Space(10)]
        [SerializeField] private FontAndLabel[] _fontList;
        public TMP_FontAsset GetAccessFont(string label) {
            foreach (FontAndLabel item in _fontList) {
                if (item.label.ToLower() == label.ToLower())
                    return item.font;
            }

            return null;
        }
        public string[] GetAccessLabelArray() {
            string[] labels = new string[_fontList.Length];

            for (int i = 0; i < _fontList.Length; i++) {
                labels[i] = _fontList[i].label;
            }

            return labels;
        }
        #if UNITY_EDITOR
        [Button("Next Font")]
        public void Editor_ChangeFont() {
            SetAccessFont(_fontList[Random.Range(1, _fontList.Length)].label);
        }
        [Button("Reset Font")]
        public void Editor_ResetFont() {
            SetAccessFont(_fontList[0].label);
        }
        #endif

        [Space(5)]
        [SerializeField, ReadOnly] private TMP_FontAsset _currentAccessFont = null;
        /// <summary>
        /// if Current Access Font is Null, Display your default Font
        /// </summary>
        public TMP_FontAsset GetCurrentAccessFont { get => _currentAccessFont; }
        public static event Action OnAccessFontUpdated; 

        [Space(10)]
        [SerializeField] private bool _autoSkipActivated = true;
        public bool AutoSkipActivated { get => _autoSkipActivated; set => _autoSkipActivated = value; }

        [Space(10)]
        [SerializeField] private bool _itemIsDrag = true;
        public bool SetItemIsDrag { set => _itemIsDrag = value; } 
        public bool IsItemDragMod { get => _itemIsDrag; }
        public bool IsItemClickMod { get => !_itemIsDrag; }
        
        private void Awake() {
            if (instance != null) {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            
            DontDestroyOnLoad(gameObject);
        }

        public void SetAccessFont(string label) {
            _currentAccessFont = GetAccessFont(label);
            
            OnAccessFontUpdated?.Invoke();
        }
        
        
        [Serializable]
        private struct FontAndLabel {
            public string label;
            public TMP_FontAsset font;
        }
    }
}
