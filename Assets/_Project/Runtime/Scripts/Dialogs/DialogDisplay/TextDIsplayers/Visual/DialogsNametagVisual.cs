using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DShotgun.Dialogs
{
    public class DialogsNametagVisual : MonoBehaviour
    {
        [SerializeField] private Image _nametagRdr;
        public Sprite SetNametagSprite { set => _nametagRdr.sprite = value; }
        [SerializeField] private TextMeshProUGUI _nameText;
        [Space(10)]
        [SerializeField] private Vector2 _startPosOffset;
        [SerializeField] private AnimationCurve _curve;

        private Vector2 _initPos;

        
        private void Start() {
            _initPos = _nametagRdr.transform.localPosition;

            HideNametagImmediate();
        }

        public void HideNametagImmediate() {
            _nametagRdr.transform.localPosition = _initPos + _startPosOffset;
            _nametagRdr.gameObject.SetActive(false);
        }
        public void ShowNametagImmediate(Sprite a_sprite, string a_name) {
            _nametagRdr.gameObject.SetActive(true);
            _nametagRdr.sprite = a_sprite;
            _nameText.text = a_name;
            _nametagRdr.transform.localPosition = _initPos;
        }
        
        public async Awaitable ShowNametagAsync(Sprite a_sprite, string a_name, float a_time, CancellationToken a_cancel) {
            try {
                _nametagRdr.gameObject.SetActive(true);
                _nametagRdr.sprite = a_sprite;
                _nameText.text = a_name;

                float timer = 0;
                while (timer < a_time && a_time != 0) {
                    _nametagRdr.transform.localPosition = Vector2.Lerp(_initPos + _startPosOffset, _initPos, _curve.Evaluate(timer / a_time));

                    await Awaitable.NextFrameAsync(a_cancel);
                    timer += Time.deltaTime;
                }
                
                _nametagRdr.transform.localPosition = _initPos;
            }
            catch (OperationCanceledException) {
                Debug.Log($"'{name}' : Show Nametag Async was cancelled by token", gameObject);
            }
            catch (Exception e) {
                Debug.LogError($"'{name}' : Show Nametag Async was cancelled - {e}", gameObject);
            }
            finally {
                
            }
        }
    }
}
