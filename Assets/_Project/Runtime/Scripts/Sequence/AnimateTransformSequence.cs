using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class AnimateTransformSequence : ASequencable
    {
        [SerializeField] private Transform _from;
        [SerializeField] private Transform _to;
        [SerializeField] private Transform _target;
        [SerializeField] private float _duration;
        [SerializeField] private AnimationCurve _posCurve;
        [SerializeField] private AnimationCurve _rotCurve;
        [SerializeField] private AnimationCurve _scaleCurve;

        private Vector3 _fromPos;
        private Vector3 _toPos;
        private Quaternion _fromRot;
        private Quaternion _toRot;
        private Vector3 _fromScale;
        private Vector3 _toScale;

        protected override async Awaitable OnPlay()
        {
            try {
                _fromPos = _from.position;
                _fromRot = _from.rotation;
                _fromScale = _from.localScale;
                _toPos = _to.position;
                _toRot = _to.rotation;
                _toScale = _to.localScale;

                float t = 0;

                while (t < _duration) {
                    await Awaitable.EndOfFrameAsync();
                    t += Time.deltaTime;
                    float p = t / _duration;
                    float pPos = _posCurve.Evaluate(p);
                    float pRot = _rotCurve.Evaluate(p);
                    float pScale = _scaleCurve.Evaluate(p);

                    _target.position = Vector3.Lerp(_fromPos, _toPos, pPos);
                    _target.rotation = Quaternion.Slerp(_fromRot, _toRot, pRot);
                    _target.localScale = Vector3.Lerp(_fromScale, _toScale, pScale);
                }

                _target.position = _toPos;
                _target.rotation = _toRot;
                _target.localScale = _toScale;

            }
            catch {
                //ignored
            }
        }
    }
}
