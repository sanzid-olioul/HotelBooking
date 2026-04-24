namespace HotelXAI.Web.Service
{
    public class DialogService
    {
        public enum DialogType
        {
            Confirmation,
            Alert,
            Custom
        }

        public enum DialogResult
        {
            Cancel,
            Confirm,
            Yes,
            No,
            Ok,
            Custom
        }

        public class DialogOptions
        {
            public string Title { get; set; } = "Dialog";
            public string Message { get; set; } = "";
            public string ConfirmButtonText { get; set; } = "Confirm";
            public string CancelButtonText { get; set; } = "Cancel";
            public DialogType Type { get; set; } = DialogType.Confirmation;
            public string? CssClass { get; set; }
            public bool ShowCancelButton { get; set; } = true;
        }

        private DialogOptions? _currentDialog;
        private TaskCompletionSource<DialogResult>? _dialogResultTask;

        public event Action? OnDialogShown;
        public event Action? OnDialogClosed;

        public Task<DialogResult> ConfirmAsync(string title, string message, string confirmText = "Confirm", string cancelText = "Cancel")
        {
            return ShowDialogAsync(new DialogOptions
            {
                Title = title,
                Message = message,
                ConfirmButtonText = confirmText,
                CancelButtonText = cancelText,
                Type = DialogType.Confirmation,
                ShowCancelButton = true
            });
        }

        public Task<DialogResult> AlertAsync(string title, string message)
        {
            return ShowDialogAsync(new DialogOptions
            {
                Title = title,
                Message = message,
                ConfirmButtonText = "Ok",
                Type = DialogType.Alert,
                ShowCancelButton = false
            });
        }

        public Task<DialogResult> ShowDialogAsync(DialogOptions options)
        {
            _currentDialog = options;
            _dialogResultTask = new TaskCompletionSource<DialogResult>();
            OnDialogShown?.Invoke();
            return _dialogResultTask.Task;
        }

        public DialogOptions? GetCurrentDialog()
        {
            return _currentDialog;
        }

        public void HandleDialogResult(DialogResult result)
        {
            _currentDialog = null;
            _dialogResultTask?.SetResult(result);
            OnDialogClosed?.Invoke();
        }

        public void Close()
        {
            _currentDialog = null;
            _dialogResultTask?.SetCanceled();
            OnDialogClosed?.Invoke();
        }
    }
}
