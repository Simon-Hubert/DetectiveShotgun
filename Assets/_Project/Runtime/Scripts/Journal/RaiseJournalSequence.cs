using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class RaiseJournalSequence : ASequencable
    {
        [SerializeField] private string _JournalEntryID;
        protected override async Awaitable OnPlay()
        {
            LogSink.RaiseJournalEntryByID(_JournalEntryID);
        }
        
#if UNITY_EDITOR
        protected override float Hue => Animator.StringToHash("RaiseJournalSequence");
#endif
    }
}
