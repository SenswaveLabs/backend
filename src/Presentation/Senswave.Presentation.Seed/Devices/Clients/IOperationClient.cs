using Refit;
using Senswave.Devices.Api.Operations.Features.CreateOperation;

namespace Senswave.Presentation.Seed.Devices.Clients;

public interface IOperationClient
{
    [Post("/operations")]
    Task<OperationCreatedResponse> CreateOperation([Authorize(scheme: "Bearer")] string token, CreateOperationRequest home);
}
