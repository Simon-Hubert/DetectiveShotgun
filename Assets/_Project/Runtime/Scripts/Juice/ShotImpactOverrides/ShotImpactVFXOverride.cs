using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

namespace DShotgun
{
    public class ShotImpactVFXOverride : AShotImpactOverride<List<VisualEffectAsset>>
    {
        public override void Override(GameObject shotImpact)
        {
            SetVfxs(shotImpact, _ref); //voila c bon t'es content (va pas me casser les couilles longtemps celui la)
        }

        public static void SetVfxs(GameObject shotImpact, List<VisualEffectAsset> assets)
        {
            VisualEffect[] vfxs = shotImpact.GetComponentsInChildren<VisualEffect>();
            for (int i = 0; i < vfxs.Length; i++)
            {
                vfxs[i].visualEffectAsset = null;
                if (i < assets.Count) vfxs[i].visualEffectAsset = assets[i];
            }
        }
    }
}
