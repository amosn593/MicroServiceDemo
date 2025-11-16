using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using RabbitMQ.Client;

namespace Shared;

public static class DependencyInjection
{
    public static IHostApplicationBuilder Configure(this IHostApplicationBuilder builder, string serviceName)
    {
        builder.Services.AddLogging();
        builder.Services.AddSingleton(new ActivitySource(serviceName));

        builder.ConfigureRabbitMq();
        builder.ConfigureHttpClients();
        builder.ConfigureOpenTelemetry(serviceName);

        return builder;
    }

    private static void ConfigureHttpClients(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHttpClient("booking", c => c.BaseAddress = new Uri("https://localhost:7224/"));
        builder.Services.AddHttpClient("payment", c => c.BaseAddress = new Uri("https://localhost:7098/"));
        builder.Services.AddHttpClient("notification", c => c.BaseAddress = new Uri("https://localhost:7116/"));
    }

    //private static void AddOpenTelemetryExporters(this IHostApplicationBuilder builder)
    //{
    //    var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);

    //    if (useOtlpExporter)
    //    {
    //        builder.Services.AddOpenTelemetry().UseOtlpExporter();
    //    }

    //    // Uncomment the following lines to enable the Azure Monitor exporter (requires the Azure.Monitor.OpenTelemetry.AspNetCore package)
    //    //if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
    //    //{
    //    //    builder.Services.AddOpenTelemetry()
    //    //       .UseAzureMonitor();
    //    //}
    //}
    private static void ConfigureOpenTelemetry(this IHostApplicationBuilder builder, string serviceName)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

        var resourceBuilder = ResourceBuilder.CreateDefault()
            .AddService(serviceName, serviceVersion: "1.0.0")
            .AddAttributes(new[]
            {
                new KeyValuePair<string, object>("deployment.environment", environment),
                new KeyValuePair<string, object>("host.name", Environment.MachineName),
                new KeyValuePair<string, object>("service.instance.id", Environment.MachineName)
            });

        Action<OtlpExporterOptions> otlpExporter = exporterOptions =>
        {
            exporterOptions.Endpoint = new Uri("http://localhost:4317");
            exporterOptions.Protocol = OtlpExportProtocol.Grpc;
        };

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.SetResourceBuilder(resourceBuilder);
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
            logging.AddOtlpExporter(otlpExporter);
        });

        builder.Services.AddOpenTelemetry()
            .WithTracing(tracing =>
            {
                tracing
                    .SetResourceBuilder(resourceBuilder)
                    .AddSource(serviceName)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSqlClientInstrumentation()
                    .AddRabbitMQInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation()
                    .AddOtlpExporter(otlpExporter);
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .SetResourceBuilder(resourceBuilder)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddProcessInstrumentation()
                    .AddOtlpExporter(otlpExporter);
            });
    }

    private static void ConfigureRabbitMq(this IHostApplicationBuilder builder)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };
        var connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        var channel = connection.CreateChannelAsync().GetAwaiter().GetResult();

        channel.ExchangeDeclareAsync("ecommerce", ExchangeType.Topic).GetAwaiter().GetResult();
        channel.QueueDeclareAsync("payment", durable: true, exclusive: false, autoDelete: false).GetAwaiter().GetResult();
        channel.QueueBindAsync("payment", "ecommerce", "booking.created").GetAwaiter().GetResult();
        channel.QueueDeclareAsync("email", durable: true, exclusive: false, autoDelete: false).GetAwaiter().GetResult();
        channel.QueueBindAsync("email", "ecommerce", "payment.approved").GetAwaiter().GetResult();

        builder.Services.AddSingleton(channel);
        builder.Services.AddSingleton<RabbitMqProducer>();
    }

}
