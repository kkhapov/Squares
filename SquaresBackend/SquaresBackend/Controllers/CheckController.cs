using Microsoft.AspNetCore.Mvc;

namespace SquaresBackend.Controllers;

[ApiController]
[Route("check")]
public sealed class CheckController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(42);
    }
}
