namespace FitnessClub.Mvvm;

// Базовая ViewModel страницы: статусные сообщения и единая обработка ошибок БД
public abstract class PageViewModel : ObservableObject
{
    private string _statusMessage = "";
    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (Set(ref _statusMessage, value))
                OnPropertyChanged(nameof(HasStatus));
        }
    }

    public bool HasStatus => !string.IsNullOrWhiteSpace(StatusMessage);

    private bool _statusIsError;
    public bool StatusIsError
    {
        get => _statusIsError;
        private set => Set(ref _statusIsError, value);
    }

    protected void SetStatus(string message, bool isError = false)
    {
        StatusIsError = isError;
        StatusMessage = message;
    }

    protected void ClearStatus()
    {
        StatusIsError = false;
        StatusMessage = "";
    }

    protected bool TryExecute(Action action, string errorPrefix)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex)
        {
            SetStatus($"{errorPrefix}: {ex.Message}", true);
            return false;
        }
    }
}
