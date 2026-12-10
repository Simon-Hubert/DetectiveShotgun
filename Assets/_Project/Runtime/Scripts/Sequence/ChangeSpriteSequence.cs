using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class ChangeSpriteSequence : ASequencable
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Sprite _sprite;
        
        protected override async Awaitable OnPlay() {
            _spriteRenderer.sprite = _sprite;
        }
    }
}
