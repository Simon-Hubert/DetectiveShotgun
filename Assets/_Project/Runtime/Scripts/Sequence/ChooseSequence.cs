using System;
using HierarchySequences;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DShotgun
{
    public class ChooseSequence : Sequence
    {
        protected override async Awaitable OnPlay()
        {
            int rng = Random.Range(0, _sequence.Count - 1);
            
            try {
                await _sequence[rng].ExecuteAsync();
            }
            catch (OperationCanceledException oce) {
                //ignored
            }
        }
    }
}
