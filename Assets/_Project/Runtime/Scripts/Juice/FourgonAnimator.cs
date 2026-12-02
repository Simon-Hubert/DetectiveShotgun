using System;
using UnityEngine;

namespace DShotgun
{
    public class FourgonAnimator : MonoBehaviour
    {
        private Vector2 _origin;

        [SerializeField] private float _frequency;
        [SerializeField] private float _amplitude;

        private void OnEnable()
        {
            _origin = transform.position;
        }

        private void Update()
        {
            transform.position = _origin + new Vector2(_amplitude * Mathf.Sin(Time.time * _frequency),0);
        }


        private void OnDrawGizmos()
        {
            Gizmos.DrawLine(transform.position - new Vector3(_amplitude,0,0), transform.position + new Vector3(_amplitude,0,0));
        }
    }
}
