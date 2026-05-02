using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;


namespace PlaywrightFramework.helpMethods
{
    public class AlertMethods
    {
        public IPage Page { get; private set; }

        public AlertMethods(IPage page)
        {
            Page = page;
        }

        public async Task<Task<bool>> FillAlertAsync(string value)
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

            void DialogHandler(object sender, IDialog dialog)
            {
                Task.Run(async () => await HandleDialogAsync(dialog, value, tcs));
                Page.Dialog -= DialogHandler;
            }

            Page.Dialog += DialogHandler;

            return tcs.Task;
        }

        public async Task<Task<bool>> DismissAlertAsync()
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

            void DialogHandler(object sender, IDialog dialog)
            {
                Task.Run(async () => await HandleDismissAsync(dialog, tcs));

                Page.Dialog -= DialogHandler;
            }

            Page.Dialog += DialogHandler;

            return tcs.Task;
        }

        public async Task<Task<bool>> AcceptAlertAsync()
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();

            void DialogHandler(object sender, IDialog dialog)
            {
                Task.Run(async () => await HandleAcceptAsync(dialog, tcs));
                Page.Dialog -= DialogHandler;
            }

            Page.Dialog += DialogHandler;

            return tcs.Task;
        }

        private async Task HandleDialogAsync(IDialog dialog, string value, TaskCompletionSource<bool> tcs)
        {
            try
            {
                await dialog.AcceptAsync(value);
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        }

        private async Task HandleDismissAsync(IDialog dialog, TaskCompletionSource<bool> tcs)
        {
            try
            {
                await dialog.DismissAsync();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        }

        private async Task HandleAcceptAsync(IDialog dialog, TaskCompletionSource<bool> tcs)
        {
            try
            {
                await dialog.AcceptAsync();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
        }
    }
}
