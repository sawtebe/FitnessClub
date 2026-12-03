using System.Globalization;
using System.Windows.Input;
using FitnessClub.Mvvm;
using FitnessClub.Patterns;

namespace FitnessClub.ViewModels;

public class MainViewModel : ObservableObject
{
    public NavigationService Nav => NavigationService.Instance;

    public string TodayText => DateTime.Today.ToString("dddd, d MMMM yyyy", new CultureInfo("ru-RU"));

    public ICommand ShowDashboard { get; }
    public ICommand ShowClients { get; }
    public ICommand ShowTrainers { get; }
    public ICommand ShowWorkouts { get; }

    public MainViewModel()
    {
        ShowDashboard = new RelayCommand(_ => Nav.NavigateTo(new DashboardViewModel()));
        ShowClients = new RelayCommand(_ => Nav.NavigateTo(new ClientsViewModel()));
        ShowTrainers = new RelayCommand(_ => Nav.NavigateTo(new TrainersViewModel()));
        ShowWorkouts = new RelayCommand(_ => Nav.NavigateTo(new WorkoutsViewModel()));

        Nav.NavigateTo(new DashboardViewModel());
    }
}
