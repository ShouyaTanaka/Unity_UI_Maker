using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityUIMaker.UIFramework.Core;

namespace UnityUIMaker.UIFramework.Components
{
    public sealed class ToastOverlay : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text messageText;
        [SerializeField, Min(0.05f)] private float fadeDuration = 0.2f;
        [SerializeField, Min(0.05f)] private float visibleDuration = 1.5f;

        private readonly SemaphoreSlim toastSemaphore = new(1, 1);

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

        public async UniTask ShowToastAsync(string message, CancellationToken cancellationToken = default)
        {
            await toastSemaphore.WaitAsync(cancellationToken);
            try
            {
                gameObject.SetActive(true);
                if (messageText != null)
                {
                    messageText.text = message;
                }

                await UIAnimationPreset.FadeIn(canvasGroup, fadeDuration, cancellationToken);
                await UniTask.Delay(TimeSpan.FromSeconds(visibleDuration), cancellationToken: cancellationToken);
                await UIAnimationPreset.FadeOut(canvasGroup, fadeDuration, cancellationToken);
                gameObject.SetActive(false);
            }
            finally
            {
                toastSemaphore.Release();
            }
        }
    }
}
