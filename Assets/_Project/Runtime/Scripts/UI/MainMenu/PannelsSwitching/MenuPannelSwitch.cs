using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NaughtyAttributes;
using UnityEngine.Events;

namespace DShotgun
{
    public class MenuPannelSwitch : MonoBehaviour {
        [Header("Sub Menus")]
        [SerializeField] protected SubMenuData[] _pannelList = Array.Empty<SubMenuData>();
        [SerializeField, ReadOnly] protected int _index = 0; 
        
        [Header("Option")]
        [SerializeField] protected TextMeshProUGUI _pannelText;
        protected string SetPannelLabel { set => _pannelText.text = value.ToUpper(); }
        [SerializeField] protected Button _nextpannel, _previousPannel;
        
        [Header("Events")]
        public UnityEvent OnSwitchStart;
        public UnityEvent OnSwitchEnd;

        
        protected virtual void Start() {
            if (_pannelList.Length <= 1) {
                _nextpannel.interactable = false;
                _previousPannel.interactable = false;
            }

            if (_pannelList.Length >= 1) {
                for (int i = 0; i < _pannelList.Length; i++) {
                    if (i == 0) _pannelList[i].PannelLoader.Activate();
                    else _pannelList[i].PannelLoader.Deactivate();
                }
                SetPannelLabel = _pannelList[0].Label;
            }
            else {
                SetPannelLabel = "???";
            }
        }
        protected virtual async Awaitable SwitchChannel(int a_index) {
            if (a_index == _index || a_index < 0 || a_index >= _pannelList.Length) return;
            if (_pannelList.Length <= 1) return;
            
            OnSwitchStart?.Invoke();

            _nextpannel.interactable = false;
            _previousPannel.interactable = false;
            _pannelList[_index].PannelLoader.Deactivate();
            
            _index = a_index;
            SetPannelLabel = _pannelList[_index].Label;
            
            _nextpannel.interactable = true;
            _previousPannel.interactable = true;
            _pannelList[_index].PannelLoader.ActivateAndShow();
            
            OnSwitchEnd?.Invoke();
        }
        
        public void Next() {
            if (_pannelList.Length <= 1) return;
            
            _ = SwitchChannel((int)Mathf.Repeat(_index + 1, _pannelList.Length));
        }
        public void Previous() {
            if (_pannelList.Length <= 1) return;
            
            _ = SwitchChannel((int)Mathf.Repeat(_index - 1, _pannelList.Length));
        }
        
        public void ChangePannel(int a_index) {
            if (_pannelList.Length <= 1) return;
            
            _ = SwitchChannel(a_index);
        }
        public void ChangePannel(string a_name) {
            if (_pannelList.Length <= 1) return;

            int index = -1;
            for (int i = 0; i < _pannelList.Length; i++) { 
                if (_pannelList[i].Label.ToUpper() == a_name.ToUpper()) {
                    index = i;
                }
            }

            if (index < 0) return;
            _ = SwitchChannel(index);
        }
    }
}
