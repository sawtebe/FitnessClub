using FitnessClub.Mvvm;
namespace FitnessClub.Patterns;

// Паттерн Singleton: единственный сервис навигации между ViewModel
public sealed class NavigationService : ObservableObject
{
    private static readonly Lazy<NavigationService> _inst = new(() => new NavigationService());
    public static NavigationService Instance => _inst.Value;
    private NavigationService() { }

    private ObservableObject? _current;
    public ObservableObject? Current
    {
        get => _current;
        private set => Set(ref _current, value);
    }

    public void NavigateTo(ObservableObject vm)
    {
        Current = vm;
        (vm as INavigationAware)?.OnNavigatedTo();
    }

    public void NavigateTo<T>() where T : ObservableObject, new() => NavigateTo(new T());
}
