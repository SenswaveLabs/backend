using SignalRSwaggerGen.Attributes;

namespace Senswave.LiveUpdates.Api.Operations.Hub;


[SignalRHub]
public interface IOperationValueNotificationClient
{
    Task UpdateOperationValue(Guid homeId, Guid operationId, string value);
    Task AccessNotGrantedToHome(Guid homeId, string message);
}
