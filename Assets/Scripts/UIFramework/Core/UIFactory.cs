using UnityEngine;
using UnityUIMaker.UIFramework.Config;

namespace UnityUIMaker.UIFramework.Core
{
    public sealed class UIFactory
    {
        private readonly UIRegistry registry;

        public UIFactory(UIRegistry registry)
        {
            this.registry = registry;
        }

        public UIView Create(UIElementId id, Transform parent)
        {
            var prefab = registry.GetPrefab(id);
            if (prefab == null)
            {
                Debug.LogError($"UI prefab is not found: {id}");
                return null;
            }

            return Object.Instantiate(prefab, parent);
        }
    }
}
