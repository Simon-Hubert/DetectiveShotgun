using DShotgun.RichText;
using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class DactilographSequence : ASequencable
    {
        [SerializeField] private RichTextData _data;
        protected override async Awaitable OnPlay()
        {
            TransitionSingleton.Show();
            TransitionSingleton.HidePanel();
            string text = RichTextCompiler.Correct(RichTextFormatter.GenerateTaggedText(_data), RichTextTagRegistry.Default);
            await TransitionSingleton.ShowTextAsync(text);
            await Awaitable.WaitForSecondsAsync(1f); //TODO replace with player input
            TransitionSingleton.Hide();
        }
    }
}
