
using System;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using Shared;
using Shared.Data;
using Shared.Models;

namespace BookingAPI.Worker;

public class WorkerBooking  : BackgroundService
{
    private readonly IChannel _channel;
    private readonly RabbitMqProducer _producer;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<WorkerBooking> _logger;
    private readonly ActivitySource activitySource;
    public WorkerBooking(IChannel channel, RabbitMqProducer producer, IServiceScopeFactory serviceScopeFactory, ILogger<WorkerBooking> logger, ActivitySource activitySource)
    {
        _channel = channel;
        _producer = producer;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
        this.activitySource = activitySource;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceScopeFactory.CreateScope();

            var _dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var messages = await _dbContext.BookingOutboxMessages
                .Where(m => m.ProcessedAt == null)
                .OrderBy(m => m.OccurredAt)
                .Take(10) // Process in batches
                .ToListAsync(stoppingToken);

            foreach (var message in messages)
            {
                //Create activity for tracing
                var context = new ActivityContext(
                        ActivityTraceId.CreateFromString(message.TraceId),
                        ActivitySpanId.CreateFromString(message.SpanId),
                        (ActivityTraceFlags)message.TraceFlags,
                        isRemote: true
                    );

                using var activity = activitySource.StartActivity(
                    $"BookingOutBoxMessage {message.Type}",
                    ActivityKind.Producer,
                    context
                );

                // Deserialize using the type information stored in the message
                var eventType = Type.GetType(message.Type);
                var domainEvent = JsonSerializer.Deserialize<Booking>(message.Payload, JsonSerializerOptions.Default);

                try
                {
                    await _producer.PublishAsync("ecommerce","booking.created", message!.TraceId!, domainEvent);
                    message.ProcessedAt = DateTimeOffset.UtcNow;
                    _logger.LogInformation("Processed BookingOutbox messageId {@MessageId}", message.Id);
                }
                catch (Exception ex)
                {
                    // Log the error and retry in the next iteration
                    _logger.LogError(ex, "Error processing BookingOutbox message {MessageId}", message.Id);
                }
            }

            await _dbContext.SaveChangesAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
