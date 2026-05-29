using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesChatbot.Application.DTOs;
using SalesChatbot.Application.Interfaces;

namespace SalesChatbot.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ChatbotController : ControllerBase
{
    private readonly IChatbotService _chatbotService;

    public ChatbotController(IChatbotService chatbotService)
    {
        _chatbotService = chatbotService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] ChatRequestDto request)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

        var userId = int.Parse(userIdClaim);
        var result = await _chatbotService.AskQuestionAsync(request, userId);
        
        // Return Ok even if it's a domain validation failure (like restricted topic) 
        // because the "response" property will contain the "I can only help..." message.
        return Ok(result);
    }
}
