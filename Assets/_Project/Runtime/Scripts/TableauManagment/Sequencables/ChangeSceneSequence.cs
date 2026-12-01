using System;
using HierarchySequences;
using NaughtyAttributes;
using UnityEngine;

namespace DShotgun
{
    [Serializable]
    public struct TransitionSceneData
    {
        public string Date;
        public string Heure;
        public string Lieu;
        public string Ville;
        public Sprite Background;
    }
    
    public class ChangeSceneSequence : ASequencable
    {
        [SerializeField] private TransitionSceneData _data;
        [SerializeField, Scene] private int _tableau;
        [SerializeField, Scene] private int _state;
        [SerializeField] private bool _useData = true;
        
        protected override async Awaitable OnPlay()
        {
            if(_useData)
            {
                TableauManager.LoadTableauWithTransition(_tableau, _state, _data);
            }
            else
            {
                TableauManager.LoadTableau(_tableau, _state);
            }
        }
    }
}
