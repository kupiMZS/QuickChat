using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuickChat.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    [HttpGet("room/{roomId:int}")]
    public IActionResult GetMessages(int roomId)
    {
        return Ok(Array.Empty<object>());
    }
}