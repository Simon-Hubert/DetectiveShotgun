using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class ToggleButtonSprites : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _closedSprite;
        [SerializeField] private Sprite _openedSprite;

        public void Toggle() {
            if (!_image) return;

            if (_image.sprite == _closedSprite) Open();
            else Close();
        }

        public void Open() => _image.sprite = _openedSprite;
        public void Close() => _image.sprite = _closedSprite;
    }
}
