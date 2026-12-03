using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class CRTChannelSwitch : MenuPannelSwitch
    {
        [Header("Parameters")]
        [SerializeField] private float _waitBetweenChannels = 1.0f;
        [Space(7)]
        [SerializeField] private GameObject _staticVideo;

        
        private string SetChannelLabel { set => _pannelText.text = $"CH {value.ToUpper()}"; }


        protected override void Start() {
            if (_pannelList.Length <= 1) {
                _nextpannel.gameObject.SetActive(false);
                _previousPannel.gameObject.SetActive(false);
            }

            if (_pannelList.Length >= 1) {
                for (int i = 0; i < _pannelList.Length; i++) {
                    if (i == 0) _pannelList[i].PannelLoader.Activate();
                    else _pannelList[i].PannelLoader.Deactivate();
                }
                
                SetChannelLabel = _pannelList[0].Label;
                _staticVideo.SetActive(false);
            }
            else {
                SetChannelLabel = "???";
                _staticVideo.SetActive(true);
            }
        }

        protected override async Awaitable SwitchChannel(int a_index) {
            if (a_index == _index || a_index < 0 || a_index >= _pannelList.Length) return;
            if (_pannelList.Length <= 1) return;

            _nextpannel.interactable = false;
            _previousPannel.interactable = false;
            
            _pannelList[_index].PannelLoader.Deactivate();
            _staticVideo.SetActive(true);

            _index = a_index;
            SetChannelLabel = _pannelList[_index].Label;
            _pannelList[_index].PannelLoader.Activate();
            
            await Awaitable.WaitForSecondsAsync(_waitBetweenChannels);
            while (!_pannelList[_index].PannelLoader.IsReadyToShow) {
                await Awaitable.NextFrameAsync();
            }
            
            _nextpannel.interactable = true;
            _previousPannel.interactable = true;

            _pannelList[_index].PannelLoader.Show();
            _staticVideo.SetActive(false);
        }
    }
}
