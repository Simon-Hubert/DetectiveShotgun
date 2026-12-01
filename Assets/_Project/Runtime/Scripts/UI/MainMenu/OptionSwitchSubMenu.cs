using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NaughtyAttributes;

namespace DShotgun
{
    public class OptionSwitchSubMenu : MonoBehaviour {
        [Header("Sub Menus")]
        [SerializeField] private SubMenuData[] _subMenuList = Array.Empty<SubMenuData>();
        [SerializeField, ReadOnly] private int _index = 0; 
        
        [Header("Option ")]
        [SerializeField] private TextMeshProUGUI _channelText;
        private string SetChannelLabel { set => _channelText.text = value.ToUpper(); }
        [SerializeField] private Button _nextChannel, _previousChannel;
        
        private void Start() {
            if (_subMenuList.Length <= 1) {
                _nextChannel.interactable = false;
                _previousChannel.interactable = false;
            }

            if (_subMenuList.Length >= 1) {
                for (int i = 0; i < _subMenuList.Length; i++) {
                    foreach (var item in _subMenuList[i].AssociatedGameObjects) {
                        item.SetActive(i == 0);
                    }
                }
                SetChannelLabel = _subMenuList[0].Label;
            }
            else {
                SetChannelLabel = "???";
            }
        }
        private async Awaitable SwitchChannel(int a_index) {
            if (a_index == _index) return;
            if (_subMenuList.Length <= 1) return;

            _nextChannel.interactable = false;
            _previousChannel.interactable = false;
            foreach (GameObject item in _subMenuList[_index].AssociatedGameObjects) {
                item.SetActive(false);
            }

            
            _index = a_index;
            SetChannelLabel = _subMenuList[_index].Label;
            
            _nextChannel.interactable = true;
            _previousChannel.interactable = true;
            foreach (GameObject item in _subMenuList[_index].AssociatedGameObjects) {
                item.SetActive(true);
            }
        }
        
        public void NextChannel() {
            if (_subMenuList.Length <= 1) return;
            
            _ = SwitchChannel((int)Mathf.Repeat(_index + 1, _subMenuList.Length));
        }
        public void PreviousChannel() {
            if (_subMenuList.Length <= 1) return;
            
            _ = SwitchChannel((int)Mathf.Repeat(_index - 1, _subMenuList.Length));
        }
        
        public void ChangeChannel(int a_index) {
            if (_subMenuList.Length <= 1) return;
            
            _ = SwitchChannel(a_index);
        }
        public void ChangeChannel(string a_name) {
            if (_subMenuList.Length <= 1) return;

            int index = -1;
            for (int i = 0; i < _subMenuList.Length; i++) {
                if (_subMenuList[i].Label.ToUpper() == a_name.ToUpper()) {
                    index = i;
                }
            }

            if (index < 0) return;
            _ = SwitchChannel(index);
        }
    }
}
