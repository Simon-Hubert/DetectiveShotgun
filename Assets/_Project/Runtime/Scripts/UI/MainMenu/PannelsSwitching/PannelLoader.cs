using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Video;
using NaughtyAttributes;

namespace DShotgun
{
    public class PannelLoader : MonoBehaviour
    {
        [SerializeField] private GameObject[] _associatedGameobjects;
        private GameObject[] AssociatedGameObjects { get => _associatedGameobjects; }
        
        [SerializeField] private VideoPlayer[] _associatedVideos;
        public VideoPlayer[] AssociatedVideos { get => _associatedVideos; }
        private Dictionary<VideoPlayer, double> _pausedTime = new Dictionary<VideoPlayer, double>();
        
        [SerializeField] private GameObject[] _associatedGameobjectsAtShow;
        private GameObject[] AssociatedGameObjectsAtShow { get => _associatedGameobjectsAtShow; }

        public bool IsReadyToShow {
            get {
                foreach (var video in AssociatedVideos) {
                    if (!video.isPrepared) return false;
                }

                return true;
            }
        }


        public void Activate() {
            foreach (var item in AssociatedGameObjects) {
                if (item) {
                    item.SetActive(true);
                }
                
            }
            foreach (var video in AssociatedVideos) {
                if (video) {
                    if (video.isPlaying) {
                        if (video.isLooping) video.Pause();
                        else video.Stop();
                    }
                    else {
                        if (!video.isPrepared) video.Prepare();
                    }
                }
            }
            
            foreach (var item in AssociatedGameObjectsAtShow) {
                if (item) {
                    item.SetActive(false);
                }
            }
        }
        public void Deactivate() {
            _pausedTime.Clear();
            
            foreach (var video in AssociatedVideos)
            {
                if (video) {
                    if (video.isPlaying)
                    {
                        if (video.isLooping)
                        {
                            video.Pause();
                            _pausedTime.Add(video, video.time);
                        }
                        else
                            video.Stop();
                    }
                }
            }
            foreach (var item in AssociatedGameObjects) {
                if (item) {
                    item.SetActive(false);
                }
            }
            foreach (var item in AssociatedGameObjectsAtShow) {
                if (item) {
                    item.SetActive(false);
                }
            }
        }

        public void Show() {
            foreach (var video in AssociatedVideos) {
                if (video) {
                    if (_pausedTime.ContainsKey(video)) video.time = _pausedTime[video];
                    video.Play();
                }
            }
            foreach (var item in AssociatedGameObjectsAtShow) {
                if (item) {
                    item.SetActive(true);
                }
            }
        }
        public void ActivateAndShow() {
            Activate();
            Show();
        }
    }
}
