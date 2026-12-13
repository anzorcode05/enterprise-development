using TransportCompany.Domain.Entities;
using TransportCompany.Domain.ReadModels;
using TransportCompany.Domain.Repositories;

namespace TransportCompany.Infrastructure.InMemory;

/// <summary>
/// Репозиторий клиентов для хранения в памяти
/// </summary>
public sealed class InMemoryClientRepository
    : InMemoryRepository<Client>, IClientRepository
{
    /// <summary>
    /// Создаёт репозиторий клиентов с начальными данными
    /// </summary>
    public InMemoryClientRepository()
        : base(InMemoryDataStore.Clients, client => client.Id, (client, id) => client.Id = id)
    {
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<Client>> GetByVehicleModelAsync(
        int vehicleModelId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var clients = InMemoryDataStore.Trips
            .Where(trip => trip.Vehicle.VehicleModel.Id == vehicleModelId)
            .Select(trip => trip.Client)
            .DistinctBy(client => client.Id)
            .OrderBy(client => client.Name)
            .ToList();

        return Task.FromResult<IReadOnlyList<Client>>(clients);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ClientCostSummary>> GetTopByTotalCostAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var summaries = InMemoryDataStore.Trips
            .GroupBy(trip => trip.Client)
            .Select(group => new ClientCostSummary(
                group.Key.Id,
                group.Key.Name,
                group.Sum(trip => trip.Cost)))
            .OrderByDescending(summary => summary.TotalCost)
            .ThenBy(summary => summary.ClientName)
            .Take(count)
            .ToList();

        return Task.FromResult<IReadOnlyList<ClientCostSummary>>(summaries);
    }

    /// <inheritdoc/>
    public Task<bool> HasTripsAsync(
        int clientId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            InMemoryDataStore.Trips.Any(trip => trip.Client.Id == clientId));
    }
}

/// <summary>
/// Репозиторий водителей для хранения в памяти
/// </summary>
public sealed class InMemoryDriverRepository
    : InMemoryRepository<Driver>, IDriverRepository
{
    /// <summary>
    /// Создаёт репозиторий водителей с начальными данными
    /// </summary>
    public InMemoryDriverRepository()
        : base(InMemoryDataStore.Drivers, driver => driver.Id, (driver, id) => driver.Id = id)
    {
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<DriverTripCountSummary>> GetTopByTripCountAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var summaries = InMemoryDataStore.Trips
            .GroupBy(trip => trip.Driver)
            .Select(group => new DriverTripCountSummary(
                group.Key.Id,
                group.Key.FullName,
                group.Count()))
            .OrderByDescending(summary => summary.TripCount)
            .ThenBy(summary => summary.DriverId)
            .Take(count)
            .ToList();

        return Task.FromResult<IReadOnlyList<DriverTripCountSummary>>(summaries);
    }

    /// <inheritdoc/>
    public Task<bool> HasTripsAsync(
        int driverId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            InMemoryDataStore.Trips.Any(trip => trip.Driver.Id == driverId));
    }
}

/// <summary>
/// Репозиторий рейсов для хранения в памяти
/// </summary>
public sealed class InMemoryTripRepository
    : InMemoryRepository<Trip>, ITripRepository
{
    /// <summary>
    /// Создаёт репозиторий рейсов с начальными данными
    /// </summary>
    public InMemoryTripRepository()
        : base(InMemoryDataStore.Trips, trip => trip.Id, (trip, id) => trip.Id = id)
    {
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<Trip>> GetByClientIdAsync(
        int clientId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Trip> trips = InMemoryDataStore.Trips
            .Where(trip => trip.Client.Id == clientId)
            .ToList();

        return Task.FromResult(trips);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<Trip>> GetByDriverIdAsync(
        int driverId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Trip> trips = InMemoryDataStore.Trips
            .Where(trip => trip.Driver.Id == driverId)
            .ToList();

        return Task.FromResult(trips);
    }
}

/// <summary>
/// Репозиторий транспортных средств для хранения в памяти
/// </summary>
public sealed class InMemoryVehicleRepository
    : InMemoryRepository<Vehicle>, IVehicleRepository
{
    /// <summary>
    /// Создаёт репозиторий транспортных средств с начальными данными
    /// </summary>
    public InMemoryVehicleRepository()
        : base(InMemoryDataStore.Vehicles, vehicle => vehicle.Id, (vehicle, id) => vehicle.Id = id)
    {
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<Vehicle>> GetVehiclesOnTripsAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var vehicleIds = InMemoryDataStore.Trips
            .Select(trip => trip.Vehicle.Id)
            .ToHashSet();

        IReadOnlyList<Vehicle> vehicles = InMemoryDataStore.Vehicles
            .Where(vehicle => vehicleIds.Contains(vehicle.Id))
            .OrderBy(vehicle => vehicle.Id)
            .ToList();

        return Task.FromResult(vehicles);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<VehicleTripCountSummary>> GetTripCountsAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var summaries = InMemoryDataStore.Vehicles
            .OrderBy(vehicle => vehicle.Id)
            .Select(vehicle => new VehicleTripCountSummary(
                vehicle.Id,
                vehicle.LicensePlate,
                InMemoryDataStore.Trips.Count(trip => trip.Vehicle.Id == vehicle.Id)))
            .ToList();

        return Task.FromResult<IReadOnlyList<VehicleTripCountSummary>>(summaries);
    }

    /// <inheritdoc/>
    public Task<bool> HasTripsAsync(
        int vehicleId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            InMemoryDataStore.Trips.Any(trip => trip.Vehicle.Id == vehicleId));
    }
}

/// <summary>
/// Репозиторий моделей транспорта для хранения в памяти
/// </summary>
public sealed class InMemoryVehicleModelRepository
    : InMemoryRepository<VehicleModel>, IVehicleModelRepository
{
    /// <summary>
    /// Создаёт репозиторий моделей транспорта с начальными данными
    /// </summary>
    public InMemoryVehicleModelRepository()
        : base(
            InMemoryDataStore.VehicleModels,
            model => model.Id,
            (model, id) => model.Id = id)
    {
    }

    /// <inheritdoc/>
    public Task<bool> HasVehiclesAsync(
        int vehicleModelId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(
            InMemoryDataStore.Vehicles.Any(
                vehicle => vehicle.VehicleModel.Id == vehicleModelId));
    }
}