using UnityEngine;

namespace DShotgun
{
    public class SegmentedProgressionBar : MonoBehaviour {
        [SerializeField] private ProgressBarSegment[] _segmentList;
        public int BarSize { get => _segmentList.Length; }
        [Space(7)]
        [SerializeField] private Color _activeColor = Color.white;
        [SerializeField] private Color _inactiveColor = Color.grey;

        public void ChangeValue(float a_percent) {
            if (_segmentList.Length <= 0) return;
            a_percent = Mathf.Clamp01(a_percent);

            int activeSegments = Mathf.CeilToInt((_segmentList.Length) * a_percent) - 1;

            for (int i = 0; i < _segmentList.Length; i++) {
                if (i <= activeSegments) _segmentList[i].img.color = _activeColor;
                else _segmentList[i].img.color = _inactiveColor;
            }
        }
    }
}