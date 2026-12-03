using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.VFX;

namespace DShotgun
{
    public class UIInventory : MonoBehaviour
    {
        [SerializeField] private UIItem[] _inventorySlots = new UIItem[5];
        [SerializeField] private PlayerInventory _playerInventory;
        [SerializeField, Tooltip("Animator du nuage de fumée (trigger Pouf) : déplacé sur la poche et rejoué quand un objet y arrive")] private Animator _pouf;
        [SerializeField, Tooltip("VFX de brillance joué sur la poche où un nouvel objet vient d'arriver")] private VisualEffect _shinePrefab;
        [SerializeField, Min(0f)] private float _shineDuration = 5f;
        [Header("Events")]
        [SerializeField] private UnityEvent OnLoadItem;
        [SerializeField] private UnityEvent OnUnloadItem;
            
        private static readonly int POUF_TRIGGER = Animator.StringToHash("Pouf");
        private int _loadedSlot;

        // Icône du slot : PickUpItemSequence y fait tomber l'objet ramassé
        public RectTransform GetSlot(int index) => (RectTransform)_inventorySlots[index].transform;

        private void OnEnable()
        {
            for (int i = 0; i < _inventorySlots.Length; i++)
            {
                _inventorySlots[i].SetId(i);
                _inventorySlots[i].OnDropInShotgun += LoadItem;
            }
            _playerInventory = FindAnyObjectByType<PlayerInventory>();
            _playerInventory.OnSlotChanged += UpdateSlot;
            ShotgunManager.OnShotgunUnloaded += UnloadItem;
        }

        private void OnDisable()
        {
            for (int i = 0; i < _inventorySlots.Length; i++)
            {
                if (_inventorySlots[i] != null) _inventorySlots[i].OnDropInShotgun -= LoadItem;
            }
            if (_playerInventory != null) _playerInventory.OnSlotChanged -= UpdateSlot;
            ShotgunManager.OnShotgunUnloaded -= UnloadItem;
        }

        private void LoadItem(int id)
        {
            ShotgunManager.LoadItem(_playerInventory.Inventory[id]);
            _loadedSlot = id;
            OnLoadItem?.Invoke();
        }

        private void UpdateSlot(int i, ItemData itemSlot)
        {
            if (itemSlot == null)
            {
                _inventorySlots[i].ChangeSprite(null);
                return;
            }

            _inventorySlots[i].ChangeSprite(itemSlot.Sprite);

            if (!_playerInventory.IsInitialized) return;
            PlayPouf(i);
            _ = PlayShine(i);
        }

        private void PlayPouf(int slot)
        {
            if (_pouf == null) return;

            RectTransform pocket = GetSlot(slot);
            _pouf.transform.position = pocket.TransformPoint(pocket.rect.center);
            _pouf.SetTrigger(POUF_TRIGGER);
        }

        private async Awaitable PlayShine(int slot)
        {
            if (_shinePrefab == null) return;

            RectTransform pocket = GetSlot(slot);
            CanvasGroup item = pocket.GetComponent<CanvasGroup>();
            Camera worldCamera = Camera.main;
            VisualEffect shine = Instantiate(_shinePrefab, worldCamera.transform);
            float remaining = _shineDuration;
            try
            {
                // UIItem baisse l'alpha quand l'objet est pris en main ou consommé
                while (remaining > 0f && item.alpha >= 1f)
                {
                    PlaceOnPocket(shine.transform, pocket, worldCamera);
                    if (IsPlayerFree()) remaining -= Time.deltaTime; //pas obligé de mettre le if
                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                }
                shine.Stop();
                Destroy(shine.gameObject, 2f);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private static void PlaceOnPocket(Transform shine, RectTransform pocket, Camera worldCamera)
        {
            Vector3 screen = pocket.TransformPoint(pocket.rect.center);
            screen.z = 1f;
            shine.position = worldCamera.ScreenToWorldPoint(screen);

            float unitsPerPixel = 2f * worldCamera.orthographicSize / worldCamera.pixelHeight;
            shine.localScale = Vector3.one * (100f * unitsPerPixel * pocket.lossyScale.x); //magie des maths
        }

        private static bool IsPlayerFree()
        {
            GameState state = GameManager.CurrentState;
            return state != GameState.Dialogue && state != GameState.Transition && state != GameState.Paused;
        }

        private void UnloadItem()
        {
            if (_inventorySlots[_loadedSlot] != null) {
                _inventorySlots[_loadedSlot].ResetPosition();
                OnUnloadItem?.Invoke();
            }
        }
    }
}
