using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class PlayMenu : MonoBehaviour
    {
        [Header("Play")]
        [SerializeField] private GameObject[] _hideAtPlay;
        [SerializeField] private Sequence _startSequence;

        [Header("Quit")]
        [SerializeField] private GameObject[] _hideAtQuit;
        [SerializeField] private GameObject _staticVideo;
        [SerializeField] private float _waitBeforeQuit = 2.0f;

        public void PlayGame() {
            foreach (var item in _hideAtPlay) {
                if (item) {
                    item.SetActive(false);
                }
            }
            _startSequence.Execute();
        }
        
        public void QuitGame() {
            _staticVideo.SetActive(true);
            foreach (var item in _hideAtQuit) {
                if (item) {
                    item.SetActive(false);
                }
            }
            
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
