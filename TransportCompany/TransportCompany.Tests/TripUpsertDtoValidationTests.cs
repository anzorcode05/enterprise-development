
using System.ComponentModel.DataAnnotations;
using TransportCompany.Application.Contracts.Trips;

namespace TransportCompany.Tests;

/// <summary>
/// Проверяет валидацию данных для создания и обновления рейсов.
/// </summary>
public sealed class TripUpsertDtoValidationTests
{
    /// <summary>
    /// Проверяет успешную валидацию корректных данных рейса.
    /// </summary>
    [Fact]
    public void ValidTripPassesValidation()
    {
        TripUpsertDto trip = CreateValidTrip();

        List<ValidationResult> results = Validate(trip);

        Assert.Empty(results);
    }

    /// <summary>
    /// Проверяет отклонение некорректного идентификатора водителя.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidDriverIdFailsValidation(int driverId)
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            DriverId = driverId
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет отклонение некорректного идентификатора транспортного средства.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidVehicleIdFailsValidation(int vehicleId)
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            VehicleId = vehicleId
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет отклонение некорректного идентификатора клиента.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidClientIdFailsValidation(int clientId)
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            ClientId = clientId
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет обязательность пункта отправления.
    /// </summary>
    [Fact]
    public void EmptyOriginFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            Origin = string.Empty
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет ограничение длины пункта отправления.
    /// </summary>
    [Fact]
    public void LongOriginFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            Origin = new string('А', 121)
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет обязательность пункта назначения.
    /// </summary>
    [Fact]
    public void EmptyDestinationFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            Destination = string.Empty
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет ограничение длины пункта назначения.
    /// </summary>
    [Fact]
    public void LongDestinationFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            Destination = new string('А', 121)
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет отклонение даты отправления в прошлом.
    /// </summary>
    [Fact]
    public void PastDepartureDateFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            DepartureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1))
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет отклонение неположительной массы груза.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveCargoWeightFailsValidation(double cargoWeight)
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            CargoWeight = cargoWeight
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет ограничение максимальной массы груза.
    /// </summary>
    [Fact]
    public void ExcessiveCargoWeightFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            CargoWeight = 100000.01
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет ограничение минимальной стоимости перевозки.
    /// </summary>
    [Fact]
    public void CostBelowMinimumFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            Cost = 0.001m
        };

        Assert.NotEmpty(Validate(trip));
    }

    /// <summary>
    /// Проверяет ограничение максимальной стоимости перевозки.
    /// </summary>
    [Fact]
    public void CostAboveMaximumFailsValidation()
    {
        TripUpsertDto trip = CreateValidTrip() with
        {
            Cost = 1000000000m
        };

        Assert.NotEmpty(Validate(trip));
    }

    private static TripUpsertDto CreateValidTrip()
    {
        return new TripUpsertDto(
            1,
            1,
            1,
            "Москва",
            "Казань",
            DateOnly.FromDateTime(DateTime.Today),
            1,
            10000m);
    }

    private static List<ValidationResult> Validate(TripUpsertDto trip)
    {
        List<ValidationResult> results = [];

        Validator.TryValidateObject(
            trip,
            new ValidationContext(trip),
            results,
            validateAllProperties: true);

        return results;
    }
}

