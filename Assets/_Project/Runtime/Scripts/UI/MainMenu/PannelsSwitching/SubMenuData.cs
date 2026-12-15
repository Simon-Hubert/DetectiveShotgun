using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace DShotgun
{
    [Serializable]
    public struct SubMenuData
    {
        [SerializeField] private string _label;
        public string Label { get => _label; }

        [FormerlySerializedAs("_channelLoader")] [SerializeField] private PannelLoader pannelLoader;
        public PannelLoader PannelLoader { get => pannelLoader; }
    }
}
