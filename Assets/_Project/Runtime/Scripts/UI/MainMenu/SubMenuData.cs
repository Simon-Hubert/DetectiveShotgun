using System;
using UnityEngine;

namespace DShotgun
{
    [Serializable]
    public struct SubMenuData
    {
        [SerializeField] private string _label;
        public string Label { get => _label; }

        [SerializeField] private GameObject[] _associatedGameobjects;
        public GameObject[] AssociatedGameObjects { get => _associatedGameobjects; }
    }
}
