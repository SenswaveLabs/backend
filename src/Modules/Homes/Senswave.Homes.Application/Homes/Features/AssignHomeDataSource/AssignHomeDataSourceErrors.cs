namespace Senswave.Homes.Application.Homes.Features.AssignHomeDataSource;

internal class AssignHomeDataSourceErrors
{
    public static Error HomeNotFound = Error.NotFound("HomeNotFound", "Home not found for user.");

    public static Error NotBrokerOwner = Error.Failure("NotBrokerOwner", "User is not the owner of the broker and cannot perform this action.");

    public static Error DevicesExist = Error.Conflict("DevicesExist", "Cannot change broker because there are devices in the home.");

    public static Error BrokerAlreadyAssigned = Error.Conflict("BrokerAlreadyAssigned", "Broker is already assigned to a home.");
}
