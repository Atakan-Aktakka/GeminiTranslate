using GeminiTranslate.Domain.Translate;
using GeminiTranslate.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeminiTranslate.Infrastructure.Repository
{
    public class TranslationLogRepository : ITranslationLogRepository
    {
        private readonly AppDbContext _context;

        public TranslationLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TranslationLog log)
        {
            await _context.TranslationLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TranslationLog>> GetByUserIdAsync(string userId)
        {
            return await _context.TranslationLogs
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Timestamp)
                .ToListAsync();
        }
    }
}
