using HierarchySequences;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class ImageOpacitySequence : ASequencable
    {
        [SerializeField] private Image _image;
        [SerializeField] private float _duration;
        [SerializeField] private AnimationCurve _curve;
        
        protected override async Awaitable OnPlay()
        {
            float t = 0;
            Color col = _image.color;
            col.a = _curve.Evaluate(0);
            _image.color = col;
            while (t < _duration) {
                await Awaitable.EndOfFrameAsync();
                t += Time.deltaTime;
                float p = t / _duration;
                p = _curve.Evaluate(p);
                Color color = _image.color;
                color.a = p;
                _image.color = color;
            }
            col.a = _curve.Evaluate(1);
            _image.color = col;
        }
    }
}
