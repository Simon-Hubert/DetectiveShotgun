using HierarchySequences;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class ChangeImageColorSequence : ASequencable
    {
        [SerializeField] private Image _image;
        [SerializeField] private Color _color;
        [SerializeField] private float _duration;
        [SerializeField] private AnimationCurve _curve;
        
        protected override async Awaitable OnPlay()
        {
            try {
                Color col = _image.color;
                float t = 0;
                while (t < _duration) {
                    await Awaitable.EndOfFrameAsync();
                    t += Time.deltaTime;
                    float p = t / _duration;
                    p = _curve.Evaluate(p);
                    _image.color = Color.Lerp(col, _color, p);
                }
                _image.color = _color;
            }
            catch {
                //ignored
            }
        }
    }
}
