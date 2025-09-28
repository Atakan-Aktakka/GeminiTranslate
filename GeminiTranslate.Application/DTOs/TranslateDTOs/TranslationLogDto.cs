using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeminiTranslate.Application.DTOs.TranslateDTOs
{
    public class TranslationLogDto
    {
        public string SourceText { get; set; }
        public string TargetLanguage { get; set; }
        public string TranslatedText { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
