using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UnityUIMaker.UIFramework.Core
{
    public class UIView : MonoBehaviour
    {
        [SerializeField] private float transitionDuration = 0.2f;
        protected CanvasGroup CanvasGroup { get; private set; }

        public bool IsVisible { get; private set; }

        protected virtual void Awake()
        {
            CanvasGroup = GetComponent<CanvasGroup>();
            if (CanvasGroup == null)
            {
                CanvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        public virtual async UniTask ShowAsync(CancellationToken cancellationToken = default)
        {
            gameObject.SetActive(true);
            CanvasGroup.interactable = false;
            CanvasGroup.blocksRaycasts = false;
            await UIAnimationPreset.FadeIn(CanvasGroup, transitionDuration, cancellationToken);
            CanvasGroup.interactable = true;
            CanvasGroup.blocksRaycasts = true;
            IsVisible = true;
        }

        public virtual async UniTask HideAsync(CancellationToken cancellationToken = default)
        {
            CanvasGroup.interactable = false;
            CanvasGroup.blocksRaycasts = false;
            await UIAnimationPreset.FadeOut(CanvasGroup, transitionDuration, cancellationToken);
            gameObject.SetActive(false);
            IsVisible = false;
        }
    }
}
