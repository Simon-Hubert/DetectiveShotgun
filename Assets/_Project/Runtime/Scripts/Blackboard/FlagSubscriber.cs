using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class FlagSubscriber : MonoBehaviour
    {
        [SerializeField] private List<FlagReference> _flagsToSubscribe;
        [SerializeField] private UnityEvent _onAllFlagsRaised;
        
        Dictionary<string, bool> _flagStates = new Dictionary<string, bool>();
        

        private void Start()
        {
            Blackboard.Instance.OnFlagRaisedString += OnFlagRaised;
        }

        private void OnFlagRaised(string flagName)
        {
            foreach (var flagRef in _flagsToSubscribe)
            {
                if (flagRef.FlagName == flagName)
                {
                    _flagStates[flagName] = true;
                    break;
                }
            }

            foreach (var flag in _flagStates)
            {
                if(flag.Value == false)
                {
                    return;
                }
            }
            _onAllFlagsRaised?.Invoke();
        }
    }
}
