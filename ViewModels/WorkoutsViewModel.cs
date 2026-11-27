using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Mvvm;
namespace FitnessClub.ViewModels;

public class WorkoutsViewModel : ObservableObject
{
    public ObservableCollection<Workout> Workouts { get; } = new();
    public ObservableCollection<Trainer> Trainers { get; } = new();
    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<string> Participants { get; } = new();

    private Workout? _selected;
    public Workout? Selected
    {
        get => _selected;
        set { if (Set(ref _selected, value)) LoadParticipants(); }
    }
    private Client? _client;
    public Client? SelectedClient { get => _client; set => Set(ref _client, value); }
    private Trainer? _trainer;
    public Trainer? SelectedTrainer { get => _trainer; set => Set(ref _trainer, value); }

    private string _title = "";
    public string NewTitle { get => _title; set => Set(ref _title, value); }
    private DateTime _date = DateTime.Today;
    public DateTime NewDate { get => _date; set => Set(ref _date, value); }
    private string _time = "18:00";
    public string NewTime { get => _time; set => Set(ref _time, value); }
    private int _cap = 10;
    public int NewCapacity { get => _cap; set => Set(ref _cap, value); }

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand BookCommand { get; }

    public WorkoutsViewModel()
    {
        AddCommand = new RelayCommand(_ => Add(),
            _ => !string.IsNullOrWhiteSpace(NewTitle) && SelectedTrainer != null && NewCapacity > 0);
        DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
        BookCommand = new RelayCommand(_ => Book(), _ => Selected != null && SelectedClient != null);
        Load();
    }

    private void Load()
    {
        using var uow = new UnitOfWork();
        Workouts.Clear(); Trainers.Clear(); Clients.Clear();
        foreach (var t in uow.Trainers.GetAll()) Trainers.Add(t);
        foreach (var c in uow.Clients.GetAll()) Clients.Add(c);
        foreach (var w in uow.Workouts.GetAll(w => w.Bookings).OrderBy(w => w.StartTime))
        {
            w.Trainer = Trainers.FirstOrDefault(t => t.Id == w.TrainerId);
            Workouts.Add(w);
        }
    }

    private void LoadParticipants()
    {
        Participants.Clear();
        if (Selected == null) return;
        foreach (var b in Selected.Bookings)
            Participants.Add(Clients.FirstOrDefault(c => c.Id == b.ClientId)?.FullName ?? "?");
    }

    private void Add()
    {
        if (!TimeSpan.TryParse(NewTime, out var ts)) { MessageBox.Show("Время в формате ЧЧ:ММ"); return; }
        using var uow = new UnitOfWork();
        uow.Workouts.Add(new Workout
        {
            Title = NewTitle.Trim(), TrainerId = SelectedTrainer!.Id,
            StartTime = NewDate.Date + ts, Capacity = NewCapacity
        });
        uow.Save(); NewTitle = ""; Load();
    }

    private void Delete()
    {
        using var uow = new UnitOfWork();
        var w = uow.Workouts.GetAll().First(x => x.Id == Selected!.Id);
        uow.Workouts.Remove(w);
        uow.Save(); Load();
    }

    private void Book()
    {
        using var uow = new UnitOfWork();
        var clientId = SelectedClient!.Id;
        var workoutId = Selected!.Id;
        var w = uow.Workouts.GetAll(x => x.Bookings).First(x => x.Id == workoutId);
        if (w.Bookings.Count >= w.Capacity) { MessageBox.Show("Мест нет"); return; }
        if (w.Bookings.Any(b => b.ClientId == clientId)) { MessageBox.Show("Клиент уже записан"); return; }
        var hasActive = uow.Memberships.GetAll()
            .Any(m => m.ClientId == clientId && m.StartDate <= w.StartTime.Date && m.EndDate >= w.StartTime.Date);
        if (!hasActive) { MessageBox.Show("У клиента нет действующего абонемента на эту дату"); return; }
        uow.Bookings.Add(new Booking { ClientId = clientId, WorkoutId = workoutId });
        uow.Save();
        Load();
    }
}
