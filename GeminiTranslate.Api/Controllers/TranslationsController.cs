using GeminiTranslate.Application.DTOs.TranslateDTOs;
using GeminiTranslate.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GeminiTranslate.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TranslationsController : ControllerBase
    {
        private readonly ITranslationService _translationService;

        public TranslationsController(ITranslationService translationService)
        {
            _translationService = translationService;
        }

        [HttpPost("text")]
        public async Task<IActionResult> TranslateText([FromBody] TranslateTextRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _translationService.TranslateTextAsync(request, userId);
            return Ok(new { TranslatedText = result });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var history = await _translationService.GetTranslationHistoryAsync(userId);
            return Ok(history);
        }
    }
}
