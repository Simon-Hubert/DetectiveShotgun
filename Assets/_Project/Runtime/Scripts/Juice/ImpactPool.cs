using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class ImpactPool : MonoBehaviour
    {
        [SerializeField] private GameObject _shotImpactPrefab;
        [SerializeField] private Sprite[] _defaultSprites;
        [SerializeField] private int _maxImpact;

        private readonly Queue<GameObject> _inactiveShotImpactPool = new Queue<GameObject>();
        private readonly Queue<GameObject> _activeShotImpactPool = new Queue<GameObject>();

        public GameObject GetShotImpact()
        {
            if (_inactiveShotImpactPool.Count > 0) {
                GameObject go = _inactiveShotImpactPool.Dequeue();
                _activeShotImpactPool.Enqueue(go);
                go.SetActive(true);
                ResetToPrefab(go);
                return go;
            }

            if (_activeShotImpactPool.Count > 0) {
                GameObject go2 = _activeShotImpactPool.Dequeue();
                _activeShotImpactPool.Enqueue(go2);
                ResetToPrefab(go2);
                return go2;
            }

            throw new ArgumentException("All Pool's Queues are Empty");
        }

        // Le sprite et les vfx par défaut sont ceux du prefab
        private void ResetToPrefab(GameObject go)
        {
            int rng = Random.Range(0, _defaultSprites.Length);
            go.GetComponent<SpriteRenderer>().sprite = _defaultSprites[rng];
            go.transform.localScale = _shotImpactPrefab.transform.localScale;
            ShotImpactVFXAboveBlurOverride.SetLayer(go, _shotImpactPrefab.layer);

            VisualEffect[] vfxs = go.GetComponentsInChildren<VisualEffect>();
            VisualEffect[] defaults = _shotImpactPrefab.GetComponentsInChildren<VisualEffect>();
            for (int i = 0; i < vfxs.Length; i++) vfxs[i].visualEffectAsset = defaults[i].visualEffectAsset;
        }

        private void Start()
        {
            for (int i = 0; i < _maxImpact; i++) {
                GameObject go = Instantiate(_shotImpactPrefab, transform, true);
                go.SetActive(false);
                go.transform.rotation = Quaternion.Euler(0,0,Random.Range(0f,360f));
                _inactiveShotImpactPool.Enqueue(go);
            }
        }
    }
}
