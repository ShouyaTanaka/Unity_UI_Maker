using System;
using Cysharp.Threading.Tasks;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace UnityUIMaker.UIFramework.Components
{
    [RequireComponent(typeof(Button))]
    public sealed class SafeButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField, Min(0f)] private float throttleSeconds = 0.2f;
        [SerializeField] private bool disableWhileRunning = true;

        private readonly Subject<Unit> clicked = new();
        private bool isRunning;

        public IObservable<Unit> OnClicked => clicked;

        private void Awake()
        {
            if (button == null)
            {
                button = GetComponent<Button>();
            }
        }

        private void OnEnable()
        {
            button.OnClickAsObservable()
                .ThrottleFirst(TimeSpan.FromSeconds(throttleSeconds))
                .Where(_ => !isRunning)
                .Subscribe(_ => clicked.OnNext(Unit.Default))
                .AddTo(this);
        }

        public IDisposable BindAsync(Func<UniTask> asyncAction)
        {
            return OnClicked.Subscribe(async _ =>
            {
                try
                {
                    isRunning = true;
                    if (disableWhileRunning)
                    {
                        button.interactable = false;
                    }

                    await asyncAction();
                }
                finally
                {
                    isRunning = false;
                    if (disableWhileRunning)
                    {
                        button.interactable = true;
                    }
                }
            });
        }
    }
}
