using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserValidationApp.Web.Authorization;

namespace UserValidationApp.Web.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = AppRoles.Admin)]
public sealed class AdminController : ControllerBase
{
    /// <summary>Admin-only placeholder endpoint.</summary>
    [HttpGet]
    [EndpointSummary("Admin-only placeholder route.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Index()
    {
        Console.WriteLine("admin route");
        return Ok();
    }
}
