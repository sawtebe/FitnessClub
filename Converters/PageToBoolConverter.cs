using System.Globalization;
using System.Windows.Data;

namespace FitnessClub.Converters;

// Подсветка активного пункта меню: сравнивает текущую ViewModel с именем из ConverterParameter
public class PageToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value != null && parameter is string name && value.GetType().Name == name;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
