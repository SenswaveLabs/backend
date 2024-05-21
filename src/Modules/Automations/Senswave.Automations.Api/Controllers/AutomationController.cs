using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Senswave.Automations.Api.Controllers;


[ApiController]
[Route("api/automations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class AutomationController
{

}
