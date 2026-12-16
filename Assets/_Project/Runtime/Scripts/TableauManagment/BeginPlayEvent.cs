using System;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class BeginPlayEvent : MonoBehaviour
    {
        [SerializeField] private UnityEvent _OnBeginPlayUnityEvent;
        public bool _called = false;
        
        private void OnEnable()
        {
            GameManager.OnStateChange += HandleOnStateChanged;
        }

        private void OnDisable()
        {
            GameManager.OnStateChange -= HandleOnStateChanged;
        }
        
        private void HandleOnStateChanged(GameState state)
        {
            if (!_called && state == GameState.Playing) // was (state == GameState.Playing) before, but caused a bug
            {
                _OnBeginPlayUnityEvent?.Invoke();
                _called = true;
            }
        }
    }
}