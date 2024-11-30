using MassTransit;
using Senswave.Abstractions.Handlers;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Repositories;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Integration.Devices.OperationPrivilege;
using Senswave.Integration.Homes.HomeAccess;

namespace Senswave.Automations.Application.Features.PostAutomation;

public class PostAutomationHandler(
    IRequestClient<HomeAccessRequest> homeAccessClient,
    IRequestClient<OperationAccessRequest> operationAccessClient,
    IAutomationConditionValidator conditionValidator,
    IQueryAutomationRepository queryAutomationRepository,
    ICommandAutomationRepository commandAutomationRepository)
    : ICommandHandler<PostAutomationCommand, Guid>
{

    private static string RequiredHomeAccess = "Manage";
    private static string RequiredOperationAccess = "Invoke";

    
    public async Task<Result<Guid>> Handle(PostAutomationCommand request, CancellationToken cancellationToken)
    {
        // Check privilege to home and each operation used in conditions and results
        if (!await CheckPrivilege(request, cancellationToken))
            return Result<Guid>.Failure([PostAutomationErrors.AccessDenied]);
        
        // Validate conditions
        var isValidationOk = await conditionValidator.Validate(request.Conditions, cancellationToken);
        if (isValidationOk.IsFailure)
            return Result<Guid>.Failure([PostAutomationErrors.ConditionConfigurationValidationError]);

        // Check if automation with given name exists in the database
        var automationWithTheSameName =
            await queryAutomationRepository.GetAutomationByName(request.HomeId, request.Name, cancellationToken);

        if (automationWithTheSameName != null)
            return Result<Guid>.Failure([PostAutomationErrors.NameAlreadyExists]);

        var automation = new Automation
        {
            HomesReferenceId = request.HomeId,
            IsEnabled = true, // TODO: What is it for ? Consider removing
            View = new AutomationView
            {
                Name = request.Name,
                Description = request.Description,
                Icon = request.Icon
            },
            Conditions = request.Conditions,
            ConditionsConnector = request.ConditionConnector,
            Results = request.Results,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        await commandAutomationRepository.SaveAutomation(automation, cancellationToken);

        return Result<Guid>.Success(automation.Id);
    }
    
    private async Task<bool> CheckPrivilege(PostAutomationCommand request, CancellationToken cancellationToken)
    {
        // Check "Manage" privilege to home
        var homeAccess = await homeAccessClient.GetResponse<HomeAccessResponse>(
            new HomeAccessRequest
            {
                HomeId = request.HomeId,
                UserId = request.UserId,
                SharingType = RequiredHomeAccess
            }, cancellationToken);

        if (homeAccess.Message.IsFailure)
            return false;

        var conditionOperationIds = request.Conditions
            .Select(x => x.OperationId)
            .ToList();

        var resultOperationIds = request.Results
            .Select(x => x.OperationId)
            .ToList();

        var allOperations = conditionOperationIds
            .Union(resultOperationIds)
            .ToList();
        
        var operationAccess = await operationAccessClient.GetResponse<OperationAccessResponse>(new OperationAccessRequest
        {
            OperationIds = allOperations,
            PrivilegeType = RequiredOperationAccess,
            UserId = request.UserId
        }, cancellationToken);

        if (operationAccess.Message.IsFailure)
            return false;

        return true;
    }
}