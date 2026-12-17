
using Bogus;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;
using TransportCompany.Application.Contracts.Trips;

namespace TransportCompany.Generator.Nats;

/// <summary>
/// Генерирует тестовые рейсы и публикует их в NATS JetStream.
/// </summary>
internal sealed class Worker(
    ILogger<Worker> logger,
    INatsClient nats) : BackgroundService
{
    private const string StreamName = "TRANSPORT_COMPANY";
    private const string Subject = "transportcompany.trips";
    private const int MaximumPublishAttempts = 5;

    private static readonly TimeSpan GenerationInterval =
        TimeSpan.FromSeconds(30);

    private static readonly TimeSpan InitialRetryDelay =
        TimeSpan.FromSeconds(2);

    private static readonly TimeSpan MaximumRetryDelay =
        TimeSpan.FromSeconds(30);

    private readonly Faker<TripUpsertDto> _tripFaker =
        new Faker<TripUpsertDto>("ru")
            .CustomInstantiator(_ => new TripUpsertDto(
                1,
                1,
                1,
                "Москва",
                "Казань",
                DateOnly.FromDateTime(DateTime.Today),
                1,
                10000m))
            .RuleFor(trip => trip.DriverId, faker =>
                faker.Random.Int(1, 10))
            .RuleFor(trip => trip.VehicleId, faker =>
                faker.Random.Int(1, 10))
            .RuleFor(trip => trip.ClientId, faker =>
                faker.Random.Int(1, 10))
            .RuleFor(trip => trip.Origin, faker =>
                faker.PickRandom(
                    "Москва",
                    "Санкт-Петербург",
                    "Казань",
                    "Екатеринбург",
                    "Нижний Новгород"))
            .RuleFor(trip => trip.Destination, faker =>
                faker.PickRandom(
                    "Самара",
                    "Ростов-на-Дону",
                    "Краснодар",
                    "Воронеж",
                    "Пермь"))
            .RuleFor(trip => trip.DepartureDate, faker =>
                DateOnly.FromDateTime(
                    faker.Date.Between(
                        DateTime.Today,
                        DateTime.Today.AddDays(30))))
            .RuleFor(trip => trip.CargoWeight, faker =>
                Math.Round(faker.Random.Double(0.5, 10), 2))
            .RuleFor(trip => trip.Cost, faker =>
                faker.Random.Decimal(10000m, 250000m));

    /// <inheritdoc />
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var jetStream = nats.CreateJetStreamContext();

        try
        {
            await jetStream.CreateOrUpdateStreamAsync(
                new StreamConfig(StreamName, [Subject]),
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Не удалось создать поток {StreamName} в NATS JetStream",
                StreamName);

            return;
        }

        logger.LogInformation("Генератор рейсов запущен");

        while (!stoppingToken.IsCancellationRequested)
        {
            var trips = _tripFaker.Generate(5);

            foreach (var trip in trips)
            {
                var messageId = Guid.NewGuid().ToString("N");
                var retryDelay = InitialRetryDelay;

                for (var attempt = 1;
                     attempt <= MaximumPublishAttempts;
                     attempt++)
                {
                    try
                    {
                        var acknowledgment = await jetStream.PublishAsync(
                            Subject,
                            trip,
                            opts: new NatsJSPubOpts
                            {
                                MsgId = messageId
                            },
                            cancellationToken: stoppingToken);

                        acknowledgment.EnsureSuccess();

                        logger.LogInformation(
                            "Отправлен рейс: {Origin} — {Destination}",
                            trip.Origin,
                            trip.Destination);

                        break;
                    }
                    catch (OperationCanceledException)
                        when (stoppingToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception exception)
                        when (attempt < MaximumPublishAttempts)
                    {
                        logger.LogWarning(
                            exception,
                            "Не удалось отправить рейс {Origin} — {Destination}. Попытка {Attempt} из {MaximumAttempts}. Повтор через {RetryDelay} секунд",
                            trip.Origin,
                            trip.Destination,
                            attempt,
                            MaximumPublishAttempts,
                            retryDelay.TotalSeconds);

                        await Task.Delay(
                            retryDelay,
                            stoppingToken);

                        retryDelay = TimeSpan.FromSeconds(
                            Math.Min(
                                retryDelay.TotalSeconds * 2,
                                MaximumRetryDelay.TotalSeconds));
                    }
                    catch (Exception exception)
                    {
                        logger.LogError(
                            exception,
                            "Не удалось отправить рейс {Origin} — {Destination} после {MaximumAttempts} попыток",
                            trip.Origin,
                            trip.Destination,
                            MaximumPublishAttempts);
                    }
                }
            }

            await Task.Delay(
                GenerationInterval,
                stoppingToken);
        }
    }
}
