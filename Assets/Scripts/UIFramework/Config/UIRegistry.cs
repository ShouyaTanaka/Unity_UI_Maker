using System.Collections.Generic;
using UnityEngine;
using UnityUIMaker.UIFramework.Core;

namespace UnityUIMaker.UIFramework.Config
{
    [CreateAssetMenu(fileName = "UIRegistry", menuName = "UI Maker/UI Registry")]
    public sealed class UIRegistry : ScriptableObject
    {
        [SerializeField] private List<UIRegistryEntry> entries = new();

        public UIView GetPrefab(UIElementId id)
        {
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry != null && entry.id == id)
                {
                    return entry.prefab;
                }
            }

            return null;
        }
    }
}
