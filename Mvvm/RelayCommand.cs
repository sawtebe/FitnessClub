using System.Windows.Input;
namespace FitnessClub.Mvvm;

// Паттерн Command
public class RelayCommand : ICommand
{
    private readonly Action<object?> _exec;
    private readonly Func<object?, bool>? _can;
    public RelayCommand(Action<object?> exec, Func<object?, bool>? can = null) { _exec = exec; _can = can; }

    public bool CanExecute(object? p) => _can?.Invoke(p) ?? true;
    public void Execute(object? p) => _exec(p);

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}

// Типизированная команда для CommandParameter (например, отмена записи на занятие)
public class RelayCommand<T> : ICommand
{
    private readonly Action<T> _exec;
    private readonly Predicate<T>? _can;
    public RelayCommand(Action<T> exec, Predicate<T>? can = null) { _exec = exec; _can = can; }

    public bool CanExecute(object? p) => p is T value && (_can?.Invoke(value) ?? true);
    public void Execute(object? p) { if (p is T value) _exec(value); }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}
