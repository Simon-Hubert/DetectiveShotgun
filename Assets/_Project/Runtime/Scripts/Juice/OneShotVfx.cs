using UnityEngine;
using UnityEngine.VFX;

namespace DShotgun
{
    [RequireComponent(typeof(VisualEffect))]
    public class OneShotVfx : MonoBehaviour
    {
        private const float START_DELAY = 0.3f;

        [SerializeField] private float _maxLifetime = 5f;

        private VisualEffect _vfx;
        private float _age;

        private void Awake()
        {
            _vfx = GetComponent<VisualEffect>();
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age > _maxLifetime) Destroy(gameObject);
            if (_age < START_DELAY) return;
            if (_vfx.aliveParticleCount == 0) Destroy(gameObject);
        }
    }
}
