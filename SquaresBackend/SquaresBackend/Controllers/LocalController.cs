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

        var a = new StringAndInt();
        a.Value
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

    public union StringAndInt(Interface1, Interface2)
    {
        public void C(StringAndInt a)
        {
            var b = a switch 
            {
                Interface1 i1 => i1.Name,
                Interface2 i2 => i2.Name,
                _ => throw new InvalidOperationException("Unknown type")
            };
        }
    }

    public interface Interface1
    {
        string Name { get; set; }
    }
    
    public interface Interface2
    {
        string Name { get; set; }
    }
    
    public record class Cat(string Name);
    public record class Dog(string Name, string Breed);
    public record class Bird(string Name);
    public union Pet(Cat, Dog)
    {
        
    }

    public string Speak(Pet pet) => pet.Value switch
    {
        Dog d => "Woof",   // Valid: Dog is a case of Pet
        Cat c => "Meow"    // Valid: Cat is a case of Pet
        // Bird b => ...   // CS8121: Bird is not part of Pet
    };
    public string Speak2(Pet pet) => pet switch
    {
        var p and Dog d => "Woof",
        var p and Cat c => "Meow",
        _ => "Unknown"
    };
}
