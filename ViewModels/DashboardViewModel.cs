using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media;
using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Mvvm;
using FitnessClub.Patterns;

namespace FitnessClub.ViewModels;

public class DashboardViewModel : PageViewModel, INavigationAware
{
    private static readonly CultureInfo Ru = new("ru-RU");
    private static readonly string[] DayNames = { "Вс", "Пн", "Вт", "Ср", "Чт", "Пт", "Сб" };

    public ObservableCollection<StatCard> Stats { get; } = new();
    public ObservableCollection<Workout> UpcomingWorkouts { get; } = new();
    public ObservableCollection<Membership> ExpiringMemberships { get; } = new();
    public ObservableCollection<DayLoadItem> WeekLoad { get; } = new();

    public bool HasUpcoming => UpcomingWorkouts.Count > 0;
    public bool HasExpiring => ExpiringMemberships.Count > 0;

    public ICommand RefreshCommand { get; }
    public ICommand OpenClientsCommand { get; }
    public ICommand OpenScheduleCommand { get; }

    public DashboardViewModel()
    {
        RefreshCommand = new RelayCommand(_ => Load(true));
        OpenClientsCommand = new RelayCommand(_ => NavigationService.Instance.NavigateTo(new ClientsViewModel()));
        OpenScheduleCommand = new RelayCommand(_ => NavigationService.Instance.NavigateTo(new WorkoutsViewModel()));
    }

    public void OnNavigatedTo() => Load();

    private void Load(bool notify = false)
    {
        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var clients = uow.Clients.GetAll();
            var memberships = uow.Memberships.GetAll(m => m.Client!, m => m.MembershipType!);
            var workouts = uow.Workouts.GetAll(w => w.Trainer!, w => w.Bookings);

            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var activeMemberships = memberships.Where(m => m.IsActive).ToList();
            var todayWorkouts = workouts.Where(w => w.StartTime.Date == today).ToList();
            var newClients = clients.Count(c => c.RegisteredAt >= monthStart);
            var monthRevenue = memberships
                .Where(m => m.StartDate >= monthStart && m.StartDate < monthStart.AddMonths(1))
                .Sum(m => m.PricePaid);

            Stats.Clear();
            Stats.Add(new StatCard
            {
                Title = "Клиенты",
                Value = clients.Count.ToString("N0", Ru),
                Caption = newClients > 0 ? $"+{newClients} за месяц" : "без новых за месяц",
                Glyph = "\uE716",
                Accent = BrushOf("#2E7D5B"),
                AccentLight = BrushOf("#E8F5EF")
            });
            Stats.Add(new StatCard
            {
                Title = "Активные абонементы",
                Value = activeMemberships.Count.ToString("N0", Ru),
                Caption = $"из {memberships.Count} проданных",
                Glyph = "\uE8C7",
                Accent = BrushOf("#2563EB"),
                AccentLight = BrushOf("#DBEAFE")
            });
            Stats.Add(new StatCard
            {
                Title = "Занятия сегодня",
                Value = todayWorkouts.Count.ToString("N0", Ru),
                Caption = $"{todayWorkouts.Sum(w => w.BookedCount)} записей",
                Glyph = "\uE787",
                Accent = BrushOf("#B45309"),
                AccentLight = BrushOf("#FEF3C7")
            });
            Stats.Add(new StatCard
            {
                Title = "Выручка за месяц",
                Value = $"{monthRevenue:N0} ₽",
                Caption = today.ToString("MMMM yyyy", Ru),
                Glyph = "\uE9D2",
                Accent = BrushOf("#7C3AED"),
                AccentLight = BrushOf("#EDE9FE")
            });

            UpcomingWorkouts.Clear();
            foreach (var w in workouts.Where(w => w.StartTime >= DateTime.Now)
                                      .OrderBy(w => w.StartTime).Take(5))
                UpcomingWorkouts.Add(w);

            ExpiringMemberships.Clear();
            foreach (var m in memberships.Where(m => m.IsActive && m.EndDate.Date <= today.AddDays(7))
                                         .OrderBy(m => m.EndDate).Take(5))
                ExpiringMemberships.Add(m);

            WeekLoad.Clear();
            var loads = new List<(DateTime Date, int Count)>();
            for (var i = 0; i < 7; i++)
            {
                var date = today.AddDays(i);
                loads.Add((date, workouts.Where(w => w.StartTime.Date == date).Sum(w => w.BookedCount)));
            }
            var max = Math.Max(1, loads.Max(l => l.Count));
            foreach (var (date, count) in loads)
            {
                WeekLoad.Add(new DayLoadItem
                {
                    DayName = DayNames[(int)date.DayOfWeek],
                    DateText = date.ToString("dd.MM"),
                    Count = count,
                    BarHeight = count == 0 ? 4 : 12 + 70.0 * count / max
                });
            }

            OnPropertyChanged(nameof(HasUpcoming));
            OnPropertyChanged(nameof(HasExpiring));
        }, "Не удалось загрузить сводку");

        if (ok && notify) SetStatus("Сводка обновлена");
    }

    private static Brush BrushOf(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}
