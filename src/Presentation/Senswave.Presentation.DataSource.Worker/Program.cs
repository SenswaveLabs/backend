using MassTransit;
using Senswave.DataSources.BrokerConnection;
using Senswave.DataSources.BrokerConnection.Features.Terminate;
using Senswave.DataSources.Domain;
using Senswave.Infrastructure;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.Presentation.DataSource.Worker.Diagnostics;
using Senswave.Presentation.DataSource.Worker;
using Serilog;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureServices( (context, services) => {
        services
            .AddHostedService<BrokerWorkerLiveness>()
            .AddInfrastructure(context.Configuration)
            .AddDataSourcesDomain(context.Configuration)
            .AddBrokerClientServices(context.Configuration)
            .AddOpenTelemetry(context.Configuration);

        var assembly = typeof(TerminateHandler).Assembly;
        services
            .AddMediatR(config => config.RegisterServicesFromAssembly(assembly));

    }).UseSerilog((context, configuration) =>
    {
        configuration.ReadFrom
            .Configuration(context.Configuration);

        var openTelemetryConfiguration = context.Configuration
            .GetSection(OpenTelemetryOptions.SectionName)
            .Get<OpenTelemetryOptions>();

        if (openTelemetryConfiguration?.Enabled ?? false)
        {
            var url = context.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];

            if (string.IsNullOrEmpty(url))
                throw new ConfigurationException("Invalid url for OpenTelemetry");

            configuration.WriteTo.OpenTelemetry(opts =>
            {
                opts.Endpoint = url;
                opts.ResourceAttributes = new Dictionary<string, object>
                {
                    ["service.name"] = context.Configuration["OTEL_SERVICE_NAME"]!
                };
            });
        }
    });;


var host = builder
    .Build();

host.Run();
