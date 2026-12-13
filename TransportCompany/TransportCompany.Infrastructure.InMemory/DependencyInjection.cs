using Microsoft.Extensions.DependencyInjection;
using TransportCompany.Domain.Repositories;

namespace TransportCompany.Infrastructure.InMemory;

/// <summary>
/// Предоставляет методы расширения для регистрации хранилища в памяти
/// </summary>
public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Регистрирует репозитории транспортной компании
        /// </summary>
        public IServiceCollection AddInMemoryStorage()
        {
            services.AddSingleton<IClientRepository, InMemoryClientRepository>();
            services.AddSingleton<IDriverRepository, InMemoryDriverRepository>();
            services.AddSingleton<ITripRepository, InMemoryTripRepository>();
            services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
            services.AddSingleton<IVehicleModelRepository, InMemoryVehicleModelRepository>();

            return services;
        }
    }
}