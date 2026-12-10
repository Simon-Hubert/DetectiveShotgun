using UnityEngine;
using UnityEngine.UI;
using HierarchySequences;

namespace DShotgun
{
    public class ChangeMAskSize : ASequencable
    {
        [SerializeField] private RectMask2D _mask2D;
        [SerializeField] private float _left = 0;
        [SerializeField] private float _right = 0;
        [SerializeField] private float _top = 0;
        [SerializeField] private float _bottom = 0;
        
        [SerializeField] private float _duration = 0.5f;
        
        protected override async Awaitable OnPlay() {
            Vector4 start = _mask2D.padding;
            Vector4 target = new Vector4(_left, _bottom, _right, _top);
            
            float timer = 0;
            while (timer <= _duration || _duration <= 0) {
                _mask2D.padding = Vector4.Lerp(start, target, timer / _duration);

                await Awaitable.NextFrameAsync();
                timer += Time.deltaTime;
            }

            _mask2D.padding = target;
        }
    }
}
