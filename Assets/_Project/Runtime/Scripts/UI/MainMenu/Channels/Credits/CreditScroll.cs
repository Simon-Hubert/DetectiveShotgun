using System;
using NaughtyAttributes;
using UnityEngine;

namespace DShotgun
{
    public class CreditScroll : MonoBehaviour
    {
        [SerializeField] private RectTransform _creditText;
        [SerializeField] private RectTransform _creditScrollZone;
        [SerializeField, ReadOnly] private float _maxHeight = 0;
        [SerializeField, ReadOnly] private float _minHeight = 0;
        private float HeightDelta { get => _maxHeight - _minHeight; }
        [SerializeField, ReadOnly] private float _currentHeight = 0;
        [Space(10)]
        [SerializeField] private float _scrollSpeed = 1.0f;

        private bool _isReady = false;

        private void Start() {
            if (!_creditText && !_creditScrollZone) return;
            
            _maxHeight = _creditText.rect.height + _creditScrollZone.rect.height;
            _minHeight = _creditText.anchoredPosition.y;

            _isReady = true;
        }

        private void Update() {
            if (!_isReady) return;

            _currentHeight += _scrollSpeed * Time.deltaTime;

            if (_currentHeight >= HeightDelta) {
                _currentHeight -= HeightDelta;
            }

            _creditText.anchoredPosition = new Vector2(_creditText.position.x, _minHeight + _currentHeight);
        }
    }
}
