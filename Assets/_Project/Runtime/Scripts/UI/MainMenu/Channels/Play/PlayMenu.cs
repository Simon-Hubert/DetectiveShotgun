using HierarchySequences;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class PlayMenu : MonoBehaviour
    {
        [Header("Play")]
        public UnityEvent OnButtonPlay;

        [Header("Quit")]
        public UnityEvent OnButtonQuit;
        [SerializeField] private float _waitBeforeQuit = 2.0f;

        public void PlayGame() {
            OnButtonPlay?.Invoke();
        }
        
        public void QuitGame() {
            OnButtonQuit?.Invoke();
            
            _ = QuitGameAsync();
        }
        private async Awaitable QuitGameAsync() {
            await Awaitable.WaitForSecondsAsync(_waitBeforeQuit);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
