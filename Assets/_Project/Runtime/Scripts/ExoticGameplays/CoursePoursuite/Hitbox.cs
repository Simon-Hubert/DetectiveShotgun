using System;
using UnityEngine;
using UnityEngine.Events;

namespace DShotgun
{
    public class Hitbox : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private UnityEvent _onPasserbyHit;
        [SerializeField] private UnityEvent _onProjectileHit;
        [SerializeField] private float _size;
        

        private void OnEnable()
        {
            Passerby.OnTryHit += CheckPasserbyHit;
            Projectile.OnTryHit += CheckProjectileHit;
        }
        
        private void OnDisable()
        {
            Passerby.OnTryHit -= CheckPasserbyHit;
            Projectile.OnTryHit -= CheckProjectileHit;
        }
        
        private void Update()
        {
            transform.position = _target.position;
        }
        
        private void CheckPasserbyHit(Passerby passerby)
        {
            Vector2 hitPos = passerby.transform.position;
            if(hitPos.x > transform.position.x + _size) return;
            if(hitPos.x < transform.position.x - _size) return;
            passerby.PlayHitVfx();
            _onPasserbyHit?.Invoke();
        }
        
        private void CheckProjectileHit(Vector2 hitPos)
        {
            Debug.Log(hitPos.x);
            Debug.Log(transform.position.x);
            if(hitPos.x > transform.position.x + _size) return;
            if(hitPos.x < transform.position.x - _size) return;
            Debug.Log("YAAAAAAAAAYYYYYYYy");
            _onProjectileHit?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawLine(transform.position - new Vector3(_size,0,0), transform.position + new Vector3(_size,0,0));
        }
    }
}
