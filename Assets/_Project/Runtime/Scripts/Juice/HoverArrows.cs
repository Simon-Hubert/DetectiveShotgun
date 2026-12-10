using System;
using System.Threading;
using System.Threading.Tasks;
using SMath;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace DShotgun
{
    public class HoverArrows : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private SpriteRenderer _sr;
        [SerializeField] private UnityEvent _onClickedEvent;
        
        [Header("Blinking")]
        [SerializeField] int blinkCount = 3;
        [SerializeField] float totalDuration = 5f;
        [SerializeField] int stateChangesPerBlink = 2;


        private bool _isHovered = false;
        private bool? _blinkHoverOverride = null;
        private CancellationTokenSource _blinkCts;

        private void Start()
        {
            _sr = GetComponent<SpriteRenderer>();
            Color color = _sr.color;
            color.a = 0;
            _sr.color = color;
        }

        private void Update()
        {
            Color color = _sr.color;

            if (GameManager.CurrentState == GameState.Playing)
            {
                bool targetHovered = _blinkHoverOverride ?? _isHovered;
                color.a = MathsUtils.ExpDecay(color.a, targetHovered ? 1f : 0f, 5f, Time.deltaTime);
            }
            else
            {
                color.a = 0;
            }

            _sr.color = color;
        }

        public void OnPointerEnter(PointerEventData ed)
        {
            Debug.Log("PointerEntered");
            _isHovered = true;
        }

        public void OnPointerExit(PointerEventData ed)
        {
            Debug.Log("PointerExited");
            _isHovered = false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (GameManager.CurrentState != GameState.Playing) return;
            _onClickedEvent?.Invoke();
        }

        public void Blink()
        {
            _blinkCts?.Cancel();
            _blinkCts?.Dispose();

            _blinkCts = new CancellationTokenSource();
            _ = BlinkAsync(_blinkCts.Token);
        }

        private async Task BlinkAsync(CancellationToken cancellationToken)
        {
            float delay = totalDuration / (blinkCount * stateChangesPerBlink);

            try
            {
                for (int i = 0; i < blinkCount; i++)
                {
                    _blinkHoverOverride = true;
                    await Awaitable.WaitForSecondsAsync(delay, cancellationToken);

                    _blinkHoverOverride = false;
                    await Awaitable.WaitForSecondsAsync(delay, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                _blinkHoverOverride = null;
            }
        }

        private void OnDestroy()
        {
            _blinkCts?.Cancel();
            _blinkCts?.Dispose();
            _blinkCts = null;
        }
    }
}