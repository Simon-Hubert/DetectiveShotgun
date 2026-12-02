using UnityEngine;
using UnityEngine.UI;
using NaughtyAttributes;

namespace DShotgun
{
    public class ProgressBarSegment : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image img;
        
        [Button("Get Components")]
        private void Awake() {
            if (!rectTransform) {
                if (!TryGetComponent<RectTransform>(out rectTransform)) return;
            }
            
            if (!img) {
                if (!TryGetComponent<Image>(out img)) return;
            }
        }
    }
}
