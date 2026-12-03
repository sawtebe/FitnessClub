using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using FitnessClub.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        ConfigureCulture();

        // Автомиграция: при каждом запуске БД создаётся/обновляется до последней миграции
        try
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
            if (!db.Clients.Any())
                DemoDataSeeder.Seed(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось подготовить базу данных:\n{ex.Message}",
                "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
            StartupUri = null; // не открывать главное окно, если БД недоступна
            Shutdown(1);
            return;
        }

        base.OnStartup(e);
    }

    private static void ConfigureCulture()
    {
        var culture = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.IetfLanguageTag)));
    }
}
