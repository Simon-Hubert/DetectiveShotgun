using System;
using System.Threading;
using HierarchySequences;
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
        
        [Header("Transition")]
        [SerializeField] private Sequence _transition;
        [Space(10)]
        [SerializeField] private Transform _displayPos;
        [SerializeField] private Transform _startPos;
        [Space(7)]
        [SerializeField] private Transform _frontParent;
        [SerializeField] private Transform _backParent;

        
        private void Start() {
            HideNametagImmediate();
        }

        public void HideNametagImmediate() {
            _nametagRdr.transform.position = _startPos.position;
            transform.SetParent(_backParent);
            
            _nametagRdr.gameObject.SetActive(false);
        }
        public void ShowNametagImmediate(Sprite a_sprite, string a_name) {
            _nametagRdr.gameObject.SetActive(true);
            _nametagRdr.sprite = a_sprite;
            _nameText.text = a_name;
            _nametagRdr.transform.position = _displayPos.position;
            
            transform.SetParent(_frontParent);
        }
        
        public async Awaitable ShowNametagAsync(Sprite a_sprite, string a_name, CancellationToken a_cancel) {
            try {
                _nametagRdr.gameObject.SetActive(true);
                _nametagRdr.transform.position = _startPos.position;
                _nametagRdr.sprite = a_sprite;
                _nameText.text = a_name;

                await _transition.ExecuteAsync();
                
                _nametagRdr.transform.position = _displayPos.position;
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
