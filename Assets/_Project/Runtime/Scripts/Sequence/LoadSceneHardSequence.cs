using HierarchySequences;
using UnityEngine;
using UnityEngine.SceneManagement;
using NaughtyAttributes;

namespace DShotgun
{
    public class LoadSceneHardSequence : ASequencable
    {
        [SerializeField, Scene] private int _scene;
        
        protected override async Awaitable OnPlay() {
            GameManager.SwitchState(GameState.Title);
            SceneManager.LoadScene(_scene, LoadSceneMode.Single);
        }
    }
}
