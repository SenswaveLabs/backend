using MassTransit;
using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Homes.HomeDataSource;

namespace Senswave.Devices.Application.Operations.Features.CreateOperation;

public class CreateOperationHandler(
    IOperationService operationService,
    IOperationAccessService accessService,
    IOperationQueryRepository queryRepository,
    IOperationCommandRepository commandRepository,
    IOptions<DevicesOptions> options,
    IRequestClient<HomeDataSourceRequest> defaultBrokerClient,
    IRequestClient<CreateSubscriptionRequest> subscriptionClient) : ICommandHandler<CreateOperationCommand, Operation>
{

    public async Task<Result<Operation>> Handle(CreateOperationCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageDevice(request.UserId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result<Operation>.Failure(CreateOperationErrors.NoAccess);

        var device = await commandRepository.GetDevice(request.DeviceId, cancellationToken);

        if (device is null)
            return Result<Operation>.Failure(CreateOperationErrors.DeviceNotFound);

        var dataSourceRequest = new HomeDataSourceRequest
        {
            HomeId = device.HomeReferenceId
        };

        var defaultBrokerResponse = await defaultBrokerClient.GetResponse<HomeDataSourceResponse>(dataSourceRequest, cancellationToken);

        if (defaultBrokerResponse.Message.IsFailure)
        {
            return Result<Operation>.Failure(CreateOperationErrors.BrokerNotFound);
        }

        var topicRequest = new CreateSubscriptionRequest
        {
            BrokerId = defaultBrokerResponse.Message.DataSourceId,
            Topic = request.Topic
        };

        var subscriptionResponse = await subscriptionClient.GetResponse<CreateSubscriptionResponse>(topicRequest, cancellationToken);

        if (subscriptionResponse.Message.IsFailure)
            return Result<Operation>.Failure(CreateOperationErrors.BrokerNotFound);

        var opertationValidation = await operationService.ValidateConfiguration(new()
        {
            Device = device,
            Name = request.Name,
            Configuration =  request.Configuration,
            Type = request.Type,
            Values = [],
        });

        if (opertationValidation.IsFailure)
            return Result<Operation>.Failure(opertationValidation.Errors);

        //TODO: Redis lock for device

        var operationsCount = await queryRepository.CountOperationsByDevice(request.DeviceId, cancellationToken);

        if (options.Value.Limits.OperationsPerDevice <= operationsCount)
            return Result<Operation>.Failure(CreateOperationErrors.OperationsLimitReached);

        var createResult = await commandRepository.CreateOperation(
            request.DeviceId, 
            subscriptionResponse.Message.SubscriptionId, 
            opertationValidation.Data, 
            cancellationToken);

        if (!createResult)
            return Result<Operation>.Failure(createResult.Errors);

        return Result<Operation>.Success(opertationValidation.Data);
    }
}