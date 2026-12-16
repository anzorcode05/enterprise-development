using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace TransportCompany.Infrastructure.Nats;

/// <summary>
/// Предоставляет методы регистрации NATS-инфраструктуры.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует NATS-клиент и фоновый обработчик входящих рейсов.
    /// </summary>
    public static IHostApplicationBuilder AddNatsInfrastructure(
        this IHostApplicationBuilder builder)
    {
        builder.AddNatsClient(
            "nats",
            options => options with
            {
                RetryOnInitialConnect = true
            });

        builder.Services.AddHostedService<TripConsumer>();

        return builder;
    }
}