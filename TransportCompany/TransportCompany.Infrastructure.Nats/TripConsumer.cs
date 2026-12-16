
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;
using TransportCompany.Application.Contracts.Trips;

namespace TransportCompany.Infrastructure.Nats;

/// <summary>
/// Получает сгенерированные рейсы из NATS JetStream и сохраняет их через прикладной сервис.
/// </summary>
internal sealed class TripConsumer(
    INatsClient nats,
    IServiceScopeFactory scopeFactory,
    ILogger<TripConsumer> logger) : BackgroundService
{
    private const string StreamName = "TRANSPORT_COMPANY";
    private const string Subject = "transportcompany.trips";
    private const string ConsumerName = "transportcompany-api";

    private static readonly TimeSpan NakDelay =
        TimeSpan.FromSeconds(10);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var jetStream = nats.CreateJetStreamContext();

        await jetStream.CreateOrUpdateStreamAsync(
            new StreamConfig(StreamName, [Subject]),
            stoppingToken);

        var consumer = await jetStream.CreateOrUpdateConsumerAsync(
            StreamName,
            new ConsumerConfig(ConsumerName)
            {
                AckPolicy = ConsumerConfigAckPolicy.Explicit,
                AckWait = TimeSpan.FromSeconds(30),
                MaxDeliver = 5,
                FilterSubject = Subject
            },
            stoppingToken);

        logger.LogInformation(
            "Потребитель NATS запущен. Поток: {Stream}, тема: {Subject}",
            StreamName,
            Subject);

        await foreach (var message in consumer
            .ConsumeAsync<TripUpsertDto>(cancellationToken: stoppingToken))
        {
            await ProcessMessageAsync(message, stoppingToken);
        }
    }

    private async Task ProcessMessageAsync(
        INatsJSMsg<TripUpsertDto> message,
        CancellationToken cancellationToken)
    {
        try
        {
            message.EnsureSuccess();

            var trip = message.Data
                ?? throw new ValidationException(
                    "Получено пустое сообщение с данными рейса.");

            ValidateTrip(trip);

            await using var scope = scopeFactory.CreateAsyncScope();

            var tripService = scope.ServiceProvider
                .GetRequiredService<ITripService>();

            var createdTrip = await tripService.CreateAsync(
                trip,
                cancellationToken);

            await message.AckAsync(
                cancellationToken: cancellationToken);

            logger.LogInformation(
                "Сохранён рейс {TripId}: {Origin} — {Destination}",
                createdTrip.Id,
                createdTrip.Origin,
                createdTrip.Destination);
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
            when (exception is ValidationException
                or KeyNotFoundException)
        {
            logger.LogError(
                exception,
                "Сообщение с рейсом не может быть обработано и будет завершено без повторной доставки");

            await message.AckTerminateAsync(
                cancellationToken: cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Ошибка при сохранении рейса. Сообщение будет отправлено на повторную доставку");

            await message.NakAsync(
                new AckOpts
                {
                    NakDelay = NakDelay
                },
                cancellationToken);
        }
    }

    private static void ValidateTrip(TripUpsertDto trip)
    {
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            trip,
            new ValidationContext(trip),
            validationResults,
            validateAllProperties: true);

        if (!isValid)
        {
            var errors = string.Join(
                "; ",
                validationResults.Select(result => result.ErrorMessage));

            throw new ValidationException(errors);
        }
    }
}
