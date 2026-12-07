using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DShotgun.Dialogs
{
    public class DialogsCharacterDisplay
    {
        [SerializeField] protected Image _leftCharaRdr,_middleCharaRdr,_rightCharaRdr;
        protected Image GetCharaImg(CharaPos a_posing) {
            switch (a_posing) {
                case CharaPos.LEFT:
                    return _leftCharaRdr;
                case CharaPos.MIDDLE:
                    return _middleCharaRdr;
                case CharaPos.RIGHT:
                    return _rightCharaRdr;
                default :
                    return null;
            }
        }
        
        protected EventTrigger _leftCharaTrigr, _middleCharaTrigr, _rightCharaTrigr;
        protected EventTrigger GetCharaTrigr(CharaPos a_posing) {
            switch (a_posing) {
                case CharaPos.LEFT:
                    return _leftCharaTrigr;
                case CharaPos.MIDDLE:
                    return _middleCharaTrigr;
                case CharaPos.RIGHT:
                    return _rightCharaTrigr;
                default :
                    return null;
            }
        }
        
        // protected Vector3 _leftCharaPos, _middleCharaPos, _rightCharaPos;
        // protected Vector3 GetCharaPos(CharaPos a_posing) {
        //     switch (a_posing) {
        //         case CharaPos.LEFT:
        //             return _leftCharaPos;
        //         case CharaPos.MIDDLE:
        //             return _middleCharaPos;
        //         case CharaPos.RIGHT:
        //             return _rightCharaPos;
        //         default :
        //             return Vector3.zero;
        //     }
        // }
        
        
        
    }
}