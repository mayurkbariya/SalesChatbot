using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SalesChatbot.Application.DTOs;
using SalesChatbot.Application.Interfaces;

namespace SalesChatbot.UI.Controllers;

[Route("api/[controller]")]
[ApiController]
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
        if (request == null || string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new ChatResponseDto 
            { 
                Success = false, 
                Message = "Message cannot be empty.", 
                Response = "Message cannot be empty." 
            });
        }

        // Call our pipeline service with userId = 0 (defaults to guest user inside service)
        var result = await _chatbotService.AskQuestionAsync(request, 0);
        
        return Ok(result);
    }
}
