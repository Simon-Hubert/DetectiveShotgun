using UnityEngine;
using UnityEngine.UI;
using HierarchySequences;
using TMPro;

namespace DShotgun.Dialogs
{
    public class TextBoxesVisual : MonoBehaviour
    {
        [SerializeField] private Transform _textBoxParent;
        [Space(10)]
        [SerializeField] public Image backgroundImg;
        [SerializeField] public Image textZoneImg;
        [Space(7)]
        [SerializeField] private DialogsNametagVisual _nametagLeft;
        [SerializeField] private DialogsNametagVisual _nametagRight;
        
        [Header("Transition")]
        [SerializeField] public Sequence outTransition;
        [SerializeField] public Sequence inTransition;
        [Space(7)]
        [SerializeField] private Transform _OutTarget;
        public void OutPosImmediate() {
            _textBoxParent.localPosition = _OutTarget.localPosition;
            _textBoxParent.localScale = _OutTarget.localScale;
            _textBoxParent.localRotation = _OutTarget.localRotation;
        }
        [SerializeField] private Transform _InTarget;
        public void InPosImmediate() {
            _textBoxParent.localPosition = _InTarget.localPosition;
            _textBoxParent.localScale = _InTarget.localScale;
            _textBoxParent.localRotation = _InTarget.localRotation;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns>The prepared Nametag</returns>
        public DialogsNametagVisual PrepareNametag(CharaPos a_posing) => PrepareNametag((int)a_posing);
        public DialogsNametagVisual PrepareNametag(int a_posing) {
            switch (a_posing) {
                case (int)CharaPos.RIGHT :
                case (int)CharaPos.MIDDLE :
                    _nametagLeft.HideNametagImmediate();
                    return _nametagRight;
                
                case (int)CharaPos.LEFT :
                default :
                    _nametagRight.HideNametagImmediate();
                    return _nametagLeft;
            }
        }
    }
}
