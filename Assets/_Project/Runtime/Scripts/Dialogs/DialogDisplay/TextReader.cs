using System;
using System.Threading;
using TMPro;
using UnityEngine;

namespace DShotgun.Dialogs
{
    public class TextReader : AReader
    {
        [SerializeField] private TextMeshProUGUI _textUI;
        [SerializeField] private SOCharacterDialogProfile _dialogProfile;
        
        private TextDumbReader _dumbReader;

        private TextDumbReader DumbReader
        {
            get
            {
                if (_dumbReader == null)
                {
                    _dumbReader = new TextDumbReader(_textUI);
                }
                return _dumbReader;
            }
        }
        

        public override void Clear()
        {
            _textUI.text = "";
        }

        public void ComputeText(string text) {
            _ = ComputeTextAsync(text, destroyCancellationToken);
        }
        public override async Awaitable ComputeTextAsync(string text, CancellationToken cancel)
        {
            await DumbReader.ComputeTextAsync(text, _dialogProfile, cancel);
        }
    }
}
