using UnityEngine;

namespace DShotgun
{
    public class ShotImpactVFXAboveBlurOverride : MonoBehaviour, IOverrider
    {
        public void Override(GameObject shotImpact)
        {
            SetLayer(shotImpact, LayerMask.NameToLayer(BlurOverlayCamera.LAYER));
        }

        public static void SetLayer(GameObject root, int layer)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                child.gameObject.layer = layer;
            }
        }
    }
}
