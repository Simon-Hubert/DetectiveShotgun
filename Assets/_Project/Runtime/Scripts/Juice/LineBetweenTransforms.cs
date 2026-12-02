using Shapes;
using UnityEngine;

namespace DShotgun
{
    public class LineBetweenTransforms : ImmediateModeShapeDrawer
    {
        [SerializeField] private Transform _transformA;
        [SerializeField] private Transform _transformB;
        [SerializeField] private float _thickness;
        [SerializeField] private Color _color;
        
        public override void DrawShapes(Camera cam)
        {
            using (Draw.Command(cam))
            {
                Draw.Line(_transformA.position, _transformB.position, _thickness, _color);
            }
        }
    }
}
