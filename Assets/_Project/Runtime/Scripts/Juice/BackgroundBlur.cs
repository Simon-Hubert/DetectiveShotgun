using System;
using UnityEngine;

namespace DShotgun
{
    public class BackgroundBlur : MonoBehaviour
    {
        [SerializeField] private BlurController _blurController;

        private bool _isActive;

        private void OnEnable()
        {
            GameManager.OnStateChange += OnGameStateChange;
        }
        
        private void OnDisable()
        {
            GameManager.OnStateChange -= OnGameStateChange;
        }
        

        private void OnGameStateChange(GameState newState)
        {
            if (newState == GameState.Dialogue) {
                _blurController.ActivateBlur();
                _blurController.SetBlurPercent(1f);
                _blurController.SetMouseMask(false);
                _isActive = true;
            }
            else if(_isActive) {
                _isActive = false;
                _blurController.SetMouseMask(true);
                _blurController.SetBlurPercent(0);
                _blurController.DeactivateBlur();
            }
        }
    }
}
