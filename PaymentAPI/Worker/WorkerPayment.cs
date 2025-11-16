
using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using Shared;
using Shared.Data;
using Shared.Models;

namespace PaymentAPI.Worker;

public class WorkerPayment : BackgroundService
{
    private readonly IChannel _channel;
    private readonly RabbitMqProducer _producer;
    private readonly IServiceScopeFactory serviceScopeFactory;
    private readonly ILogger<WorkerPayment> logger;
    private readonly ActivitySource activitySource;

    public WorkerPayment(IChannel channel, RabbitMqProducer producer, IServiceScopeFactory serviceScopeFactory, ILogger<WorkerPayment> logger, ActivitySource activitySource)
    {
        _channel = channel;
        _producer = producer;
        this.serviceScopeFactory = serviceScopeFactory;
        this.logger = logger;
        this.activitySource = activitySource;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new RabbitMqConsumer<Booking>(_channel, "payment", logger, activitySource);

        await consumer.StartAsync(async (message) =>
        {
            if (stoppingToken.IsCancellationRequested)
                return;

            logger.LogInformation("[Payment] Processing payment from booking: {@Booking}", JsonSerializer.Serialize(message));

            using (var scope = serviceScopeFactory.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                //Check if payment for this messageId already exists to ensure idempotency
                var existingPayment = await db.Payments
                .Where(p => p.BookingId == message.Id).FirstOrDefaultAsync();

                if (existingPayment != null)
                {
                    return;
                }

                try
                {
                    var MessageId = Guid.NewGuid();

                    var payment = new Payment()
                    {
                        Id = Guid.NewGuid(),
                        BookingId = message.Id,
                        Amount = message.Amount,
                        CustomerName = message.CustomerName,
                        PaymentDate = DateTimeOffset.UtcNow,
                        IsSuccessful = true,
                        MessageId = MessageId
                    };

                    db.Payments.Add(payment);

                    db.PaymentOutboxMessages.Add(new PaymentOutboxMessage()
                    {
                        Id = MessageId,
                        Type = EventTypeEnum.PaymentCreatedEvent.ToString(),
                        Payload = JsonSerializer.Serialize(payment),
                        OccurredAt = DateTimeOffset.UtcNow,
                        ProcessedAt = null,
                        TraceId = Activity.Current?.TraceId.ToString(),
                        SpanId = Activity.Current?.SpanId.ToString(),
                        TraceFlags = (byte)Activity.Current?.ActivityTraceFlags

                    });

                    await db.SaveChangesAsync();
                    logger.LogInformation("[Payment] Payment processed for booking: {@Booking}", JsonSerializer.Serialize(message));
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "[Payment] Error processing payment for booking: {@Booking}", JsonSerializer.Serialize(message));
                    return;
                }

            }

            await Task.Delay(1000, stoppingToken); // simulate payment

            //await _producer.PublishAsync(
            //    "ecommerce",
            //    "payment.approved",
            //    message);
        });
    }


}
