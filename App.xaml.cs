using System.Windows;
using FitnessClub.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Автомиграция: БД создаётся/обновляется до последней миграции при каждом запуске
        using (var db = new AppDbContext())
            db.Database.Migrate();
        base.OnStartup(e);
    }
}
