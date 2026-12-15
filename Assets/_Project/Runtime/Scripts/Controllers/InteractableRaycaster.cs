using System;
using System.Linq;
using UnityEngine;

namespace DShotgun
{
    public class InteractableRaycaster : MonoBehaviour
    {
        [SerializeField] Camera _camera;

        private void Start()
        {
            if (_camera == null) _camera = Camera.main;
        }
        public InteractableManager[] GetInteractableUnderPointer()
        {
            Vector2 worldPoint = _camera.ScreenToWorldPoint(InputReader.PointerPosition);
            return Physics2D.OverlapPointAll(worldPoint)
                .Select(hit => hit.GetComponent<InteractableManager>())
                .Where(interactable => interactable != null)
                .OrderByDescending(interactable => interactable.Priority)
                .ToArray();
        }
    }
}
