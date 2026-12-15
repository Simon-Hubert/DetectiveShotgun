using System;
using UnityEngine;
using HierarchySequences;

namespace DShotgun
{
    public class MoveTransformSequence : ASequencable
    {
        [SerializeField] private GameObject _object;
        [SerializeField] private float _duration;
        [Space(10)]
        [SerializeField] private Transform _target;
        [SerializeField] private bool _changePos, _changeRot, _changeScale;
        [Space(10)]
        [SerializeField] private AnimationCurve _curve;

        private float _savedPosZ;

        private void Start()
        {
            _savedPosZ = _object.transform.position.z;
        }

        protected override async Awaitable OnPlay()
        {
            try {
                float t = 0;
                
                Vector3 currentScale = _object.transform.localScale;
                Quaternion currentRot = _object.transform.rotation;
                Vector2 currentPos = _object.transform.position;
                
                while (t < _duration) {
                    await Awaitable.NextFrameAsync();
                    t += Time.deltaTime;
                    float p = _curve.Evaluate(t / _duration);
                    
                    Vector3 newScale = _changeScale ? Vector3.Lerp(currentScale, _target.localScale, p) : currentScale;
                    _object.transform.localScale = new Vector3(newScale.x, newScale.y, newScale.z);
                    
                    Quaternion newRot = _changeRot ? Quaternion.Slerp(currentRot, _target.rotation, p) : currentRot;
                    _object.transform.rotation = newRot;
                    
                    Vector2 newPos = _changePos ? Vector2.Lerp(currentPos, _target.position, p) : currentPos;
                    _object.transform.position = new Vector3(newPos.x, newPos.y, _savedPosZ);
                }

                _object.transform.localScale = _changeScale ? _target.localScale : _object.transform.localScale;
                _object.transform.rotation = _changeRot ? _target.rotation : _object.transform.rotation;
                _object.transform.position = _changePos ? new Vector3(_target.position.x, _target.position.y, _savedPosZ) : _object.transform.position;
            }
            catch (Exception e) {
                //Ignored
            }
        }
    }
}
