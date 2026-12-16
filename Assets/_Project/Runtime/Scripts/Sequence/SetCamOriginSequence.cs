using HierarchySequences;
using NaughtyAttributes;
using UnityEngine;

namespace DShotgun
{
    public class SetCamOriginSequence : ASequencable
    {
        [SerializeField] private AimController _aimController;
        [SerializeField] private bool _useTransform;
        [SerializeField, ShowIf("_useTransform")]
        private Transform _transform;


        protected override async Awaitable OnPlay()
        {
            if (!_useTransform) {
                _aimController.SetOrigin(_aimController.transform.position);
            }
            else {
                _aimController.SetOrigin(_transform.position);
            }
        }
    }
}
