using UnityEngine;
using UnityEngine.UI;
using HierarchySequences;

namespace DShotgun.Dialogs
{
    public class TextBoxesVisual : MonoBehaviour
    {
        [SerializeField] public Image _background, _textZone;
        [SerializeField] private DialogsNametagVisual _nametagLeft, _nametagRight;
        
        [Header("Transition")]
        [SerializeField] private Sequence _OutTransition;
        [SerializeField] private Sequence _InTransition;
        [Space(7)]
        [SerializeField] private float _nametagTransiTime = 1f;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="a_posing"></param>
        /// <returns>The prepared Nametag</returns>
        public DialogsNametagVisual PrepareNametag(CharaPos a_posing) {
            switch (a_posing) {
                case CharaPos.RIGHT :
                case CharaPos.MIDDLE :
                    _nametagLeft.HideNametagImmediate();
                    return _nametagRight;
                
                case CharaPos.LEFT :
                default :
                    _nametagRight.HideNametagImmediate();
                    return _nametagLeft;
            }
        }

        public void SetDecoyParent(Image a_decoy) {
            a_decoy.transform.SetParent(_background.transform.parent);
            
            a_decoy.transform.localPosition = _background.transform.localPosition;
            a_decoy.transform.localScale = _background.transform.localScale;
            a_decoy.transform.localRotation = _background.transform.localRotation;

            a_decoy.sprite = _background.sprite;
        }
    }
}
