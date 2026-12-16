using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Events;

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

        [Space(10)] 
        [SerializeField] private UnityEvent OnShow;
        [SerializeField] private UnityEvent OnHide;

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
            
            OnHide?.Invoke();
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
            OnShow?.Invoke();
        }
        public void ActivateAndShow() {
            Activate();
            Show();
        }
    }
}
