using GeminiTranslate.Application.DTOs.TranslateDTOs;
using GeminiTranslate.Application.Services;
using GeminiTranslate.Domain.Translate;
using GeminiTranslate.Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GeminiTranslate.Application.Managers
{
    public class TranslationService : ITranslationService
    {
        private readonly ITranslationLogRepository _logRepository;
        private readonly string _geminiApiKey;

        public TranslationService(ITranslationLogRepository logRepository, IConfiguration configuration)
        {
            _logRepository = logRepository;
            _geminiApiKey = configuration["Gemini:ApiKey"];
        }

        public async Task<string> TranslateTextAsync(TranslateTextRequest request, string userId)
        {
            var model = new GenerativeModel(_geminiApiKey, model: "gemini-1.5-flash");
            var prompt = $"Translate the following text to {request.TargetLanguage}: {request.SourceText}";

            var response = await model.GenerateContentAsync(prompt);
            var translatedText = response.Text;

            var log = new TranslationLog
            {
                SourceText = request.SourceText,
                TargetLanguage = request.TargetLanguage,
                TranslatedText = translatedText,
                Timestamp = DateTime.UtcNow,
                UserId = userId
            };

            await _logRepository.AddAsync(log);

            return translatedText;
        }

        public async Task<IEnumerable<TranslationLogDto>> GetTranslationHistoryAsync(string userId)
        {
            var logs = await _logRepository.GetByUserIdAsync(userId);

            // Manuel mapping (veya AutoMapper kullanılabilir)
            return logs.Select(log => new TranslationLogDto
            {
                SourceText = log.SourceText,
                TargetLanguage = log.TargetLanguage,
                TranslatedText = log.TranslatedText,
                Timestamp = log.Timestamp
            });
        }
    }
}
