using GeminiTranslate.Domain.Translate;

namespace GeminiTranslate.Infrastructure.Interfaces
{
    public interface ITranslationLogRepository
    {
        Task AddAsync(TranslationLog log);
        Task<IEnumerable<TranslationLog>> GetByUserIdAsync(string userId);
    }
}
