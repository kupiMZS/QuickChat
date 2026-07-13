using Microsoft.AspNetCore.Mvc;

namespace QuickChat.Api.Controllers;

[ApiController]
[Route("/")]
public class RootController : ControllerBase
{
    [HttpGet]
    public IActionResult GetRoot()
    {
        return Ok(new
        {
            Name = "QuickChat API",
            Version = "1.0.0",
            Documentation = "/scalar/v1",
            OpenApi = "/openapi/v1.json",
            Health = "/api/health",
            Endpoints = new
            {
                Auth = "/api/auth/register, /api/auth/login",
                Messages = "/api/messages/room/{roomId}",
                Rooms = "/api/rooms",
                Health = "/api/health, /api/health/detailed"
            }
        });
    }
}