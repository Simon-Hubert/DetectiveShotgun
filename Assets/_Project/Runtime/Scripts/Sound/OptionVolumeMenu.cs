using System;
using UnityEngine;

namespace DShotgun.Sound
{
    public class OptionVolumeMenu : MonoBehaviour
    {
        [SerializeField] private VolumeOptionSection _generalVolume;
        public void VolumeGeneralPlus() => SoundManager.instance.MasterVolume = _generalVolume.VolumePlus();
        public void VolumeGeneralMinus() => SoundManager.instance.MasterVolume = _generalVolume.VolumeMinus();
        
        [SerializeField] private VolumeOptionSection _sfxVolume;
        public void VolumeSFXPlus() => SoundManager.instance.SFXVolume = _sfxVolume.VolumePlus();
        public void VolumeSFXMinus() => SoundManager.instance.SFXVolume = _sfxVolume.VolumeMinus();
        
        [SerializeField] private VolumeOptionSection _uiVolume;
        public void VolumeUIPlus() => SoundManager.instance.InterfaceVolume = _uiVolume.VolumePlus();
        public void VolumeUIMinus() => SoundManager.instance.InterfaceVolume = _uiVolume.VolumeMinus();

        [SerializeField] private VolumeOptionSection _musicVolume;
        public void VolumeMusicPlus() => SoundManager.instance.MusicVolume = _musicVolume.VolumePlus();
        public void VolumeMusicMinus() => SoundManager.instance.MusicVolume = _musicVolume.VolumeMinus();

        private void Start() {
            SoundManager.instance.MasterVolume = _generalVolume.VolumeSet(SoundManager.instance.MasterVolume);
            SoundManager.instance.SFXVolume = _sfxVolume.VolumeSet(SoundManager.instance.SFXVolume);
            SoundManager.instance.InterfaceVolume = _uiVolume.VolumeSet(SoundManager.instance.InterfaceVolume);
            SoundManager.instance.MusicVolume = _musicVolume.VolumeSet(SoundManager.instance.MusicVolume);
        }
    }
}
