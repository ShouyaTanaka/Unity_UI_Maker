using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityUIMaker.UIFramework.Config;

namespace UnityUIMaker.UIFramework.Core
{
    public sealed class UIManager : MonoBehaviour
    {
        [SerializeField] private UIRegistry registry;
        [SerializeField] private Transform windowRoot;
        [SerializeField] private Transform modalRoot;

        private readonly Stack<UIWindow> windowStack = new();
        private readonly Dictionary<UIElementId, UIView> cachedViews = new();
        private readonly SemaphoreSlim windowSemaphore = new(1, 1);
        private readonly SemaphoreSlim modalSemaphore = new(1, 1);
        private UIFactory factory;

        private void Awake()
        {
            factory = new UIFactory(registry);
        }

        public async UniTask<UIWindow> OpenWindowAsync(UIElementId id, CancellationToken cancellationToken = default)
        {
            await windowSemaphore.WaitAsync(cancellationToken);
            try
            {
                var target = GetOrCreate<UIWindow>(id, windowRoot);
                if (target == null)
                {
                    return null;
                }

                if (windowStack.Count > 0)
                {
                    var current = windowStack.Peek();
                    if (current == target)
                    {
                        return target;
                    }

                    await current.HideAsync(cancellationToken);
                }

                windowStack.Push(target);
                await target.ShowAsync(cancellationToken);
                return target;
            }
            finally
            {
                windowSemaphore.Release();
            }
        }

        public async UniTask<bool> BackAsync(CancellationToken cancellationToken = default)
        {
            await windowSemaphore.WaitAsync(cancellationToken);
            try
            {
                if (windowStack.Count <= 1)
                {
                    return false;
                }

                var current = windowStack.Pop();
                await current.HideAsync(cancellationToken);
                await windowStack.Peek().ShowAsync(cancellationToken);
                return true;
            }
            finally
            {
                windowSemaphore.Release();
            }
        }

        public async UniTask<bool> ShowModalAsync<TModal>(UIElementId id, CancellationToken cancellationToken = default) where TModal : UIModal
        {
            await modalSemaphore.WaitAsync(cancellationToken);
            try
            {
                var modal = GetOrCreate<TModal>(id, modalRoot);
                if (modal == null)
                {
                    return false;
                }

                var result = await modal.ShowAndWaitAsync(cancellationToken);
                await modal.HideAsync(cancellationToken);
                return result;
            }
            finally
            {
                modalSemaphore.Release();
            }
        }

        public async UniTask HideAllAsync(CancellationToken cancellationToken = default)
        {
            foreach (var pair in cachedViews)
            {
                if (pair.Value != null && pair.Value.IsVisible)
                {
                    await pair.Value.HideAsync(cancellationToken);
                }
            }
        }

        private TView GetOrCreate<TView>(UIElementId id, Transform parent) where TView : UIView
        {
            if (cachedViews.TryGetValue(id, out var cached) && cached != null)
            {
                return cached as TView;
            }

            var created = factory.Create(id, parent) as TView;
            if (created != null)
            {
                cachedViews[id] = created;
            }

            return created;
        }
    }
}
