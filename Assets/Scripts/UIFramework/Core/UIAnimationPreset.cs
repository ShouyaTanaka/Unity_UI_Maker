using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UnityUIMaker.UIFramework.Core
{
    public static class UIAnimationPreset
    {
        public static async UniTask FadeIn(CanvasGroup canvasGroup, float duration, CancellationToken cancellationToken = default)
        {
            await Fade(canvasGroup, 1f, duration, cancellationToken);
        }

        public static async UniTask FadeOut(CanvasGroup canvasGroup, float duration, CancellationToken cancellationToken = default)
        {
            await Fade(canvasGroup, 0f, duration, cancellationToken);
        }

        public static async UniTask PopupIn(RectTransform rectTransform, float duration, CancellationToken cancellationToken = default)
        {
            rectTransform.DOKill();
            rectTransform.localScale = Vector3.one * 0.85f;
            rectTransform.DOScale(Vector3.one, duration).SetEase(Ease.OutBack);
            await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cancellationToken);
        }

        public static async UniTask PopupOut(RectTransform rectTransform, float duration, CancellationToken cancellationToken = default)
        {
            rectTransform.DOKill();
            rectTransform.DOScale(Vector3.one * 0.9f, duration).SetEase(Ease.InBack);
            await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cancellationToken);
        }

        private static async UniTask Fade(CanvasGroup canvasGroup, float targetAlpha, float duration, CancellationToken cancellationToken)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(targetAlpha, duration).SetEase(Ease.OutQuad);
            await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cancellationToken);
        }
    }
}
