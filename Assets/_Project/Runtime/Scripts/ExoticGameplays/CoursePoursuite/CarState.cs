using UnityEngine;

namespace DShotgun
{
    public class CarState : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _carSprite;
        [SerializeField] private Sprite[] _damageLevels;

        private int _currentDmg = -1;
        
        public void OnCarHit()
        {
            Debug.Log("Car HIIIIIIIIIITTTTTTTTTTT");
            _currentDmg++;
            if (_currentDmg >= _damageLevels.Length) return;
            _carSprite.sprite = _damageLevels[_currentDmg];
        }
    }
}
