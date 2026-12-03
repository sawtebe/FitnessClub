using System.Windows.Media;

namespace FitnessClub.ViewModels;

public sealed class StatCard
{
    public string Title { get; init; } = "";
    public string Value { get; init; } = "";
    public string Caption { get; init; } = "";
    public string Glyph { get; init; } = "";
    public Brush Accent { get; init; } = Brushes.Gray;
    public Brush AccentLight { get; init; } = Brushes.WhiteSmoke;
}

public sealed class DayLoadItem
{
    public string DayName { get; init; } = "";
    public string DateText { get; init; } = "";
    public int Count { get; init; }
    public double BarHeight { get; init; }
}
