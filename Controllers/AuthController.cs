using HospitalAPI.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;

    public AuthController(AuthService service)
    {
        _service = service;
    }

    //login endpoint
    [HttpPost("login")]
    public IActionResult Login(Login login)
    {
        if (string.IsNullOrEmpty(login.Username) || string.IsNullOrEmpty(login.Password))
        {
            return BadRequest("Username and Password required");
        }

        var token = _service.Login(login);

        if (token == null)
        {
            return Unauthorized("Invalid Username or Password");
        }

        return Ok(new
        {
            message = "Login Successful",
            token = token
        });
    }
}