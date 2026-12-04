using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace DShotgun
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject _parent;
        [SerializeField, ReadOnly] private bool _isOpen = false;
        [Space(7)]
        [SerializeField, Scene] private int _mainMenuScene;
        [Space(10)]
        public UnityEvent OnOpen;
        public UnityEvent OnClose;

        private void Start() {
            _parent.SetActive(false);
        }

        public void Toggle() {
            if (_isOpen) Hide();
            else Show();
        }
        
        public void Show() {
            if (_isOpen) return;
            _isOpen = true;
            
            _parent.SetActive(_isOpen);
            
            OnOpen?.Invoke();
            GameManager.SwitchState(GameState.Paused);
        }
        public void Hide() {
            if (!_isOpen) return;
            _isOpen = false;
            
            _parent.SetActive(_isOpen);
            
            OnClose?.Invoke();
            GameManager.SwitchState(GameManager.PreviousState);
        }

        public void QuitToMainMenu() {
            GameManager.SwitchState(GameState.Title);
            SceneManager.LoadScene(_mainMenuScene, LoadSceneMode.Single);
        }
    }
}
