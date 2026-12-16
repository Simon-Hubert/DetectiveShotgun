using System;
using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class Projectile : MonoBehaviour
    {
        private Vector2 _from;
        private Vector2 _to;
        private float _duration;

        private float _current = 0f;
        private bool _isInit = false;
        private bool _wasShot = false;

        [SerializeField, MinMaxSlider(0.02f, 10f)]
        private Vector2 _scaleRange;
        private AnimationCurve _scaleCurve;

        [SerializeField] private float _maxheight = 4f;
        [SerializeField] private AnimationCurve _heightCurve;
        public static event Action<Vector2> OnTryHit;

        private float _angularSpeed;

        private float _upForce;
        private float _sideForce;
        

        public void Init(Vector2 from, Vector2 to) {
            _from = from;
            _to = to;
            CoursePoursuiteData data = Resources.Load<CoursePoursuiteData>("CoursePoursuiteData");
            _duration = data.BackToFrontDuration;
            _scaleCurve = data.BackToFrontCurve;
            transform.position = _from;
            _angularSpeed = Random.Range(-35f, 35f);
            transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360f));
            _isInit = true;
        }

        private void Update() {
            if (!_isInit) return;
            if (!_wasShot) {
                float p = _current / _duration;
                transform.position = Vector2.Lerp(_from, _to, p) + new Vector2(0, _maxheight*_heightCurve.Evaluate(p));
                float scaleP = _scaleCurve.Evaluate(p);
                float scale = Mathf.Lerp(_scaleRange.x, _scaleRange.y, scaleP);
                transform.localScale = new Vector3(scale, scale, scale);
                transform.Rotate(new Vector3(0,0,1), _angularSpeed * Time.deltaTime);
                _current += Time.deltaTime;
                if (_current > _duration) {
                    TryHit();
                    Destroy(gameObject);
                }
            }
            else {
                transform.position += new Vector3(_sideForce, _upForce, 0) * Time.deltaTime;
                transform.Rotate(new Vector3(0,0,1), _angularSpeed * Time.deltaTime);
            }
        }

        public void WasShot()
        {
            _wasShot = true;
            _upForce = Random.Range(5,10);
            _sideForce = Random.Range(-10,10);
            _angularSpeed = Random.value > 0.5 ? -1500 : 1500;
            Destroy(gameObject, 1f);
        }
        
        private void TryHit()
        {
            OnTryHit?.Invoke(transform.position);
        }
    }
}
