using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FitnessClub.Data;

// Фабрика нужна только инструментам EF Core (dotnet ef migrations add / database update),
// чтобы не запускать WPF-приложение ради получения DbContext.
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={AppDbContext.DatabasePath}")
            .Options;

        return new AppDbContext(options);
    }
}
