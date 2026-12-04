using HierarchySequences;
using UnityEngine;

namespace DShotgun
{
    public class WaitNextFrameSequence : ASequencable
    {
        protected override async Awaitable OnPlay() {
            await Awaitable.NextFrameAsync();
        }
    }
}
