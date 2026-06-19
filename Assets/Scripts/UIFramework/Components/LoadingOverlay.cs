using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityUIMaker.UIFramework.Core;

namespace UnityUIMaker.UIFramework.Components
{
    public sealed class LoadingOverlay : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField, Min(0.05f)] private float transitionDuration = 0.15f;

        private readonly SemaphoreSlim semaphore = new(1, 1);
        private int showRequestCount;

        private void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        }

        public async UniTask ShowAsync(CancellationToken cancellationToken = default)
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                showRequestCount++;
                if (showRequestCount > 1)
                {
                    return;
                }

                gameObject.SetActive(true);
                canvasGroup.blocksRaycasts = true;
                await UIAnimationPreset.FadeIn(canvasGroup, transitionDuration, cancellationToken);
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async UniTask HideAsync(CancellationToken cancellationToken = default)
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                showRequestCount = Mathf.Max(0, showRequestCount - 1);
                if (showRequestCount > 0)
                {
                    return;
                }

                await UIAnimationPreset.FadeOut(canvasGroup, transitionDuration, cancellationToken);
                canvasGroup.blocksRaycasts = false;
                gameObject.SetActive(false);
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}
