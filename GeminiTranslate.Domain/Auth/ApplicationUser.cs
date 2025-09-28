// using Microsoft.AspNet.Identity.EntityFramework; // ESKİ SATIRI SİLİN
using Microsoft.AspNetCore.Identity; // YENİ SATIRI EKLEYİN
using GeminiTranslate.Domain.Translate;
using System.Collections.Generic;
using Microsoft.AspNet.Identity.EntityFramework;

namespace GeminiTranslate.Domain.Auth
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<TranslationLog> TranslationLogs { get; set; } = new List<TranslationLog>();
    }
}
