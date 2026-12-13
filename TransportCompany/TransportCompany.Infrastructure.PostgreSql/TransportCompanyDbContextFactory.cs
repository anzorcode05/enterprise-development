using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TransportCompany.Infrastructure.PostgreSql;

/// <summary>
/// Создаёт контекст базы данных для инструментов Entity Framework Core
/// </summary>
public sealed class TransportCompanyDbContextFactory
    : IDesignTimeDbContextFactory<TransportCompanyDbContext>
{
    /// <inheritdoc/>
    public TransportCompanyDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__TransportCompanyDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Для запуска инструментов EF Core задайте переменную окружения " +
                "ConnectionStrings__TransportCompanyDb");
        }

        var optionsBuilder = new DbContextOptionsBuilder<TransportCompanyDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new TransportCompanyDbContext(optionsBuilder.Options);
    }
}