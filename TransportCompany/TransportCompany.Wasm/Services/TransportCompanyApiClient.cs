
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TransportCompany.Application.Contracts.Clients;
using TransportCompany.Application.Contracts.Drivers;
using TransportCompany.Application.Contracts.Trips;
using TransportCompany.Application.Contracts.Vehicles;

namespace TransportCompany.Wasm.Services;

public sealed class TransportCompanyApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters =
        {
            new JsonStringEnumConverter(
                namingPolicy: null,
                allowIntegerValues: false)
        }
    };

    public async Task<IReadOnlyList<TripDto>> GetTripsAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<TripDto>>(
            "api/trips",
            JsonOptions,
            cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<TripDto>> GetTripsByClientAsync(
        int clientId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<TripDto>>(
            $"api/trips/by-client/{clientId}",
            JsonOptions,
            cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<TripDto>> GetTripsByDriverAsync(
        int driverId,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<TripDto>>(
            $"api/trips/by-driver/{driverId}",
            JsonOptions,
            cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<ClientDto>> GetClientsAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ClientDto>>(
            "api/clients",
            JsonOptions,
            cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<DriverDto>> GetDriversAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<DriverDto>>(
            "api/drivers",
            JsonOptions,
            cancellationToken) ?? [];
    }

    public async Task<IReadOnlyList<VehicleDto>> GetVehiclesAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<VehicleDto>>(
            "api/vehicles",
            JsonOptions,
            cancellationToken) ?? [];
    }

    public async Task CreateTripAsync(
        TripUpsertDto trip,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/trips",
            trip,
            JsonOptions,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateTripAsync(
        int id,
        TripUpsertDto trip,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"api/trips/{id}",
            trip,
            JsonOptions,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTripAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/trips/{id}",
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}
