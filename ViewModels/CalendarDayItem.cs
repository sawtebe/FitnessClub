namespace FitnessClub.ViewModels;

// Ячейка месячного календаря на экране расписания
public sealed class CalendarDayItem
{
    public DateTime Date { get; init; }
    public int WorkoutCount { get; init; }
    public bool IsCurrentMonth { get; init; }
    public bool IsToday { get; init; }
    public bool IsSelected { get; init; }

    public string DayNumber => Date.Day.ToString();
    public bool HasWorkouts => WorkoutCount > 0;
    public string CountText => WorkoutCount.ToString();
    public string TooltipText => HasWorkouts
        ? $"{Date:dd.MM.yyyy} — занятий: {WorkoutCount}"
        : $"{Date:dd.MM.yyyy} — занятий нет";
}
