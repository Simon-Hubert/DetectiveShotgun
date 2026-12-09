using UnityEngine;
using UnityEngine.VFX;

namespace DShotgun
{
    public class MuzzleFlash : MonoBehaviour
    {
        [SerializeField] private FollowMouse _muzzlePoint;
        [SerializeField] private VisualEffect _vfx;

        public void Play()
        {
            _vfx.transform.position = Camera.main.ScreenToWorldPoint(_muzzlePoint.GetVFXSpawnPos);
            var vector3 = _vfx.transform.position;
            vector3.z = 0;
            _vfx.transform.position = vector3;
            _vfx.transform.rotation = Quaternion.Euler(0,0,_muzzlePoint.GetVFXAngle);
            _vfx.Play();
        }
    }
}