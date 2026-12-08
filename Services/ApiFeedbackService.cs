namespace hotel.Services;

public enum ToastType
{
    Success,
    Error,
    Info
}

public sealed class ToastMessage
{
    public ToastMessage(string id, string message, ToastType type)
    {
        Id = id;
        Message = message;
        Type = type;
    }

    public string Id { get; }
    public string Message { get; }
    public ToastType Type { get; }
}

public sealed class ApiFeedbackService
{
    private readonly List<ToastMessage> _toasts = [];
    private int _activeRequests;

    public IReadOnlyList<ToastMessage> Toasts => _toasts;
    public bool IsLoading => _activeRequests > 0;
    public event Action? OnChange;

    public void BeginRequest()
    {
        _activeRequests++;
        NotifyChanged();
    }

    public void EndRequest()
    {
        _activeRequests = Math.Max(0, _activeRequests - 1);
        NotifyChanged();
    }

    public void ShowSuccess(string message) => Show(message, ToastType.Success);
    public void ShowError(string message) => Show(message, ToastType.Error);
    public void ShowInfo(string message) => Show(message, ToastType.Info);

    public void Dismiss(string id)
    {
        var toast = _toasts.FirstOrDefault(x => x.Id == id);
        if (toast is null)
            return;

        _toasts.Remove(toast);
        NotifyChanged();
    }

    private void Show(string message, ToastType type)
    {
        var toast = new ToastMessage(Guid.NewGuid().ToString("N"), message, type);
        _toasts.Add(toast);
        NotifyChanged();
        _ = RemoveAfterDelayAsync(toast.Id);
    }

    private async Task RemoveAfterDelayAsync(string id)
    {
        await Task.Delay(4000);
        Dismiss(id);
    }

    private void NotifyChanged() => OnChange?.Invoke();
}
