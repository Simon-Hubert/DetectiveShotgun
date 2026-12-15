using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun
{
    public class QuestEntry : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _title;

        [Header("Rature")]
        [SerializeField] private Sprite _strikeSprite;
        [SerializeField] private Color _strikeColor = Color.black;
        [SerializeField] private float _strikeHeight = 0.6f;
        [SerializeField] private float _strikeOffset = 0.55f;
        [SerializeField] private float _delay = 0.3f;
        [SerializeField] private float _lineDuration = 0.35f;
        [SerializeField] private float _maxAngle = 0.5f;

        private readonly List<Image> _strikes = new List<Image>();
        private RectTransform _strikeLayer;
        private bool _completed;
        private bool _animated;

        public void Init(JournalEntryData data)
        {
            _title.text = data.Text;
        }

        public void Complete()
        {
            _completed = true;
        }

        public void PlayPendingStrike()
        {
            if (!_completed || _animated) return;
            _animated = true;
            StartCoroutine(StrikeRoutine());
        }

        private void OnDisable()
        {
            if (_strikes.Count == 0) _animated = false;
            foreach (Image strike in _strikes) strike.fillAmount = 1f;
        }

        private IEnumerator StrikeRoutine()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            _title.ForceMeshUpdate();
            BuildStrikes();

            yield return new WaitForSeconds(_delay);
            foreach (Image strike in _strikes)
            {
                float t = 0f;
                while (t < _lineDuration)
                {
                    t += Time.deltaTime;
                    strike.fillAmount = Mathf.Clamp01(t / _lineDuration);
                    yield return null;
                }
                strike.fillAmount = 1f;
            }
        }

        private RectTransform GetStrikeLayer()
        {
            if (_strikeLayer) return _strikeLayer;
            RectTransform title = _title.rectTransform;
            _strikeLayer = new GameObject("Ratures", typeof(RectTransform)).GetComponent<RectTransform>();
            _strikeLayer.SetParent(title.parent, false);
            _strikeLayer.SetSiblingIndex(title.GetSiblingIndex() + 1);
            
            //cacaboudingue merci Unity
            _strikeLayer.anchorMin = title.anchorMin;
            _strikeLayer.anchorMax = title.anchorMax;
            _strikeLayer.pivot = title.pivot;
            _strikeLayer.anchoredPosition = title.anchoredPosition;
            _strikeLayer.sizeDelta = title.sizeDelta;
            _strikeLayer.localRotation = title.localRotation;
            _strikeLayer.localScale = title.localScale;
            return _strikeLayer;
        }

        private void BuildStrikes()
        {
            RectTransform layer = GetStrikeLayer();
            TMP_TextInfo info = _title.textInfo;
            float scale = _title.fontSize / _title.font.faceInfo.pointSize;
            float meanLine = _title.font.faceInfo.meanLine * scale;
            float height = _title.fontSize * _strikeHeight;

            for (int i = 0; i < info.lineCount; i++)
            {
                TMP_LineInfo line = info.lineInfo[i];
                if (line.visibleCharacterCount == 0) continue;
                float left = info.characterInfo[line.firstVisibleCharacterIndex].bottomLeft.x;
                float right = info.characterInfo[line.lastVisibleCharacterIndex].topRight.x;
                float margin = height * 0.3f;

                GameObject go = new GameObject("Rature", typeof(RectTransform), typeof(Image)); //c'est ok daccord Simon ?
                RectTransform rt = (RectTransform)go.transform;
                rt.SetParent(layer, false);
                rt.pivot = new Vector2(0f, 0.5f);
                rt.sizeDelta = new Vector2(right - left + margin * 2f, height);
                rt.localPosition = new Vector3(left - margin, line.baseline + meanLine * _strikeOffset, 0f);
                rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-_maxAngle, _maxAngle));

                Image img = go.GetComponent<Image>();
                
                //Donner moi une fonction qui fait tout ça Unity SVP ça me casse les ..... tout ça
                img.sprite = _strikeSprite;
                img.color = _strikeColor;
                img.raycastTarget = false;
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Horizontal;
                img.fillOrigin = (int)Image.OriginHorizontal.Left;
                img.fillAmount = 0f;
                _strikes.Add(img);
            }
        }
    }
}
