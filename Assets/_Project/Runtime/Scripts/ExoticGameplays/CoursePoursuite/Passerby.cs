using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class Passerby : MonoBehaviour
    {
        private float _duration;
        private AnimationCurve _backToFrontCurve;
        private bool _isInit = false;
        private bool _fromLeft;
        private Perspective _persp;

        [SerializeField, MinMaxSlider(0f, 1f)]
        private Vector2 _maxPercentRange;

        private float _maxPercent;

        [SerializeField, MinMaxSlider(0.02f, 10f)]
        private Vector2 _scaleRange;

        [Header("Impact")]
        [SerializeField] private VisualEffect _hitVfxPrefab;
        [SerializeField] private float _hitVfxHeight = -1.6f;

        private PasserbySkid _skid;

        public static event Action<Passerby> OnTryHit;

        private float _current = 0f;

        private void Awake()
        {
            _skid = GetComponent<PasserbySkid>();
        }

        public void Init(bool fromLeft, Perspective persp, SpriteRenderer occluder) {
            PasserbyVisual visual = GetComponent<PasserbyVisual>();
            if (visual != null) visual.Init(occluder);
            CoursePoursuiteData data = Resources.Load<CoursePoursuiteData>("CoursePoursuiteData");
            _duration = data.BackToFrontDuration;
            _backToFrontCurve = data.BackToFrontCurve;
            _fromLeft = fromLeft;
            _persp = persp;
            _maxPercent = Random.Range(_maxPercentRange.x, _maxPercentRange.y);
            _isInit = true;
        }

        private void Update() {
            if (!_isInit) return;
            float p = _current / _duration;

            float scaleP = _backToFrontCurve.Evaluate(p);
            Vector2 from = _fromLeft ? GetTo(scaleP) : GetFrom(scaleP);
            Vector2 to = _fromLeft ? GetFrom(scaleP) : GetTo(scaleP);

            float posP = p * _maxPercent;

            Vector2 pos = Vector2.Lerp(from, to, posP);
            float scale = Mathf.Lerp(_scaleRange.x, _scaleRange.y, scaleP);

            transform.position = pos;
            transform.localScale = new Vector3(scale, scale, scale);

            _current += Time.deltaTime;


            if (_current > _duration) {
                TryHit();
                Destroy(gameObject);
            }
        }

        private Vector2 GetTo(float p) {
            return Vector2.Lerp(_persp.P0, _persp.P1, p);
        }

        private Vector2 GetFrom(float p) {
            return Vector2.Lerp(_persp.P2, _persp.P3, p);
        }

        private void TryHit()
        {
            OnTryHit?.Invoke(this);
        }
        public void PlayHitVfx()
        {
            if (_hitVfxPrefab == null) return;
            Instantiate(_hitVfxPrefab, new Vector3(transform.position.x, _hitVfxHeight, 0f), Quaternion.identity);
        }
        public void WasShot()
        {
            if (!_isInit) return;
            if (_skid == null) return;
            enabled = false;
            _skid.Begin(_persp);
        }
    }
}
