using System.Collections.Generic;
using UnityEngine;
using UnityUIMaker.UIFramework.Core;

namespace UnityUIMaker.UIFramework.Config
{
    [CreateAssetMenu(fileName = "UIRegistry", menuName = "UI Maker/UI Registry")]
    public sealed class UIRegistry : ScriptableObject
    {
        [SerializeField] private List<UIRegistryEntry> entries = new();
        private Dictionary<UIElementId, UIView> lookup;

        private void OnEnable()
        {
            RebuildLookup();
        }

        public UIView GetPrefab(UIElementId id)
        {
            if (lookup == null)
            {
                RebuildLookup();
            }

            return lookup.TryGetValue(id, out var prefab) ? prefab : null;
        }

        private void RebuildLookup()
        {
            lookup = new Dictionary<UIElementId, UIView>(entries.Count);
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry == null || entry.prefab == null || entry.id == UIElementId.None)
                {
                    continue;
                }

                lookup[entry.id] = entry.prefab;
            }
        }
    }
}
