using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class PasserbyFactory : MonoBehaviour
    {
        [SerializeField] private Perspective _persp;
        [SerializeField] private float _spawnInterval;
        [SerializeField] private Passerby[] _passerbyPrefabs;
        [SerializeField] private SpriteRenderer _occluder;

        private void Start() {
            _ = ExecuteAsync();
        }
        
        private async Awaitable ExecuteAsync() {
            try
            {
                while (true)
                {
                    await Awaitable.WaitForSecondsAsync(_spawnInterval, destroyCancellationToken);
                    SpawnPasserby();
                }
            }
            catch
            {
                // ignored
            }
        }

        private void SpawnPasserby()
        {
            int rng = Random.Range(0, _passerbyPrefabs.Length);
            Passerby passerby = Instantiate(_passerbyPrefabs[rng]);
            float p = Random.value;
            passerby.Init(p > 0.5f, _persp, _occluder);
        }
    }
}
