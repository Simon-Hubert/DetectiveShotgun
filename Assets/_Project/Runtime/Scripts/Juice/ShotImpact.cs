using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

namespace DShotgun
{
    public class ShotImpact : MonoBehaviour
    {
        private InteractableController _ic;
        [SerializeField] private ImpactPool _pool;
        [SerializeField] private UnityEvent _onShoot;
        [Space(7)]
        [SerializeField, Tooltip("Distance de l'œil virtuel du tireur devant la planche : plus elle est petite, plus les éclats partent de biais sur les bords de l'écran")]
        private float _shooterDistance = 6f;

        [SerializeField] private LayerMask _depthLayer;
        [SerializeField] private AnimationCurve _depthCurve;
        [SerializeField] private float _depthScale;

        private static readonly int IMPACT_EVENT = Shader.PropertyToID("OnImpact");
        private static readonly int POSITION_ATTRIBUTE = Shader.PropertyToID("position");
        private static readonly int DIRECTION_ATTRIBUTE = Shader.PropertyToID("direction");
        private static readonly int COLOR_ATTRIBUTE = Shader.PropertyToID("color");
        
        private const int SEARCH_RADIUS = 12;

        private void Start()
        {
            _ic = GetComponent<InteractableController>();
            if (_ic != null)
            {
                _ic.OnInteractableInteracted += Shoot;
            }
        }

        private void OnEnable()
        {
            if (!_ic) return;
            _ic.OnInteractableInteracted += Shoot;
        }

        private void OnDisable()
        {
            if (!_ic) return;
            _ic.OnInteractableInteracted -= Shoot;
        }

        private void Shoot(InteractableManager interactableManager)
        {
            _onShoot?.Invoke();

            Vector3 position = Camera.main.ScreenToWorldPoint(InputReader.PointerPosition);
            position.z = 0;

            GameObject impact = _pool.GetShotImpact();
            impact.transform.position = position;
            float depthScaling = GetDepth(position);
            impact.transform.localScale = impact.transform.localScale * depthScaling;

            Color color = Color.white;
            if (interactableManager != null)
            {
                foreach (IOverrider overrider in interactableManager.GetComponents<IOverrider>())
                {
                    overrider.Override(impact);
                }

                SpriteRenderer spriteRenderer = interactableManager.GetComponentInChildren<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    color = ReadPixel(spriteRenderer, new Vector3(position.x, position.y, spriteRenderer.transform.position.z));
                }
            }

            PlayVfxs(impact, color);
        }

        private float GetDepth(Vector3 position)
        {
            Collider2D hit = Physics2D.OverlapPoint(position, _depthLayer);
            if (hit) {
                SpriteRenderer sr = hit.GetComponent<SpriteRenderer>();
                if (sr) {
                    return _depthCurve.Evaluate(ReadPixel(sr, position).r) * _depthScale;
                }
            }

            return 1;
        }

        public void ShootOverride(ShootOverride shootOverrider)
        {
            _onShoot?.Invoke();

            Vector3 position = Camera.main.ScreenToWorldPoint(InputReader.PointerPosition);
            position.z = 0;

            GameObject impact = _pool.GetShotImpact();
            impact.transform.position = position;

            Color color = Color.white;
            if (shootOverrider != null)
            {
                foreach (IOverrider overrider in shootOverrider.GetComponents<IOverrider>())
                {
                    overrider.Override(impact);
                }

                Sprite sprite = shootOverrider.GetSprite();
                if (sprite != null)
                {
                    color = ReadPixel(shootOverrider.transform, sprite, new Vector3(position.x, position.y, shootOverrider.transform.position.z));
                }
            }

            PlayVfxs(impact, color);
        }

        private static Color ReadPixel(SpriteRenderer spriteRenderer, Vector3 worldImpact)
        {
            Sprite sprite = spriteRenderer.sprite;
            if (sprite == null || sprite.texture == null) return Color.white;

            Texture2D texture = sprite.texture;
            if (!texture.isReadable)
            {
                Debug.Log($"[SHOTIMPACT] Texture {texture.name} is not readable.");
                return Color.white;
            }
            Vector3 localImpact = spriteRenderer.transform.InverseTransformPoint(worldImpact);
            if (spriteRenderer.flipX) localImpact.x = -localImpact.x;
            if (spriteRenderer.flipY) localImpact.y = -localImpact.y;
            
            return Read(localImpact, sprite, texture);
        }
        
        private static Color ReadPixel(Transform transformGo, Sprite sp, Vector3 worldImpact)
        {
            Sprite sprite = sp;
            if (sprite == null || sprite.texture == null) return Color.white;

            Texture2D texture = sprite.texture;
            if (!texture.isReadable)
            {
                Debug.Log($"[SHOTIMPACT] Texture {texture.name} is not readable.");
                return Color.white;
            }
            Vector3 localImpact = (transformGo).InverseTransformPoint(worldImpact);
            return Read(localImpact, sprite, texture);
        }

        private static Color Read(Vector3 localImpact, Sprite sprite, Texture2D texture)
        {
            Vector2 inSprite = (Vector2)localImpact * sprite.pixelsPerUnit + sprite.pivot;
            Rect textureRect = sprite.textureRect;
            int centerX = Mathf.FloorToInt(textureRect.x - sprite.textureRectOffset.x + inSprite.x);
            int centerY = Mathf.FloorToInt(textureRect.y - sprite.textureRectOffset.y + inSprite.y);

            for (int radius = 0; radius <= SEARCH_RADIUS; radius++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != radius) continue;
                        int x = centerX + dx;
                        int y = centerY + dy;
                        if (x < textureRect.xMin || x >= textureRect.xMax || y < textureRect.yMin || y >= textureRect.yMax) continue;
                        Color pixel = texture.GetPixel(x, y);
                        if (pixel.a < 0.5f) continue;
                        return pixel.linear;
                    }
                }
            }
            return Color.white;
        }

        private void PlayVfxs(GameObject impact, Color color)
        {
            // normale vers la cam genre shotgun est toujours au centre de la scene
            Vector3 position = impact.transform.position;
            Vector3 eye = Camera.main.transform.position;
            Vector3 incoming = (position - new Vector3(eye.x, eye.y, -_shooterDistance)).normalized;
            Vector3 ejection = new Vector3(incoming.x, incoming.y, -incoming.z);

            foreach (VisualEffect vfx in impact.GetComponentsInChildren<VisualEffect>())
            {
                if (vfx.visualEffectAsset == null) continue;

                VFXEventAttribute attributes = vfx.CreateVFXEventAttribute();
                attributes.SetVector3(POSITION_ATTRIBUTE, position);
                attributes.SetVector3(DIRECTION_ATTRIBUTE, ejection);
                attributes.SetVector3(COLOR_ATTRIBUTE, new Vector3(color.r, color.g, color.b));
                vfx.SendEvent(IMPACT_EVENT, attributes);
            }
        }
    }
}
