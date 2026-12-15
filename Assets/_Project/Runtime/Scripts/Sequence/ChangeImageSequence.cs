using HierarchySequences;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class ChangeImageSequence : ASequencable
    {
        [SerializeField] private Sprite _sprite;
        [SerializeField] private Image _image;
        
        protected override async Awaitable OnPlay()
        {
            try {
                _image.sprite = _sprite;
            }
            catch {
                //ignored
            }
        }
    }
}
