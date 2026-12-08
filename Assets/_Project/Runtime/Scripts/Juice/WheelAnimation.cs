using System;
using UnityEngine;

namespace DShotgun
{
    public class WheelAnimation : MonoBehaviour
    {
        [SerializeField] private FollowMouse _shotgun;
        

        private void Update()
        {
            Vector2 dir = (Vector2)Camera.main.ScreenToWorldPoint(_shotgun.GetVFXSpawnPos) - (Vector2)transform.position;
            dir.Normalize();
            float targetAngle = Mathf.Atan2(dir.y, dir.x);
            targetAngle = Mathf.DeltaAngle(transform.rotation.eulerAngles.z, targetAngle*Mathf.Rad2Deg);
            transform.rotation *= Quaternion.Euler(0, 0, targetAngle+90f);
        }


        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawSphere(Camera.main.ScreenToWorldPoint(_shotgun.GetVFXSpawnPos), 0.5f);
            Gizmos.DrawSphere(transform.position, 0.5f);
        }
    }
}
