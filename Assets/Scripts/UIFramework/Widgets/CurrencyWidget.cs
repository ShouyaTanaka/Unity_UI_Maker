using DG.Tweening;
using TMPro;
using UniRx;
using UnityEngine;
using UnityUIMaker.UIFramework.Data;

namespace UnityUIMaker.UIFramework.Widgets
{
    public sealed class CurrencyWidget : MonoBehaviour
    {
        [SerializeField] private CurrencyStateService currencyState;
        [SerializeField] private TMP_Text coinText;
        [SerializeField] private TMP_Text gemText;
        [SerializeField] private TMP_Text expText;
        [SerializeField] private bool pulseOnUpdate = true;

        private readonly CompositeDisposable disposables = new();

        private void OnEnable()
        {
            if (currencyState == null)
            {
                return;
            }

            currencyState.Coin.Subscribe(value => SetText(coinText, value)).AddTo(disposables);
            currencyState.Gem.Subscribe(value => SetText(gemText, value)).AddTo(disposables);
            currencyState.Exp.Subscribe(value => SetText(expText, value)).AddTo(disposables);

            if (pulseOnUpdate)
            {
                currencyState.Coin.Skip(1).Subscribe(_ => Pulse(coinText)).AddTo(disposables);
                currencyState.Gem.Skip(1).Subscribe(_ => Pulse(gemText)).AddTo(disposables);
                currencyState.Exp.Skip(1).Subscribe(_ => Pulse(expText)).AddTo(disposables);
            }
        }

        private void OnDisable()
        {
            disposables.Clear();
        }

        private static void SetText(TMP_Text label, int value)
        {
            if (label == null)
            {
                return;
            }

            label.text = value.ToString("N0");
        }

        private static void Pulse(TMP_Text label)
        {
            if (label == null)
            {
                return;
            }

            label.transform.DOKill();
            label.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 8, 0.7f);
        }
    }
}
