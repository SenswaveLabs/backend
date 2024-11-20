using MassTransit;
using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Services;
using Senswave.Integration.DataSource.ChangeTopic;

namespace Senswave.Devices.Application.Operations.Features.PatchOperation;

public class PatchOperationHandler(
    IOperationQueryRepository queryRepository,
    IDevicesQueryRepository deviceRepository,
    IOperationConfigurationValidator operationValidator,
    IOperationCommandRepository commandRepository,
    IRequestClient<ChangeTopicRequest> changeTopicClient,
    ISharingService sharingService)
    : ICommandHandler<PatchOperationCommand, Guid>
{
    public async Task<Result<Guid>> Handle(PatchOperationCommand request, CancellationToken cancellationToken)
    {
        // Get operation from database
        var operation = await queryRepository.GetOperationWithDeviceTracked(request.OperationId, cancellationToken);

        // Do not find operation with provided Guid
        if (operation == null || !await sharingService.CheckPrivilege(operation.DeviceId, request.OwnerId, operation.Device.OwnerId, DeviceSharingType.Manage, cancellationToken))
            return Result<Guid>.Failure([PatchOperationError.OperationNotFound]);

        // Check if provided newDevice exists in the database
        //  and check if the newDevice is in the same home as previous (they has to use the same datasource)
        var deviceResult = await DeviceToChange(operation, request.DeviceId, cancellationToken);
        
        if (deviceResult.IsFailure)
            return deviceResult;
        
        // Check if the topic is the same as previously and change if necessary
        var topicResult = await TopicToChange(operation, request.Topic);
        if (topicResult.IsFailure)
            return topicResult;
        
        // Change another Operation params
        var configurationResult = await OperationParamsToChange(operation, request);
        
        if (configurationResult.IsFailure)
            return configurationResult;

        // Save all changes to database
        await commandRepository.UpdateAndSaveOperation(operation, cancellationToken);

        operation.UpdatedAtUtc = DateTime.UtcNow;
        return Result<Guid>.Success(operation.Id);
    }

    private async Task<Result<Guid>> DeviceToChange(Operation operation, Guid newDeviceId, CancellationToken cancellationToken)
    {   
        // Nothing to change 
        if (operation.Device.Id == newDeviceId)
            return Result<Guid>.Success(operation.Id);

        var newDevice = await deviceRepository.GetDevice(newDeviceId, cancellationToken);

        if (newDevice == null)
            return Result<Guid>.Failure([PatchOperationError.DeviceNotFound]);
        
        else if (newDevice.HomeReferenceId != operation.Device.HomeReferenceId)
            return Result<Guid>.Failure([PatchOperationError.HomeConflict]);
        
        operation.Device = newDevice;
        return Result<Guid>.Success(operation.Id);
    }

    private async Task<Result<Guid>> TopicToChange(Operation operation, string newTopic)
    {
        if (string.IsNullOrEmpty(newTopic))
            return Result<Guid>.Success(operation.Id);
        
        var response = await changeTopicClient.GetResponse<ChangeTopicResponse>(new ChangeTopicRequest
        {
            NewTopic = newTopic,
            OldSubscriptionId = operation.DataSourceReferenceId
        });

        if (response.Message.IsFailure)
            return Result<Guid>.Failure([PatchOperationError.PreviousSubscriptionNotFound]);

        operation.DataSourceReferenceId = response.Message.NewSubsciptionId;
        
        return Result<Guid>.Success(operation.Id);
    } 

    private async Task<Result<Guid>> OperationParamsToChange(Operation operation, PatchOperationCommand command)
    {
        if (!string.IsNullOrEmpty(command.Name))
            operation.Name = command.Name;

        // TODO: IsJsonMatch should be somethin like bool?
#pragma warning disable CS0472 // Wynik wyra�enia jest zawsze taki sam, poniewa� warto�� tego typu nigdy nie jest r�wna warto�ci �null�
        if (command.IsJsonMatch != null)
            operation.IsJsonMatch = (bool) command.IsJsonMatch;
#pragma warning restore CS0472 // Wynik wyra�enia jest zawsze taki sam, poniewa� warto�� tego typu nigdy nie jest r�wna warto�ci �null�

        if (!string.IsNullOrEmpty(command.OperationConfiguration))
        {
            //Assuming whole OperationConfiguration is provided always
            var isOperationValid = await operationValidator.Validate(operation.OperationType, command.OperationConfiguration);

            if (isOperationValid.IsFailure)
            {
                return Result<Guid>.Failure((Error[])isOperationValid.Errors);
            }

            command.OperationConfiguration = isOperationValid.Data;
        }

        return Result<Guid>.Success(operation.Id);
    }
}