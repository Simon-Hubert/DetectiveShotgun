using UnityEngine;
using NaughtyAttributes;
using UnityEngine.SceneManagement;

namespace DShotgun
{
    public class MainMenuSetup : MonoBehaviour
    {
        [SerializeField, Scene] private int _dontDestroyScene;
        
        private void Awake() {
            SceneManager.LoadScene(_dontDestroyScene, LoadSceneMode.Additive);
            
            Destroy(gameObject);
        }
    }
}
