using Microsoft.AspNetCore.Mvc;

namespace SquaresBackend.Controllers;

[ApiController]
[Route("local")]
public class LocalController : ControllerBase
{
    private static readonly string HtmlFilePath = "123.html";
    private readonly bool _isProduction;

    public LocalController(IConfiguration configuration)
    {
        _isProduction = configuration.GetValue<bool>("IsProduction");
    }

    [HttpGet]
    public async Task<IActionResult> RedirectToLocalFrontend()
    {
        if (!_isProduction)
        {
            return Redirect("http://localhost:5173/");
        }

        var html = await System.IO.File.ReadAllTextAsync(HtmlFilePath);
        return Content(html, "text/html");
    }
}
