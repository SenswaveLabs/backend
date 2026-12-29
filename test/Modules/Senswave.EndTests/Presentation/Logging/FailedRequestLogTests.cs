using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.Homes.Features.CreateHome;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Infrastructure;
using Senswave.Infrastructure.Diagnostics.Logging;
using Serilog;
using Serilog.Events;
using System.Globalization;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "UnitTests")]
public sealed class FailedRequestLogTests
{
    private const string IconError = "UnsupportedHomeIcon";
    private const string IconDescription = "The icon key is not supported for homes.";
    private const string HandlerError = "StubFailed";

    [Fact]
    public async Task FailedValidation_LeavesOneWarningWithoutDescription()
    {
        // Act
        var (result, events) = await Send(Command("unknown"), ErrorType.Failure);

        // Assert
        Assert.True(result.IsFailure);
        var row = Assert.Single(events, x => x.MessageTemplate.Text.EndsWith("Validation failed.", StringComparison.Ordinal));
        Assert.Equal(LogEventLevel.Warning, row.Level);
        Assert.Equal(nameof(CreateHomeCommand), Value(row, "Request"));
        Assert.Equal($"{nameof(CreateHomeCommand.Icon)}: {IconError}", Value(row, "ErrorCodes"));
        Assert.Equal("Homes", Value(row, "Module"));
        Assert.All(events, x =>
        {
            Assert.DoesNotContain(IconDescription, x.RenderMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
            Assert.All(x.Properties.Values, value => Assert.DoesNotContain(
                IconDescription,
                value.ToString(null, CultureInfo.InvariantCulture),
                StringComparison.Ordinal));
        });
    }

    [Theory]
    [InlineData(ErrorType.ServerFail, LogEventLevel.Error)]
    [InlineData(ErrorType.NotFound, LogEventLevel.Warning)]
    [InlineData(ErrorType.Failure, LogEventLevel.Warning)]
    public async Task FailedRequest_HasLevelOfItsError(ErrorType type, LogEventLevel level)
    {
        // Act
        var (_, events) = await Send(Command("home"), type);

        // Assert
        var row = Assert.Single(events, x => x.Level >= LogEventLevel.Warning);
        Assert.Equal(level, row.Level);
        Assert.Equal("[Request: {Request}] [ErrorCodes: {ErrorCodes}] Processing failed.", row.MessageTemplate.Text);
        Assert.Equal(HandlerError, Value(row, "ErrorCodes"));
        Assert.Equal("Homes", Value(row, "Module"));
    }

    private static CreateHomeCommand Command(string icon) => new()
    {
        UserId = Guid.NewGuid(),
        Name = "Home",
        Icon = icon
    };

    private static async Task<(Result, IReadOnlyList<LogEvent>)> Send(CreateHomeCommand command, ErrorType handlerFailure)
    {
        var sink = new CollectingSink();
        await using var logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.WithSenswave()
            .WriteTo.Sink(sink)
            .CreateLogger();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["MessageBus:Type"] = "InMemory" })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddSerilog(logger));
        services.AddInfrastructure(configuration);
        services.AddScoped<IValidator<CreateHomeCommand>, CreateHomeValidator>();
        services.AddSingleton<IRequestHandler<CreateHomeCommand, Result<Home>>>(new FailingHandler(handlerFailure));

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command);

        return (result, sink.Events);
    }

    private static object? Value(LogEvent logEvent, string name) => ((ScalarValue)logEvent.Properties[name]).Value;

    private sealed class FailingHandler(ErrorType type) : IRequestHandler<CreateHomeCommand, Result<Home>>
    {
        public Task<Result<Home>> Handle(CreateHomeCommand request, CancellationToken cancellationToken) =>
            Task.FromResult(Result<Home>.Failure(new Error(HandlerError, type)));
    }
}
