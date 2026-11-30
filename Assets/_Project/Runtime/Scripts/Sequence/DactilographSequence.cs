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
            await TransitionSingleton.ShowTextAsync(RichTextFormatter.GenerateTaggedText(_data));
            await Awaitable.WaitForSecondsAsync(1f); //TODO replace with player input
            TransitionSingleton.Hide();
        }
    }
}
