using GeminiTranslate.Application.DTOs.TranslateDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeminiTranslate.Application.Services
{
    public interface ITranslationService
    {
        Task<string> TranslateTextAsync(TranslateTextRequest request, string userId);
        Task<IEnumerable<TranslationLogDto>> GetTranslationHistoryAsync(string userId);
    }
}
