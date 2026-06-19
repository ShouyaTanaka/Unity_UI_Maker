using System.Threading;
using Cysharp.Threading.Tasks;

namespace UnityUIMaker.UIFramework.Core
{
    public class UIModal : UIView
    {
        private UniTaskCompletionSource<bool> completionSource;

        public async UniTask<bool> ShowAndWaitAsync(CancellationToken cancellationToken = default)
        {
            completionSource = new UniTaskCompletionSource<bool>();
            await ShowAsync(cancellationToken);
            using (cancellationToken.Register(() => completionSource.TrySetCanceled()))
            {
                return await completionSource.Task;
            }
        }

        protected void Complete(bool confirmed)
        {
            completionSource?.TrySetResult(confirmed);
        }
    }
}
