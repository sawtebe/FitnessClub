using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Mvvm;
using FitnessClub.Patterns;

namespace FitnessClub.ViewModels;

public class WorkoutsViewModel : PageViewModel, INavigationAware
{
    private static readonly CultureInfo Ru = new("ru-RU");

    public ObservableCollection<Workout> AllWorkouts { get; } = new();
    public ObservableCollection<CalendarDayItem> CalendarDays { get; } = new();
    public ObservableCollection<Workout> DayWorkouts { get; } = new();
    public ObservableCollection<Trainer> Trainers { get; } = new();
    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<ParticipantItem> Participants { get; } = new();

    private DateTime _calendarMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    public string MonthTitle => Capitalize(_calendarMonth.ToString("MMMM yyyy", Ru));

    private DateTime? _selectedDay;
    public DateTime? SelectedDay
    {
        get => _selectedDay;
        private set
        {
            var normalized = value?.Date;
            if (_selectedDay == normalized) return;
            _selectedDay = normalized;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedDayTitle));
            OnPropertyChanged(nameof(SelectedDayCaption));
            OnPropertyChanged(nameof(IsDayEmpty));
        }
    }

    public string SelectedDayTitle => SelectedDay is DateTime day
        ? Capitalize(day.ToString("dddd, d MMMM", Ru))
        : "Выберите дату";

    public string SelectedDayCaption => SelectedDay is DateTime && DayWorkouts.Count > 0
        ? $"{DayWorkouts.Count} {WorkoutsWord(DayWorkouts.Count)}"
        : "В календаре подсвечены дни с занятиями";

    public bool IsDayEmpty => SelectedDay == null || DayWorkouts.Count == 0;

    private Workout? _selected;
    public Workout? Selected
    {
        get => _selected;
        set
        {
            if (ReferenceEquals(_selected, value)) return;
            _selected = value;
            if (value != null)
            {
                IsNewWorkout = false;
                IsEditing = true;
                EditTitle = value.Title;
                EditTrainer = Trainers.FirstOrDefault(t => t.Id == value.TrainerId);
                EditDate = value.StartTime.Date;
                EditTime = value.StartTime.ToString("HH:mm");
                EditCapacity = value.Capacity.ToString();
                LoadParticipants(value);
            }
            OnPropertyChanged(nameof(HasSelectedWorkout));
            OnPropertyChanged(nameof(ShowParticipants));
            OnPropertyChanged(nameof(CanBook));
            OnPropertyChanged(nameof(BookingHint));
            OnPropertyChanged(nameof(EditorTitle));
            OnPropertyChanged(nameof(Selected));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private Client? _selectedClient;
    public Client? SelectedClient
    {
        get => _selectedClient;
        set => Set(ref _selectedClient, value);
    }

    private Trainer? _editTrainer;
    public Trainer? EditTrainer
    {
        get => _editTrainer;
        set => Set(ref _editTrainer, value);
    }

    private string _editTitle = "";
    public string EditTitle
    {
        get => _editTitle;
        set => Set(ref _editTitle, value);
    }

    private DateTime? _editDate = DateTime.Today;
    public DateTime? EditDate
    {
        get => _editDate;
        set => Set(ref _editDate, value);
    }

    private string _editTime = "18:00";
    public string EditTime
    {
        get => _editTime;
        set => Set(ref _editTime, value);
    }

    private string _editCapacity = "10";
    public string EditCapacity
    {
        get => _editCapacity;
        set => Set(ref _editCapacity, value);
    }

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set => Set(ref _isEditing, value);
    }

    private bool _isNewWorkout;
    public bool IsNewWorkout
    {
        get => _isNewWorkout;
        set
        {
            if (!Set(ref _isNewWorkout, value)) return;
            OnPropertyChanged(nameof(EditorTitle));
            OnPropertyChanged(nameof(ShowParticipants));
        }
    }

    public bool HasSelectedWorkout => Selected != null;
    public bool ShowParticipants => Selected != null && !IsNewWorkout;
    public bool HasParticipants => Participants.Count > 0;
    public string EditorTitle => IsNewWorkout ? "Новое занятие" : "Редактирование занятия";

    public bool CanBook => Selected != null && !Selected.IsPast && !Selected.IsFull;

    public string BookingHint => Selected == null
        ? ""
        : Selected.IsPast
            ? "Занятие завершено — запись закрыта"
            : Selected.IsFull
                ? "Свободных мест нет"
                : "У клиента должен быть абонемент, действующий на дату занятия";

    public ICommand RefreshCommand { get; }
    public ICommand NewWorkoutCommand { get; }
    public ICommand SaveWorkoutCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand DeleteWorkoutCommand { get; }
    public ICommand BookClientCommand { get; }
    public ICommand CancelBookingCommand { get; }
    public ICommand PreviousMonthCommand { get; }
    public ICommand NextMonthCommand { get; }
    public ICommand TodayCommand { get; }
    public ICommand SelectDayCommand { get; }

    public WorkoutsViewModel()
    {
        RefreshCommand = new RelayCommand(_ =>
        {
            Load();
            SetStatus("Расписание обновлено");
        });
        NewWorkoutCommand = new RelayCommand(_ => StartNewWorkout());
        SaveWorkoutCommand = new RelayCommand(_ => SaveWorkout());
        CancelEditCommand = new RelayCommand(_ => CancelEdit());
        DeleteWorkoutCommand = new RelayCommand(_ => DeleteWorkout(), _ => Selected != null);
        BookClientCommand = new RelayCommand(_ => BookClient(), _ => CanBook);
        CancelBookingCommand = new RelayCommand<ParticipantItem>(CancelBooking);
        PreviousMonthCommand = new RelayCommand(_ => ChangeMonth(-1));
        NextMonthCommand = new RelayCommand(_ => ChangeMonth(1));
        TodayCommand = new RelayCommand(_ => ShowCurrentMonth());
        SelectDayCommand = new RelayCommand<CalendarDayItem>(SelectDay);
    }

    public void OnNavigatedTo() => Load();

    private void Load(int? selectId = null, bool keepSelection = true)
    {
        TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var workouts = uow.Workouts.GetAll(w => w.Trainer!, w => w.Bookings).ToList();
            var trainers = uow.Trainers.GetAll().OrderBy(t => t.FullName).ToList();
            var clients = uow.Clients.GetAll(c => c.Memberships).OrderBy(c => c.FullName).ToList();

            var keepWorkoutId = selectId ?? (keepSelection ? Selected?.Id : null);
            var keepTrainerId = EditTrainer?.Id;
            var keepClientId = SelectedClient?.Id;

            AllWorkouts.Clear();
            foreach (var w in workouts.OrderBy(w => w.StartTime)) AllWorkouts.Add(w);

            Trainers.Clear();
            foreach (var t in trainers) Trainers.Add(t);

            Clients.Clear();
            foreach (var c in clients) Clients.Add(c);

            if (keepTrainerId is int trainerId)
                EditTrainer = Trainers.FirstOrDefault(t => t.Id == trainerId) ?? Trainers.FirstOrDefault();
            if (keepClientId is int clientId)
                SelectedClient = Clients.FirstOrDefault(c => c.Id == clientId);

            Workout? keepWorkout = null;
            if (keepWorkoutId is int workoutId)
            {
                keepWorkout = AllWorkouts.FirstOrDefault(w => w.Id == workoutId);
                if (keepWorkout != null)
                {
                    _calendarMonth = new DateTime(keepWorkout.StartTime.Year, keepWorkout.StartTime.Month, 1);
                    SelectedDay = keepWorkout.StartTime.Date;
                }
            }

            EnsureDaySelection();
            OnPropertyChanged(nameof(MonthTitle));
            BuildCalendar();
            LoadDayWorkouts();

            if (keepWorkout != null) Selected = keepWorkout;
            else if (!IsNewWorkout && Selected != null) Selected = null;
        }, "Не удалось загрузить расписание");
    }

    private void EnsureDaySelection()
    {
        if (SelectedDay is DateTime selected &&
            selected.Year == _calendarMonth.Year &&
            selected.Month == _calendarMonth.Month &&
            HasWorkoutsOn(selected))
            return;

        var today = DateTime.Today;
        if (today.Year == _calendarMonth.Year &&
            today.Month == _calendarMonth.Month &&
            HasWorkoutsOn(today))
        {
            SelectedDay = today;
            return;
        }

        SelectedDay = AllWorkouts
            .Where(w => w.StartTime.Year == _calendarMonth.Year && w.StartTime.Month == _calendarMonth.Month)
            .Select(w => w.StartTime.Date)
            .OrderBy(d => d)
            .Cast<DateTime?>()
            .FirstOrDefault();
    }

    private bool HasWorkoutsOn(DateTime day) =>
        AllWorkouts.Any(w => w.StartTime.Date == day);

    private void BuildCalendar()
    {
        CalendarDays.Clear();

        var first = new DateTime(_calendarMonth.Year, _calendarMonth.Month, 1);
        var offset = ((int)first.DayOfWeek + 6) % 7; // неделя начинается с понедельника
        var start = first.AddDays(-offset);
        var today = DateTime.Today;
        var daysInMonth = DateTime.DaysInMonth(_calendarMonth.Year, _calendarMonth.Month);
        var weeks = (offset + daysInMonth + 6) / 7;

        for (var i = 0; i < weeks * 7; i++)
        {
            var date = start.AddDays(i);
            var isCurrentMonth = date.Year == _calendarMonth.Year && date.Month == _calendarMonth.Month;

            CalendarDays.Add(new CalendarDayItem
            {
                Date = date,
                WorkoutCount = isCurrentMonth
                    ? AllWorkouts.Count(w => w.StartTime.Date == date)
                    : 0,
                IsCurrentMonth = isCurrentMonth,
                IsToday = date == today,
                IsSelected = isCurrentMonth && SelectedDay == date
            });
        }
    }

    private void LoadDayWorkouts()
    {
        DayWorkouts.Clear();
        if (SelectedDay is DateTime day)
        {
            foreach (var workout in AllWorkouts
                         .Where(w => w.StartTime.Date == day)
                         .OrderBy(w => w.StartTime))
                DayWorkouts.Add(workout);
        }

        OnPropertyChanged(nameof(IsDayEmpty));
        OnPropertyChanged(nameof(SelectedDayCaption));
    }

    private void SelectDay(CalendarDayItem day)
    {
        if (!day.IsCurrentMonth || !day.HasWorkouts) return;

        if (Selected != null && Selected.StartTime.Date != day.Date)
            CloseSelection();

        SelectedDay = day.Date;
        BuildCalendar();
        LoadDayWorkouts();
        ClearStatus();
    }

    private void ChangeMonth(int offset)
    {
        _calendarMonth = _calendarMonth.AddMonths(offset);
        CloseSelection();
        SelectedDay = null;
        OnPropertyChanged(nameof(MonthTitle));
        EnsureDaySelection();
        BuildCalendar();
        LoadDayWorkouts();
        ClearStatus();
    }

    private void ShowCurrentMonth()
    {
        _calendarMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        CloseSelection();
        SelectedDay = null;
        OnPropertyChanged(nameof(MonthTitle));
        EnsureDaySelection();
        BuildCalendar();
        LoadDayWorkouts();
        ClearStatus();
    }

    private void CloseSelection()
    {
        Selected = null;
        IsEditing = false;
        IsNewWorkout = false;
        Participants.Clear();
        OnPropertyChanged(nameof(HasParticipants));
    }

    private void LoadParticipants(Workout workout)
    {
        Participants.Clear();
        var lookup = Clients.ToDictionary(c => c.Id);
        foreach (var booking in workout.Bookings.OrderBy(b => b.Id))
        {
            if (!lookup.TryGetValue(booking.ClientId, out var client)) continue;
            Participants.Add(new ParticipantItem
            {
                BookingId = booking.Id,
                ClientId = client.Id,
                FullName = client.FullName,
                Phone = client.Phone,
                Initials = client.Initials
            });
        }
        OnPropertyChanged(nameof(HasParticipants));
    }

    private void StartNewWorkout()
    {
        IsNewWorkout = true;
        IsEditing = true;
        Selected = null;
        EditTitle = "";
        EditTrainer = Trainers.FirstOrDefault();
        EditDate = SelectedDay ?? DateTime.Today;
        EditTime = "18:00";
        EditCapacity = "10";
        SelectedClient = null;
        Participants.Clear();
        OnPropertyChanged(nameof(HasParticipants));
        ClearStatus();
    }

    private void SaveWorkout()
    {
        if (string.IsNullOrWhiteSpace(EditTitle))
        {
            SetStatus("Укажите название занятия", true);
            return;
        }
        if (EditTrainer == null)
        {
            SetStatus("Выберите тренера", true);
            return;
        }
        if (EditDate == null)
        {
            SetStatus("Укажите дату занятия", true);
            return;
        }
        if (!TimeSpan.TryParse(EditTime.Trim(), out var time) || time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
        {
            SetStatus("Время должно быть в формате ЧЧ:ММ", true);
            return;
        }
        if (!int.TryParse(EditCapacity.Trim(), out var capacity) || capacity < 1 || capacity > 200)
        {
            SetStatus("Количество мест должно быть от 1 до 200", true);
            return;
        }
        if (!IsNewWorkout && Selected != null && capacity < Selected.BookedCount)
        {
            SetStatus($"Нельзя уменьшить число мест ниже числа записанных ({Selected.BookedCount})", true);
            return;
        }

        var start = EditDate.Value.Date + time;
        var trainerId = EditTrainer.Id;
        var id = 0;

        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            if (IsNewWorkout)
            {
                var workout = new Workout
                {
                    Title = EditTitle.Trim(),
                    TrainerId = trainerId,
                    StartTime = start,
                    Capacity = capacity
                };
                uow.Workouts.Add(workout);
                uow.Save();
                id = workout.Id;
            }
            else
            {
                if (Selected == null)
                    throw new InvalidOperationException("Занятие не выбрано");
                var workout = uow.Workouts.GetAll().First(x => x.Id == Selected.Id);
                workout.Title = EditTitle.Trim();
                workout.TrainerId = trainerId;
                workout.StartTime = start;
                workout.Capacity = capacity;
                uow.Save();
                id = workout.Id;
            }
        }, "Не удалось сохранить занятие");

        if (!ok) return;
        IsNewWorkout = false;
        IsEditing = true;
        Load(id);
        SetStatus("Занятие сохранено");
    }

    private void CancelEdit()
    {
        IsEditing = false;
        IsNewWorkout = false;
        Selected = null;
        EditTitle = "";
        EditTrainer = null;
        EditDate = SelectedDay ?? DateTime.Today;
        EditTime = "18:00";
        EditCapacity = "10";
        Participants.Clear();
        OnPropertyChanged(nameof(HasParticipants));
        ClearStatus();
    }

    private void DeleteWorkout()
    {
        if (Selected == null) return;
        var title = Selected.Title;
        var date = Selected.StartTime.ToString("dd.MM.yyyy HH:mm");
        if (MessageBox.Show($"Удалить занятие «{title}» ({date})?\nВсе записи клиентов будут удалены.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var workout = uow.Workouts.GetAll().First(x => x.Id == Selected.Id);
            uow.Workouts.Remove(workout);
            uow.Save();
        }, "Не удалось удалить занятие");

        if (!ok) return;
        IsEditing = false;
        IsNewWorkout = false;
        Selected = null;
        Participants.Clear();
        OnPropertyChanged(nameof(HasParticipants));
        Load(keepSelection: false);
        SetStatus("Занятие удалено");
    }

    private void BookClient()
    {
        if (Selected == null)
        {
            SetStatus("Выберите занятие", true);
            return;
        }
        if (SelectedClient == null)
        {
            SetStatus("Выберите клиента для записи", true);
            return;
        }
        if (Selected.IsPast)
        {
            SetStatus("Нельзя записать клиента на завершённое занятие", true);
            return;
        }
        if (Selected.IsFull)
        {
            SetStatus("На занятии нет свободных мест", true);
            return;
        }
        if (Selected.Bookings.Any(b => b.ClientId == SelectedClient.Id))
        {
            SetStatus("Клиент уже записан на это занятие", true);
            return;
        }

        var workoutDay = Selected.StartTime.Date;
        var hasMembership = SelectedClient.Memberships.Any(m =>
            m.StartDate.Date <= workoutDay && m.EndDate.Date >= workoutDay);
        if (!hasMembership)
        {
            SetStatus("У клиента нет действующего абонемента на дату занятия", true);
            return;
        }

        var workoutId = Selected.Id;
        var clientId = SelectedClient.Id;
        var clientName = SelectedClient.FullName;
        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            uow.Bookings.Add(new Booking { ClientId = clientId, WorkoutId = workoutId });
            uow.Save();
        }, "Не удалось записать клиента");

        if (!ok) return;
        Load(workoutId);
        SetStatus($"Клиент «{clientName}» записан");
    }

    private void CancelBooking(ParticipantItem participant)
    {
        if (Selected == null) return;
        var workoutId = Selected.Id;
        var name = participant.FullName;
        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var booking = uow.Bookings.GetAll().First(b => b.Id == participant.BookingId);
            uow.Bookings.Remove(booking);
            uow.Save();
        }, "Не удалось отменить запись");

        if (!ok) return;
        Load(workoutId);
        SetStatus($"Запись клиента «{name}» отменена");
    }

    private static string Capitalize(string text) =>
        string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0], Ru) + text[1..];

    private static string WorkoutsWord(int count)
    {
        var mod10 = count % 10;
        var mod100 = count % 100;
        if (mod10 == 1 && mod100 != 11) return "занятие";
        if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) return "занятия";
        return "занятий";
    }
}
