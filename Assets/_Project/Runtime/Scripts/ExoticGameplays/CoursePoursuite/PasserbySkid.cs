using NaughtyAttributes;
using SMath;
using UnityEngine;
using UnityEngine.VFX;

namespace DShotgun
{
    [RequireComponent(typeof(SpriteRenderer))]
    
    //dérapage
    public class PasserbySkid : MonoBehaviour
    {
        private static readonly int SMOKE_SIZE = Shader.PropertyToID("Taille");
        private const float SMOKE_SIZE_FACTOR = 1.5f;
        private const float SCREEN_MARGIN = 0.04f; //pour pas coller les bordures du screen
        private const float SPIN_DAMPING = 0.3f;
        private const float SPIN_RESPONSE = -2f;

        [SerializeField] private VisualEffect _smokePrefab;
        [SerializeField] private VisualEffect _crashPrefab;
        [SerializeField] private float _crashScale = 1f;
        [SerializeField, Range(0f, 1f)] private float _smokeHeight = 0.45f;
        [SerializeField] private float _dashboardHeight = -1.2f;
        [SerializeField, MinMaxSlider(0f, 3f)] private Vector2 _durationRange = new Vector2(0.5f, 1.4f);

        [Header("Trajectoire")]
        [SerializeField, MinMaxSlider(0f, 30f)] private Vector2 _speedRange = new Vector2(9f, 14f);
        [SerializeField, MinMaxSlider(-45f, 45f)] private Vector2 _angleRange = new Vector2(-15f, 5f);
        [SerializeField, Min(0.01f)] private float _accelFrequency = 1.5f;

        [Header("Rotation")]
        [SerializeField] private float _spinAngle = 80f;
        [SerializeField, Min(0.01f)] private float _spinFrequency = 2f;

        private SpriteRenderer _sprite;
        private Camera _camera;
        private SecondOrderDynamics<Vector2> _velocity;
        private SecondOrderDynamics<float> _spin;
        private Vector2 _direction;
        private float _speed;
        private float _spinTarget;
        private float _side;
        private float _time;
        private Vector2 _vanishingPoint;
        private float _startScale;
        private float _startDistance;
        private VisualEffect _smoke;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            enabled = false;
        }

        public void Begin(Perspective road)
        {
            if (enabled) return;
            enabled = true;
            _camera = Camera.main;
            
            _side = 1f;
            if (ScreenX() < 0.5f) _side = -1f;
            Vector2 edge = road.EdgeDirection(_side < 0f);
            float angle = Random.Range(_angleRange.x, _angleRange.y);
            _direction = Quaternion.Euler(0f, 0f, -_side * angle) * edge;
            _speed = Random.Range(_speedRange.x, _speedRange.y);
            _velocity = new SecondOrderDynamics<Vector2>(_accelFrequency, 1f, 0f, Vector2.zero, new Linear2D());

            _vanishingPoint = road.VanishingPoint;
            _startScale = transform.localScale.x;
            _startDistance = Mathf.Max(0.01f, Vector2.Distance(transform.position, _vanishingPoint));

            _spinTarget = -_side * _spinAngle;
            _spin = new SecondOrderDynamics<float>(_spinFrequency, SPIN_DAMPING, SPIN_RESPONSE, 0f, new Linear1D());

            if (_smokePrefab != null) _smoke = Instantiate(_smokePrefab, SmokePoint(), Quaternion.identity);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;
            _time += deltaTime;

            float scale = transform.localScale.x;
            Vector2 velocity = _velocity.Update(deltaTime, _direction * (_speed * scale));
            Vector2 position = (Vector2)transform.position + velocity * deltaTime;
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, 0f, _spin.Update(deltaTime, _spinTarget));
            scale = _startScale * Vector2.Distance(position, _vanishingPoint) / _startDistance;
            transform.localScale = new Vector3(scale, scale, scale);

            FollowWithSmoke(scale);
            if (ShouldCrash()) Crash(scale);
        }

        private void FollowWithSmoke(float scale)
        {
            if (_smoke == null) return;
            _smoke.transform.position = SmokePoint();
            _smoke.SetFloat(SMOKE_SIZE, scale * SMOKE_SIZE_FACTOR);
        }

        private bool ShouldCrash()
        {
            if (_time >= _durationRange.y) return true;
            if (_time < _durationRange.x) return false;
            float x = ScreenX();
            if (_side > 0f) return x > 1f - SCREEN_MARGIN;
            return x < SCREEN_MARGIN;
        }

        private void Crash(float scale)
        {
            if (_smoke != null) _smoke.Stop();
            if (_crashPrefab != null) {
                VisualEffect crash = Instantiate(_crashPrefab, ClampToScreen(SmokePoint()), Quaternion.identity);
                float crashScale = scale * _crashScale;
                crash.transform.localScale = new Vector3(crashScale, crashScale, crashScale);
            }
            Destroy(gameObject);
        }

        private float ScreenX()
        {
            return _camera.WorldToViewportPoint(transform.position).x;
        }

        // point du sprite où sort la fumée (0 = bas, 1 = haut) : suit la position, la rotation et la taille
        private Vector3 SmokePoint()
        {
            Bounds local = _sprite.sprite.bounds;
            float y = Mathf.Lerp(local.min.y, local.max.y, _smokeHeight);
            Vector3 point = transform.TransformPoint(new Vector3(local.center.x, y, 0f));
            point.z = 0f;
            return point;
        }
        private Vector3 ClampToScreen(Vector3 position)
        {
            Vector3 viewport = _camera.WorldToViewportPoint(position);
            viewport.x = Mathf.Clamp(viewport.x, SCREEN_MARGIN, 1f - SCREEN_MARGIN);
            // jamais caché sous le tableau de bord
            float y = Mathf.Max(position.y, _dashboardHeight);
            return new Vector3(_camera.ViewportToWorldPoint(viewport).x, y, 0f);
        }
    }
}
