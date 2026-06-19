using UniRx;
using UnityEngine;

namespace UnityUIMaker.UIFramework.Data
{
    public sealed class CurrencyStateService : MonoBehaviour
    {
        [SerializeField] private int initialCoin;
        [SerializeField] private int initialGem;
        [SerializeField] private int initialExp;

        private readonly IntReactiveProperty coin = new();
        private readonly IntReactiveProperty gem = new();
        private readonly IntReactiveProperty exp = new();

        public IReadOnlyReactiveProperty<int> Coin => coin;
        public IReadOnlyReactiveProperty<int> Gem => gem;
        public IReadOnlyReactiveProperty<int> Exp => exp;

        private void Awake()
        {
            coin.Value = Mathf.Max(0, initialCoin);
            gem.Value = Mathf.Max(0, initialGem);
            exp.Value = Mathf.Max(0, initialExp);
        }

        public void SetCoin(int value) => coin.Value = Mathf.Max(0, value);
        public void SetGem(int value) => gem.Value = Mathf.Max(0, value);
        public void SetExp(int value) => exp.Value = Mathf.Max(0, value);

        public void AddCoin(int delta) => SetCoin(coin.Value + delta);
        public void AddGem(int delta) => SetGem(gem.Value + delta);
        public void AddExp(int delta) => SetExp(exp.Value + delta);
    }
}
