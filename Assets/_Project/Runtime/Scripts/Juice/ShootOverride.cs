using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class ShootOverride : MonoBehaviour
    {
        public Sprite GetSprite()
        {
            SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                return spriteRenderer.sprite;
            }
            
            Image image = GetComponentInChildren<Image>();
            if (image != null)
            {
                return image.sprite;
            }

            return null;
        }
    }
}
