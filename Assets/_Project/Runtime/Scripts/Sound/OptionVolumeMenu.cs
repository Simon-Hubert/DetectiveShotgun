using System;
using FMODUnity;
using UnityEngine;

namespace DShotgun.Sound
{
    public class OptionVolumeMenu : MonoBehaviour
    {
        [SerializeField] private VolumeOptionSection _generalVolume;
        public void VolumeGeneralPlus() {
            SoundManager.instance.MasterVolume = _generalVolume.VolumePlus();
        }
        public void VolumeGeneralMinus() {
            SoundManager.instance.MasterVolume = _generalVolume.VolumeMinus();
        }
        
        [Space(10)]
        [SerializeField] private VolumeOptionSection _sfxVolume;
        [SerializeField] private EventReference _sfxSound;
        public void VolumeSFXPlus() {
            SoundManager.instance.SFXVolume = _sfxVolume.VolumePlus();
            PlaySoundTest(_sfxSound);
        }
        public void VolumeSFXMinus() {
            SoundManager.instance.SFXVolume = _sfxVolume.VolumeMinus();
            PlaySoundTest(_sfxSound);
        }
        
        [Space(10)]
        [SerializeField] private VolumeOptionSection _uiVolume;
        [SerializeField] private EventReference _uiSound;
        public void VolumeUIPlus() {
            SoundManager.instance.InterfaceVolume = _uiVolume.VolumePlus();
            PlaySoundTest(_uiSound);
        }
        public void VolumeUIMinus() {
            SoundManager.instance.InterfaceVolume = _uiVolume.VolumeMinus();
            PlaySoundTest(_uiSound);
        }

        [Space(10)]
        [SerializeField] private VolumeOptionSection _musicVolume;
        [SerializeField] private EventReference _musicSound;
        public void VolumeMusicPlus() {
            SoundManager.instance.MusicVolume = _musicVolume.VolumePlus();
            PlaySoundTest(_musicSound);
        }
        public void VolumeMusicMinus() {
            SoundManager.instance.MusicVolume = _musicVolume.VolumeMinus();
            PlaySoundTest(_musicSound);
        }
        
        private void PlaySoundTest(EventReference sound) => SoundManager.PlayOneShot(sound);

        private void Start() {
            SoundManager.instance.MasterVolume = _generalVolume.VolumeSet(SoundManager.instance.MasterVolume);
            SoundManager.instance.SFXVolume = _sfxVolume.VolumeSet(SoundManager.instance.SFXVolume);
            SoundManager.instance.InterfaceVolume = _uiVolume.VolumeSet(SoundManager.instance.InterfaceVolume);
            SoundManager.instance.MusicVolume = _musicVolume.VolumeSet(SoundManager.instance.MusicVolume);
        }
    }
}
