using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DShotgun
{
    public class DropArea : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        private RectTransform _rectTransform;

        public static event Action OnItemApproach;
        public static event Action OnItemLeave;
        
        private void Start()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        private void OnDisable() => OnItemLeave?.Invoke();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerDrag == null) return;
            if (eventData.pointerDrag.GetComponent<UIItem>() == null) return;
            OnItemApproach?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData) => OnItemLeave?.Invoke();

        public void OnDrop(PointerEventData eventData)
        {
            if(eventData.pointerDrag == null) return;
            UIItem uiItem = eventData.pointerDrag.GetComponent<UIItem>();
            if(uiItem == null) return;

            uiItem.LockPosition();
            uiItem.RectTransform.anchoredPosition = _rectTransform.anchoredPosition;
            uiItem.DroppedInShotgun();
            OnItemLeave?.Invoke();
        }
    }
}
