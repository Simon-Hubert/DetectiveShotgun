using FMODUnity;
using UnityEngine;

namespace DShotgun.Sound
{
    public class ShotImpactSoundOverride : AShotImpactOverride<EventReference>
    {
        public override void Override(GameObject shotImpact)
        {
            SoundManager.PlayOneShot(_ref);
        }
    }
}
