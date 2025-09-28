using GeminiTranslate.Domain.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeminiTranslate.Domain.Translate
{
    public class TranslationLog
    {
        public int Id { get; set; }
        public string SourceText { get; set; }
        public string TargetLanguage { get; set; }
        public string TranslatedText { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
