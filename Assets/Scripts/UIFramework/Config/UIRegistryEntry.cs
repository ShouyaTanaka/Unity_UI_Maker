using System;
using UnityEngine;
using UnityUIMaker.UIFramework.Core;

namespace UnityUIMaker.UIFramework.Config
{
    [Serializable]
    public sealed class UIRegistryEntry
    {
        public UIElementId id = UIElementId.None;
        public UIView prefab;
    }
}
