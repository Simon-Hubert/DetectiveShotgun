using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    [Serializable]
    public struct TVChannel
    {
        [SerializeField] private string _label;
        public string Label { get => _label; }

        [SerializeField] private GameObject[] _associatedGameobjects;
        public GameObject[] AssociatedGameObjects { get => _associatedGameobjects; }
    }
    
    public class CRTChannelSwitching : MonoBehaviour
    {
        [Header("Parameters")]
        [SerializeField] private float _waitBetweenChannels = 1.0f;
        
        [Header("Channels")]
        [SerializeField] private TVChannel[] _channelsList = Array.Empty<TVChannel>();
        [SerializeField, ReadOnly] private int _index = 0; 
        [Space(10)]
        [SerializeField] private GameObject _staticVideo;

        [Header("TV UI")]
        [SerializeField] private TextMeshProUGUI _channelText;
        private string SetChannelLabel { set => _channelText.text = $"CH {value.ToUpper()}"; }
        [SerializeField] private Button _nextChannel, _previousChannel;


        private void Start() {
            if (_channelsList.Length <= 1) {
                _nextChannel.gameObject.SetActive(false);
                _previousChannel.gameObject.SetActive(false);
            }

            if (_channelsList.Length >= 1) {
                for (int i = 0; i < _channelsList.Length; i++) {
                    foreach (var item in _channelsList[i].AssociatedGameObjects) {
                        item.SetActive(i == 0);
                    }
                }
                SetChannelLabel = _channelsList[0].Label;
                _staticVideo.SetActive(false);
            }
            else {
                SetChannelLabel = "???";
                _staticVideo.SetActive(false);
            }
        }

        private async Awaitable SwitchChannel(int a_index) {
            if (a_index == _index) return;
            if (_channelsList.Length <= 1) return;

            _nextChannel.interactable = false;
            _previousChannel.interactable = false;
            foreach (GameObject item in _channelsList[_index].AssociatedGameObjects) {
                item.SetActive(false);
            }
            _staticVideo.SetActive(true);

            _index = a_index;
            SetChannelLabel = _channelsList[_index].Label;
            await Awaitable.WaitForSecondsAsync(_waitBetweenChannels);
            
            _nextChannel.interactable = true;
            _previousChannel.interactable = true;
            foreach (GameObject item in _channelsList[_index].AssociatedGameObjects) {
                item.SetActive(true);
            }
            _staticVideo.SetActive(false);
        }

        public void NextChannel() {
            if (_channelsList.Length <= 1) return;
            
            _ = SwitchChannel((int)Mathf.Repeat(_index + 1, _channelsList.Length));
        }
        public void PreviousChannel() {
            if (_channelsList.Length <= 1) return;
            
            _ = SwitchChannel((int)Mathf.Repeat(_index - 1, _channelsList.Length));
        }
        
        public void ChangeChannel(int a_index) {
            if (_channelsList.Length <= 1) return;
            
            _ = SwitchChannel(a_index);
        }
        public void ChangeChannel(string a_name) {
            if (_channelsList.Length <= 1) return;

            int index = -1;
            for (int i = 0; i < _channelsList.Length; i++) {
                if (_channelsList[i].Label.ToUpper() == a_name.ToUpper()) {
                    index = i;
                }
            }

            if (index < 0) return;
            _ = SwitchChannel(index);
        }
    }
}
