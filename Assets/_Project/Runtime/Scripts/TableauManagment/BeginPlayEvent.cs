using System;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class BeginPlayEvent : MonoBehaviour
    {
        [SerializeField] private UnityEvent _OnBeginPlayUnityEvent;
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
            if (state != GameState.Playing) // was (state == GameState.Playing) before, but caused a bug
            {
                _OnBeginPlayUnityEvent?.Invoke();
            }
        }
    }
}