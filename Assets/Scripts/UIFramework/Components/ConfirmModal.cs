using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityUIMaker.UIFramework.Core;

namespace UnityUIMaker.UIFramework.Components
{
    public sealed class ConfirmModal : UIModal
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button okButton;
        [SerializeField] private Button cancelButton;

        protected override void Awake()
        {
            base.Awake();
            if (okButton != null)
            {
                okButton.onClick.AddListener(OnConfirm);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.AddListener(OnCancel);
            }
        }

        private void OnDestroy()
        {
            if (okButton != null)
            {
                okButton.onClick.RemoveListener(OnConfirm);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveListener(OnCancel);
            }
        }

        public void Configure(string title, string message)
        {
            if (titleText != null)
            {
                titleText.text = title;
            }

            if (messageText != null)
            {
                messageText.text = message;
            }
        }

        private void OnConfirm()
        {
            Complete(true);
        }

        private void OnCancel()
        {
            Complete(false);
        }
    }
}
