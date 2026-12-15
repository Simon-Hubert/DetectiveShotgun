using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace DShotgun
{
    public class Perspective : MonoBehaviour
    {
        [SerializeField, Foldout("Perspective")] public Vector2 P0;
        [SerializeField, Foldout("Perspective")] public Vector2 P1;
        [SerializeField, Foldout("Perspective")] public Vector2 P2;
        [SerializeField, Foldout("Perspective")] public Vector2 P3;
        public Vector2 VanishingPoint {
            get {
                Vector2 a = P1 - P0;
                Vector2 b = P3 - P2;
                float cross = a.x * b.y - a.y * b.x;
                if (Mathf.Approximately(cross, 0f)) return P0;
                Vector2 d = P2 - P0;
                float t = (d.x * b.y - d.y * b.x) / cross;
                return P0 + a * t;
            }
        }
        public Vector2 EdgeDirection(bool left) {
            bool firstIsLeft = P1.x < P3.x;
            if (left == firstIsLeft) return (P1 - P0).normalized;
            return (P3 - P2).normalized;
        }

        private void OnDrawGizmosSelected() {
            Gizmos.DrawSphere(P0,0.15f);
            Gizmos.DrawSphere(P1,0.15f);
            Gizmos.DrawSphere(P2,0.15f);
            Gizmos.DrawSphere(P3,0.15f);
            Gizmos.DrawLine(P0,P1);
            Gizmos.DrawLine(P2,P3);
        }

    }
}
