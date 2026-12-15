using UnityEngine;

namespace DShotgun.Sound
{
    public class ShotImpactSoundSurfaceOverride : AShotImpactOverride<ShootSurfaces>
    {
        public override void Override(GameObject shotImpact)
        {
            SoundManager.PlayShootSurface(_ref);
        }
    }
}
