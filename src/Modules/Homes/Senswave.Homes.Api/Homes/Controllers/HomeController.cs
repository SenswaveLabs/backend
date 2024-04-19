using MassTransit.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;

namespace Senswave.Homes.Api.Homes.Controllers;

[ApiController]
[Route("api/datasources/brokers")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class HomeController(IMediator mediator, IRequestContext context)
{
    
}