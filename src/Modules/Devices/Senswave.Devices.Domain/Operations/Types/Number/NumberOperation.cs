using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Models;
using Senswave.Devices.Domain.Operations.Types.Number.DecimalSeparator;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.Types.Number;

public sealed class NumberOperation(
    Operation operation,
    NumberOperationConfiguration configuration) : BaseOperation(configuration)
{
    #region Errors

    private static readonly Error NumberIsNotInRange = Error.Failure("NumberIsNotInRange", "Number is not matching provided operation range.");
    private static readonly Error PayloadIsNotValidNumber = Error.Failure("PayloadIsNotValidNumber", "Received payload is not valid number.");

    #endregion

    public NumberOperationConfiguration Configuration => configuration;

    public override Result<OperationAssembledModel> CreatePayload(JsonNode jsonValue)
    {
        var valueKind = jsonValue.GetValueKind();

        if (valueKind != JsonValueKind.Number)
            return Result<OperationAssembledModel>.Failure(InvalidDataType);

        var value = jsonValue.GetValue<double>();

        if (value < Configuration.Min || value > Configuration.Max)
            return Result<OperationAssembledModel>.Failure(NumberIsNotInRange);

        var data = new OperationValue()
        {
            Operation = operation,
            Value = value,
            ProcessedAtUtc = DateTime.UtcNow,
        };

        if (!Configuration.IsJson)
        {
            var doublePayload = ToStringDouble(value);

            var assembledDot = new OperationAssembledModel
            {
                Payload = doublePayload,
                Value = data
            };

            return Result<OperationAssembledModel>.Success(assembledDot);
        }

        var assembledJson = new OperationAssembledModel
        {
            Payload = ToJsonPayload(value),
            Value = data
        };

        return Result<OperationAssembledModel>.Success(assembledJson);
    }

    public override Result<OperationValue> ProcessPayload(string payload)
    {
        if (!Configuration.IsJson)
        {
            bool result = false;
            double parsedValue = 0;

            if (configuration.DecimalSeparator.ToDecimalSeparator() == DecimalSeparatorType.Comma)
            {
                if (payload.Contains('.'))
                    return Result<OperationValue>.Failure(PayloadIsNotValidNumber);

                result = double.TryParse(payload, new CultureInfo("pl-PL"), out parsedValue);
            }
            else
            {
                if (payload.Contains(','))
                    return Result<OperationValue>.Failure(PayloadIsNotValidNumber);

                result = double.TryParse(payload, CultureInfo.InvariantCulture,  out parsedValue);
            }

            if (!result)
                return Result<OperationValue>.Failure(PayloadIsNotValidNumber);

            if (parsedValue < Configuration.Min || parsedValue > Configuration.Max)
                return Result<OperationValue>.Failure(NumberIsNotInRange);

            var operationValue = new OperationValue
            {
                Operation = operation,
                Value = parsedValue,
                ProcessedAtUtc = DateTime.UtcNow
            };

            return Result<OperationValue>.Success(operationValue);
        }

        var readResult = FromJsonPayload(payload);

        if (readResult.IsFailure)
            return Result<OperationValue>.Failure(readResult.Errors);

        var kind = readResult.Data.GetValueKind();

        if (JsonValueKind.Number != kind)
            return Result<OperationValue>.Failure(PayloadIsNotValidNumber);

        var value = readResult.Data.GetValue<double>();

        if (value < Configuration.Min || value > Configuration.Max)
            return Result<OperationValue>.Failure(NumberIsNotInRange);

        var operationValueFromJson = new OperationValue
        {
            Operation = operation,
            Value = value,
            ProcessedAtUtc = DateTime.UtcNow
        };

        return Result<OperationValue>.Success(operationValueFromJson);
    }

    public override async Task<Result<JsonObject>> ValidateConfiguration()
    {
        var validator = new NumberOperationValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult<JsonObject>();

        var filteredConfiguration = ToConfiguration();

        return Result<JsonObject>.Success(filteredConfiguration);
    }

    #region Protected

    protected override JsonObject ToConfiguration()
    {
        var configuration = base.ToConfiguration();

        configuration["min"] = Configuration.Min;
        configuration["max"] = Configuration.Max;
        configuration["decimalSeparator"] = Configuration.DecimalSeparator;

        return configuration;
    }

    #endregion

    #region Privates

    private string ToStringDouble(double value)
    {
        if (configuration.DecimalSeparator.ToDecimalSeparator() == DecimalSeparatorType.Comma)
            return value.ToString(new CultureInfo("pl-PL"));

        return value.ToString(CultureInfo.InvariantCulture);
    }

    #endregion
}
