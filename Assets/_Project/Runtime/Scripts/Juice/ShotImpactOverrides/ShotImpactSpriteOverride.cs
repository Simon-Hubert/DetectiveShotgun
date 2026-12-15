using UnityEngine;

namespace DShotgun
{
    public class ShotImpactSpriteOverride : AShotImpactOverride<Sprite[]>
    {
        
        
        public override void Override(GameObject shotImpact)
        {
            if (_ref == null || _ref.Length == 0) {
                shotImpact.GetComponent<SpriteRenderer>().sprite = null;
                return;
            }
            int rng = Random.Range(0, _ref.Length);
            shotImpact.GetComponent<SpriteRenderer>().sprite = _ref[rng];
        }
    }
}
