using TransportCompany.Domain.Data;
using TransportCompany.Domain.Entities;

namespace TransportCompany.Infrastructure.InMemory;

/// <summary>
/// Хранит общие коллекции сущностей для in-memory репозиториев
/// </summary>
internal static class InMemoryDataStore
{
    public static List<Client> Clients { get; } = TransportData.Clients.ToList();

    public static List<Driver> Drivers { get; } = TransportData.Drivers.ToList();

    public static List<VehicleModel> VehicleModels { get; } = TransportData.VehicleModels.ToList();

    public static List<Vehicle> Vehicles { get; } = TransportData.Vehicles.ToList();

    public static List<Trip> Trips { get; } = TransportData.Trips.ToList();
}