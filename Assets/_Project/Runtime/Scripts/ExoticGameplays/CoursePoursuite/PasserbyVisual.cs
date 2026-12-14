using UnityEngine;

namespace DShotgun
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PasserbyVisual : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _revealDuration = 0.4f;

        private SpriteRenderer _sprite;
        private SpriteRenderer _occluder;
        private int _frontOrder;
        private Color _color;
        private float _time;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _frontOrder = _sprite.sortingOrder;
            _color = _sprite.color;
            SetReveal(0f);
        }

        public void Init(SpriteRenderer occluder)
        {
            _occluder = occluder;
            UpdateSorting();
        }

        private void Update()
        {
            Reveal();
            UpdateSorting();
        }

        private void Reveal()
        {
            if (_time >= _revealDuration) return;
            _time += Time.deltaTime;
            float t = Mathf.Clamp01(_time / _revealDuration);
            SetReveal(t * t);
        }

        private void UpdateSorting()
        {
            if (_occluder == null) return;
            int order = _frontOrder;
            if (_sprite.bounds.min.y > _occluder.bounds.min.y) order = _occluder.sortingOrder - 1;
            _sprite.sortingOrder = order;
        }

        private void SetReveal(float t)
        {
            Color color = Color.Lerp(Color.black, _color, t);
            color.a = _color.a;
            _sprite.color = color;
        }
    }
}
