using System;
using NaughtyAttributes;
using UnityEngine;

namespace DShotgun
{
    public class Projectile : MonoBehaviour
    {
        private Vector2 _from;
        private Vector2 _to;
        private float _duration;

        private float _current = 0f;
        private bool _isInit = false;

        [SerializeField, MinMaxSlider(0.02f, 10f)]
        private Vector2 _scaleRange;
        private AnimationCurve _scaleCurve;

        [SerializeField] private float _maxheight = 4f;
        [SerializeField] private AnimationCurve _heightCurve;
        public static event Action<Vector2> OnTryHit;
        

        public void Init(Vector2 from, Vector2 to) {
            _from = from;
            _to = to;
            CoursePoursuiteData data = Resources.Load<CoursePoursuiteData>("CoursePoursuiteData");
            _duration = data.BackToFrontDuration;
            _scaleCurve = data.BackToFrontCurve;
            transform.position = _from;
            _isInit = true;
        }

        private void Update() {
            if (!_isInit) return;
            float p = _current / _duration;
            transform.position = Vector2.Lerp(_from, _to, p) + new Vector2(0, _maxheight*_heightCurve.Evaluate(p));
            float scaleP = _scaleCurve.Evaluate(p);
            float scale = Mathf.Lerp(_scaleRange.x, _scaleRange.y, scaleP);
            transform.localScale = new Vector3(scale, scale, scale);
            _current += Time.deltaTime;
            if (_current > _duration) {
                TryHit();
                Destroy(gameObject, 0.1f);
            }
        }

        public void WasShot() {
            Destroy(gameObject);
        }
        
        private void TryHit()
        {
            OnTryHit?.Invoke(transform.position);
        }
    }
}
